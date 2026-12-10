using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Snake
{
    /// <summary>
    /// Фоновая музыка из ПАПКИ с файлами (а не сгенерированная в коде).
    ///
    /// Как работает:
    /// 1. При создании класса ищется папка "Music" рядом с .exe программы
    ///    (или та, что передали в конструкторе).
    /// 2. Из папки берутся все поддерживаемые файлы: .wav, .mp3, .mid, .midi.
    /// 3. Файлы играются по очереди, после последнего снова первый (по кругу).
    /// 4. Проигрыванием управляет MCI (Windows Multimedia API, winmm.dll) -
    ///    он умеет и mp3, и wav, и умеет менять громкость, чего не может SoundPlayer.
    ///
    /// Чтобы добавить свою музыку, достаточно положить файл в папку Music -
    /// перекомпилировать игру не нужно.
    /// </summary>
    public class MusicPlayer : IDisposable
    {
        // ------------------------------------------------------------------
        // Работа с Windows Multimedia (MCI) через winmm.dll
        // ------------------------------------------------------------------

        /// <summary>Команда MCI. Возвращает текст ответа (для команд status).</summary>
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        static extern int mciSendString(string command, StringBuilder returnValue, int returnLength, IntPtr hwndCallback);

        /// <summary>Псевдоним (alias), под которым MCI знает текущий открытый файл.</summary>
        const string Alias = "snakeMusic";

        // ------------------------------------------------------------------
        // Данные класса
        // ------------------------------------------------------------------

        string musicFolder;              // папка с музыкой
        List<string> tracks = new List<string>();  // найденные файлы
        int current = -1;                // номер текущего трека в списке

        bool fileOpened = false;         // файл сейчас открыт в MCI
        bool paused = false;             // музыка на паузе
        int volume = 50;                 // громкость 0..100 (как ползунок на форме)

        // Таймер следит за окончанием трека и включает следующий
        Timer watchTimer = new Timer();

        /// <summary>Путь к папке, из которой берётся музыка.</summary>
        public string MusicFolder { get { return musicFolder; } }

        /// <summary>Нашлись ли вообще файлы с музыкой.</summary>
        public bool HasTracks { get { return tracks.Count > 0; } }

        /// <summary>Сколько файлов найдено (можно показать в интерфейсе).</summary>
        public int TrackCount { get { return tracks.Count; } }

        /// <summary>Имя текущего играющего файла (без пути) - удобно для подписи.</summary>
        public string CurrentTrackName
        {
            get { return current >= 0 && current < tracks.Count ? Path.GetFileName(tracks[current]) : ""; }
        }

        /// <summary>
        /// Громкость музыки 0..100. Сразу применяется к играющему файлу.
        /// Внутри MCI громкость задаётся в диапазоне 0..1000, поэтому умножаем на 10.
        /// </summary>
        public int Volume
        {
            get { return volume; }
            set
            {
                if (value < 0) value = 0;
                if (value > 100) value = 100;
                volume = value;

                if (fileOpened)
                    Mci("setaudio " + Alias + " volume to " + (volume * 10));
            }
        }

        // ------------------------------------------------------------------
        // Создание и поиск файлов
        // ------------------------------------------------------------------

        /// <summary>
        /// Создаёт проигрыватель. Если папка не передана, берётся "Music"
        /// рядом с исполняемым файлом программы.
        /// </summary>
        public MusicPlayer(string folder = null)
        {
            musicFolder = folder;
            if (string.IsNullOrEmpty(musicFolder))
                musicFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Music");

            LoadTracks();

            // Проверяем состояние трека раз в секунду: доиграл или нет
            watchTimer.Interval = 1000;
            watchTimer.Tick += watchTimer_Tick;
        }

        /// <summary>
        /// Ищет файлы музыки в папке. Поддерживаются wav, mp3, mid, midi.
        /// Если папки нет - просто остаёмся без музыки, игра работать не перестанет.
        /// </summary>
        void LoadTracks()
        {
            tracks.Clear();

            try
            {
                if (!Directory.Exists(musicFolder)) return;

                string[] files = Directory.GetFiles(musicFolder);
                Array.Sort(files);   // чтобы порядок был одинаковым при каждом запуске

                foreach (string f in files)
                {
                    string ext = Path.GetExtension(f).ToLower();
                    if (ext == ".wav" || ext == ".mp3" || ext == ".mid" || ext == ".midi")
                        tracks.Add(f);
                }
            }
            catch
            {
                // нет прав на папку и т.п. - играем без музыки
            }
        }

        /// <summary>Заново просканировать папку (например, если файлы добавили при работе).</summary>
        public void Reload()
        {
            Stop();
            CloseFile();
            current = -1;
            LoadTracks();
        }

        // ------------------------------------------------------------------
        // Управление воспроизведением (то, что вызывает окно игры)
        // ------------------------------------------------------------------

        /// <summary>Включает музыку или снимает её с паузы.</summary>
        public void Start()
        {
            if (!HasTracks) return;   // файлов нет - тишина, без ошибок

            if (fileOpened && paused)
            {
                Mci("resume " + Alias);   // продолжаем с того же места
                paused = false;
                watchTimer.Start();
                return;
            }

            if (fileOpened) return;       // уже играет

            PlayTrack(current < 0 ? 0 : current);
        }

        /// <summary>Ставит музыку на паузу (используется на паузе игры, при проигрыше, в меню).</summary>
        public void Stop()
        {
            if (!fileOpened) return;

            Mci("pause " + Alias);
            paused = true;
            watchTimer.Stop();
        }

        /// <summary>Начинает мелодию с первого файла (кнопка "Заново"). Не запускает звук сама.</summary>
        public void RestartFromBeginning()
        {
            Stop();
            CloseFile();
            current = 0;
        }

        // ------------------------------------------------------------------
        // Внутренняя работа с файлами
        // ------------------------------------------------------------------

        /// <summary>
        /// Открывает и запускает трек по номеру. Если файл не открылся,
        /// пробует следующий - чтобы один битый файл не выключал всю музыку.
        /// </summary>
        void PlayTrack(int index)
        {
            if (!HasTracks) return;

            int attempts = tracks.Count;
            int i = index;

            while (attempts-- > 0)
            {
                CloseFile();

                string path = tracks[i];
                if (OpenFile(path))
                {
                    current = i;
                    Mci("setaudio " + Alias + " volume to " + (volume * 10)); // громкость
                    Mci("play " + Alias);                                     // играем
                    paused = false;
                    watchTimer.Start();
                    return;
                }

                i = (i + 1) % tracks.Count;   // не открылся - берём следующий
            }

            current = -1;   // ни один файл не удалось открыть
        }

        /// <summary>Открывает файл в MCI. Тип задаётся по расширению.</summary>
        bool OpenFile(string path)
        {
            string ext = Path.GetExtension(path).ToLower();
            string type = "waveaudio";        // .wav - по умолчанию
            if (ext == ".mp3") type = "mpegvideo";   // mp3
            else if (ext == ".mid" || ext == ".midi") type = "sequencer"; // midi

            int err = MciCommand("open \"" + path + "\" type " + type + " alias " + Alias);
            fileOpened = (err == 0);
            return fileOpened;
        }

        /// <summary>Закрывает открытый файл (обязательно перед открытием следующего).</summary>
        void CloseFile()
        {
            if (!fileOpened) return;

            Mci("stop " + Alias);
            Mci("close " + Alias);
            fileOpened = false;
            paused = false;
        }

        /// <summary>Раз в секунду проверяет, не доиграл ли трек, и включает следующий.</summary>
        void watchTimer_Tick(object sender, EventArgs e)
        {
            if (!fileOpened || paused) return;

            string mode = Mci("status " + Alias + " mode").Trim();

            // "stopped" значит файл закончился (или MCI его уже закрыл)
            if (mode == "stopped" || mode == "")
                PlayTrack((current + 1) % Math.Max(1, tracks.Count));
        }

        /// <summary>Отправляет команду MCI и возвращает ответ (для status).</summary>
        static string Mci(string command)
        {
            StringBuilder sb = new StringBuilder(128);
            mciSendString(command, sb, sb.Capacity, IntPtr.Zero);
            return sb.ToString();
        }

        /// <summary>Отправляет команду MCI без ответа и возвращает код ошибки (0 - успех).</summary>
        static int MciCommand(string command)
        {
            return mciSendString(command, null, 0, IntPtr.Zero);
        }

        /// <summary>Закрывает файл и освобождает таймер при выходе из игры.</summary>
        public void Dispose()
        {
            watchTimer.Stop();
            watchTimer.Dispose();
            CloseFile();
        }
    }
}
