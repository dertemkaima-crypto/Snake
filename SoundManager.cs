using System;
using System.Collections.Generic;
using System.IO;
using System.Media;

namespace Snake
{
    /// <summary>
    /// Звуковые ЭФФЕКТЫ игры из папки "Sounds".
    ///
    /// Никакой генерации звука в коде нет: все эффекты - это готовые файлы,
    /// которые лежат в папке "Sounds" рядом с .exe программы.
    /// Имена файлов фиксированные, по ним эффект и находится:
    ///
    ///     Sounds\turn.wav    - поворот змейки
    ///     Sounds\eat.wav     - съели яблоко
    ///     Sounds\bonus.wav   - подобрали бонус
    ///     Sounds\crash.wav   - столкновение
    ///     Sounds\win.wav     - победа
    ///
    /// Если какого-то файла нет - соответствующий эффект просто не играет,
    /// игра при этом продолжает работать. Файлы один раз загружаются
    /// в память (SoundPlayer.Load), поэтому звук не заикается.
    /// Громкость общая: ползунок на форме игры пишет в SoundManager.Volume.
    /// </summary>
    public static class SoundManager
    {
        /// <summary>Громкость эффектов от 0 до 100. Меняется ползунком на форме.</summary>
        public static int Volume = 50;

        /// <summary>Папка со звуковыми эффектами (рядом с .exe).</summary>
        public static string SoundsFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds");

        // Кэш уже загруженных файлов: имя эффекта -> готовый SoundPlayer.
        // Загружаем один раз, чтобы не читать файл с диска на каждый поворот.
        static Dictionary<string, SoundPlayer> players = new Dictionary<string, SoundPlayer>();

        /// <summary>
        /// Названия файлов эффектов (без папки). Ключ - короткое имя эффекта.
        /// </summary>
        static Dictionary<string, string> fileNames = new Dictionary<string, string>()
        {
            { "turn",  "turn.wav"  },   // поворот
            { "eat",   "eat.wav"   },   // обычная еда
            { "bonus", "bonus.wav" },   // бонус
            { "crash", "crash.wav" },   // столкновение
            { "win",   "win.wav"   },   // победа
        };

        /// <summary>
        /// Проигрывает эффект по короткому имени ("turn", "eat", "bonus", "crash", "win").
        /// Если файла нет или громкость 0 - ничего не происходит.
        /// </summary>
        public static void Play(string effectName)
        {
            if (Volume <= 0) return;                       // звук выключен ползунком
            if (!fileNames.ContainsKey(effectName)) return; // неизвестный эффект

            try
            {
                SoundPlayer player;
                if (!players.TryGetValue(effectName, out player))
                {
                    string path = Path.Combine(SoundsFolder, fileNames[effectName]);
                    if (!File.Exists(path)) return;         // файла нет - тишина, без ошибок

                    player = new SoundPlayer(path);
                    player.Load();                          // грузим в память заранее
                    players[effectName] = player;
                }

                player.Play();                              // играем, не блокируя игру
            }
            catch
            {
                // нет звуковой карты / файл битый - просто пропускаем
            }
        }

        // ---- удобные обёртки для игровых событий ----
        /// <summary>Проигрывает эффект поворота змейки.</summary>
        public static void PlayTurn() { Play("turn"); }   // поворот змейки
        /// <summary>Проигрывает эффект поедания обычной еды.</summary>
        public static void PlayEat() { Play("eat"); }    // съели яблоко
        /// <summary>Проигрывает эффект подбора бонуса.</summary>
        public static void PlayBonus() { Play("bonus"); }  // подобрали бонус
        /// <summary>Проигрывает эффект столкновения.</summary>
        public static void PlayCrash() { Play("crash"); }  // столкновение
        /// <summary>Проигрывает эффект победы.</summary>
        public static void PlayWin() { Play("win"); }    // победа

        /// <summary>
        /// Сколько файлов эффектов реально нашлось (0..5).
        /// Используется для подписи в окне игры, чтобы было видно, что звук подключён.
        /// </summary>
        public static int FoundCount()
        {
            int count = 0;
            foreach (string f in fileNames.Values)
            {
                try
                {
                    if (File.Exists(Path.Combine(SoundsFolder, f))) count++;
                }
                catch { }
            }
            return count;
        }
    }
}
