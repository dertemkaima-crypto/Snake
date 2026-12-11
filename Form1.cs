using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Snake
{
    /// <summary>
    /// Главное окно игры "Змейка".
    /// Здесь собрана вся игровая логика: движение змейки, еда, бонусы,
    /// уровни, столкновения, отрисовка поля и обработка клавиатуры.
    /// </summary>
    public partial class Form1 : Form
    {
        const int VictoryScore = 300;

        // =====================================================================
        // 1. ПЕРЕМЕННЫЕ СОСТОЯНИЯ ИГРЫ
        // =====================================================================

        // Змейка хранится как список клеток: snake[0] - голова, последний элемент - хвост.
        // Каждая клетка - это Point (координаты в клетках сетки, а не в пикселях).
        List<Point> snake = new List<Point>();

        // Текущее направление движения (шаг по X и Y) и то, куда игрок хочет повернуть.
        // Разделяем их, чтобы за один тик нельзя было "срезать" в обратную сторону.
        Point direction = new Point(1, 0);       // сейчас едем вправо
        Point nextDirection = new Point(1, 0);   // применим на следующем тике

        // Координаты обычной еды (красное яблоко)
        Point food = new Point(5, 5);

        // Бонус: где лежит, какой тип и сколько тиков ему ещё жить
        Point bonus = new Point(-1, -1);   // (-1,-1) значит "бонуса нет"
        int bonusType = 0;      // 0 - нет, 1 - золотое яблоко, 2 - ножницы, 3 - заморозка, 4 - призрак
        int bonusLife = 0;      // сколько тиков ещё живёт бонус

        // Каменные блоки и порталы нужны только на 3 уровне (лабиринт)
        List<Point> obstacles = new List<Point>(); // каменные блоки
        List<Point> portals = new List<Point>();   // порталы, ровно 2 точки (вход и выход)

        // Игровые показатели и флаги состояния
        int score = 0;          // набранные очки
        int level = 1;          // текущий уровень (1..3)
        bool gameOver = false;  // игра закончена (проигрыш или победа)
        bool paused = false;    // стоит пауза
        bool started = false;   // игрок уже нажал "Старт"
        bool isFullscreen = false; // открыто ли окно на весь экран

        // =====================================================================
        // 2. НАСТРОЙКИ СЛОЖНОСТИ
        // Значения берутся из класса GameSettings, который заполняет окно настроек.
        // Копируем их в поля при создании окна, чтобы удобнее было читать.
        // =====================================================================
        int baseSpeed = GameSettings.BaseSpeed;              // базовый интервал таймера, мс
        int acceleration = GameSettings.Acceleration;        // на сколько мс ускоряемся за сегмент
        int gridSize = GameSettings.GridSize;                // размер сетки: 15, 20 или 25 клеток
        bool throughWalls = GameSettings.ThroughWalls;       // разрешено ли проходить сквозь стены

        // =====================================================================
        // 3. ВРЕМЕННЫЕ ЭФФЕКТЫ ОТ БОНУСОВ
        // Хранятся в тиках таймера: пока число больше нуля - эффект действует.
        // 50 тиков при скорости ~100 мс это примерно 5 секунд.
        // =====================================================================
        int freezeTicks = 0;  // заморозка - временное замедление
        int ghostTicks = 0;   // призрак - проход сквозь стены, блоки и свой хвост
        int speedTicks = 0;   // золотое яблоко - временное ускорение

        // Размер одной клетки в пикселях вычисляется динамически в Paint()
        // по текущему размеру панели, поэтому поле можно растягивать
        // (например, на весь экран) без переписывания игровой логики.

        // Генератор случайных чисел нужен для еды, бонусов и их типов
        Random rand = new Random();

        // Таймер шагов змейки
        Timer gameTimer = new Timer();

        // Фоновая музыка живёт в отдельном классе (файл MusicPlayer.cs):
        // окно игры только говорит ей Start() / Stop()
        MusicPlayer music = new MusicPlayer();

        // =====================================================================
        // 4. КОНСТРУКТОР ОКНА
        // =====================================================================
        /// <summary>
        /// Создаёт окно игры. Номер уровня приходит из окна выбора уровня в меню.
        /// </summary>
        public Form1(int startLevel)
        {
            InitializeComponent();   // создаёт кнопки, панель поля и подписи

            // ---- оформление в едином стиле ----
            Theme.ApplyForm(this, "Змейка");
            Theme.ApplyChrome(this, "Змейка", ToggleFullscreen);
            Theme.StyleLabel(labelScore);
            Theme.StyleLabel(labelLevel);
            Theme.StyleLabel(labelLength);
            Theme.StyleLabel(labelStatus);
            Theme.StyleLabel(labelVolume);
            Theme.StyleLabel(labelTrack);
            Theme.StyleLabel(labelHint);
            Theme.StyleButton(buttonStart);
            Theme.StyleButton(buttonPause);
            Theme.StyleButton(buttonRestart);
            Theme.StyleButton(buttonMenu);
            panelGame.BorderStyle = BorderStyle.None;
            panelGame.BackColor = Color.White;
            trackBarVolume.BackColor = Theme.Panel;

            // Подсказка по управлению (с учётом полноэкранного режима по F11)
            labelHint.Text =
                "Кнопка [] сверху — полный экран" + Environment.NewLine +
                "Управление: стрелки или WASD" + Environment.NewLine +
                "Пробел — пауза, Enter — старт" + Environment.NewLine +
                "Esc — выход в меню" + Environment.NewLine + Environment.NewLine +
                "Цель: " + VictoryScore + " очков — победа!";

            level = startLevel;      // запоминаем выбранный уровень

            // ВАЖНО: без этого клавиши не работают, пока фокус на кнопке.
            // KeyPreview = true -> сначала клавишу получает форма, потом элемент управления.
            this.KeyPreview = true;

            // Двойная буферизация самой формы - чтобы не мерцали кнопки и подписи
            this.DoubleBuffered = true;

            // ---- подключаем обработчики событий ----
            panelGame.Paint += panelGame_Paint;      // отрисовка игрового поля
            this.KeyDown += Form1_KeyDown;           // клавиши на форме
            panelGame.KeyDown += Form1_KeyDown;      // клавиши, когда фокус на поле
            panelGame.TabStop = true;                // поле может получать фокус по Tab

            buttonStart.Click += buttonStart_Click;
            buttonPause.Click += buttonPause_Click;
            buttonRestart.Click += buttonRestart_Click;
            buttonMenu.Click += buttonMenu_Click;
            // При изменении размера окна в полноэкранном режиме перекладываем поле
            this.Resize += (s, e) => { if (isFullscreen) ApplyFullscreenLayout(true); };

            // Ползунок громкости: одна громкость и для музыки, и для звуковых эффектов
            trackBarVolume.ValueChanged += (s, e) =>
            {
                SoundManager.Volume = trackBarVolume.Value;   // звуковые эффекты из папки Sounds
                music.Volume = trackBarVolume.Value;         // фоновая музыка из файла
            };

            // Применяем начальную громкость к музыке и показываем,
            // сколько файлов нашлось в папках Music и Sounds
            music.Volume = trackBarVolume.Value;

            string musicInfo = music.HasTracks
                ? "музыка: " + music.TrackCount + " файл(ов)"
                : "музыки нет";
            labelTrack.Text = "Музыка и звуки\n" + musicInfo +
                              "\nэффекты: " + SoundManager.FoundCount() + " из 5";

            // После показа окна фокус сразу уходит на игровое поле,
            // иначе стрелки "не работают", пока не кликнешь мышкой
            this.Shown += (s2, e2) => panelGame.Focus();

            // Таймер шагов змейки
            gameTimer.Tick += gameTimer_Tick;

            // При закрытии окна освобождаем таймер музыки
            this.FormClosed += (s3, e3) => music.Dispose();
            this.FormClosed += (s3, e3) => GameSettings.FullscreenChanged -= GameSettings_FullscreenChanged;
            GameSettings.FullscreenChanged += GameSettings_FullscreenChanged;

            // Готовим уровень и начальное состояние змейки
            LoadLevel();
            ResetGame();
            SetFullscreen(GameSettings.Fullscreen);
        }

        // =====================================================================
        // 5. УРОВНИ
        // =====================================================================

        /// <summary>
        /// Заполняет поле препятствиями в зависимости от номера уровня.
        /// 1 уровень - пустое поле (телепортация через границы).
        /// 2 уровень - пустое поле, но стены смертельные (см. gameTimer_Tick).
        /// 3 уровень - лабиринт: каменные блоки и два портала.
        /// </summary>
        void LoadLevel()
        {
            obstacles.Clear();
            portals.Clear();

            // Размер клетки теперь считается в Paint() по размеру панели,
            // поэтому просто сбрасываем кэш картинки сетки.
            if (gridBitmap != null)
            {
                gridBitmap.Dispose();
                gridBitmap = null;
            }

            if (level == 3)
            {
                int mid = gridSize / 2;   // середина поля, от неё строим стены

                // Две вертикальные стены: одна в верхней левой части, вторая в нижней правой
                for (int y = 2; y <= mid - 2; y++)
                    obstacles.Add(new Point(5, y));
                for (int y = mid + 2; y < gridSize - 2; y++)
                    obstacles.Add(new Point(gridSize - 6, y));

                // Две короткие горизонтальные стенки - чтобы лабиринт был несимметричным
                for (int x = mid; x <= mid + 3; x++)
                    obstacles.Add(new Point(x, 5));
                for (int x = 6; x <= 9; x++)
                    obstacles.Add(new Point(x, gridSize - 6));

                // Маленькие квадраты из блоков по углам (украшение лабиринта)
                obstacles.Add(new Point(3, gridSize - 4));
                obstacles.Add(new Point(4, gridSize - 4));
                obstacles.Add(new Point(3, gridSize - 5));
                obstacles.Add(new Point(gridSize - 4, 3));
                obstacles.Add(new Point(gridSize - 5, 3));
                obstacles.Add(new Point(gridSize - 4, 4));

                // На сетке 15x15 стены могут пересечься и дать дубликаты клеток.
                // Дубликаты убираем, чтобы блоки не рисовались дважды.
                for (int i = obstacles.Count - 1; i >= 0; i--)
                {
                    for (int j = 0; j < i; j++)
                    {
                        if (obstacles[i] == obstacles[j])
                        {
                            obstacles.RemoveAt(i);
                            break;
                        }
                    }
                }

                // Два портала: попав в один, змейка выходит из другого
                portals.Add(new Point(2, 2));
                portals.Add(new Point(gridSize - 3, gridSize - 3));
            }

            // 1 уровень: препятствий нет, проход сквозь границы разрешён в gameTimer_Tick.
            // 2 уровень: препятствий нет, но проход сквозь границы запрещён (если не включён в настройках).
        }

        /// <summary>
        /// Возвращает игру в начальное состояние: короткая змейка в центре,
        /// ноль очков, все эффекты сброшены, еда на новом месте.
        /// </summary>
        void ResetGame()
        {
            snake.Clear();

            // Ставим змейку из 3 сегментов в центр поля, головой вправо
            int start = gridSize / 2;
            snake.Add(new Point(start, start));
            snake.Add(new Point(start - 1, start));
            snake.Add(new Point(start - 2, start));

            direction = new Point(1, 0);
            nextDirection = new Point(1, 0);

            // Сбрасываем счёт и все флаги
            score = 0;
            gameOver = false;
            paused = false;
            started = false;

            // Сбрасываем бонус и временные эффекты
            bonusType = 0;
            bonusLife = 0;
            freezeTicks = 0;
            ghostTicks = 0;
            speedTicks = 0;

            SpawnFood();            // новое яблоко
            UpdateLabels();         // обновляем счёт/уровень/длину
            labelStatus.Text = "Нажмите Старт";
            gameTimer.Stop();
            music.Stop();           // музыка начинается заново только по кнопке "Старт"
            panelGame.Invalidate(); // просим перерисовать поле
        }

        // =====================================================================
        // 6. ЕДА И БОНУСЫ
        // =====================================================================

        /// <summary>
        /// Проверяет, можно ли поставить еду или бонус в эту клетку:
        /// она не должна быть занята змейкой, блоком, порталом или другим бонусом.
        /// </summary>
        bool IsFreeCell(Point p)
        {
            if (snake.Contains(p)) return false;
            if (obstacles.Contains(p)) return false;
            if (portals.Contains(p)) return false;
            if (bonusType != 0 && p == bonus) return false;
            return true;
        }

        /// <summary>
        /// Ищет свободную клетку: сначала 500 раз пробует случайно,
        /// а если не получилось (поле почти заполнено) - перебирает все клетки подряд.
        /// Так игра не зависает, когда свободных мест почти нет.
        /// </summary>
        Point FindFreeCell()
        {
            for (int i = 0; i < 500; i++)
            {
                Point p = new Point(rand.Next(gridSize), rand.Next(gridSize));
                if (IsFreeCell(p) && p != food) return p;
            }

            for (int y = 0; y < gridSize; y++)
                for (int x = 0; x < gridSize; x++)
                {
                    Point p = new Point(x, y);
                    if (IsFreeCell(p) && p != food) return p;
                }

            return new Point(0, 0); // совсем крайний случай (поле полностью занято)
        }

        /// <summary>Ставит обычную еду (красное яблоко) на свободную клетку.</summary>
        void SpawnFood()
        {
            food = FindFreeCell();
        }

        /// <summary>
        /// Ставит случайный бонус на свободную клетку.
        /// Тип выбирается случайно от 1 до 4, живёт бонус 70 тиков (~7 секунд).
        /// </summary>
        void SpawnBonus()
        {
            bonus = FindFreeCell();
            bonusType = rand.Next(1, 5); // 1..4 (верхняя граница не включается)
            bonusLife = 70;              // примерно 7 секунд при скорости 100 мс
        }

        // =====================================================================
        // 7. ГЛАВНЫЙ ИГРОВОЙ ЦИКЛ (один шаг змейки)
        // =====================================================================

        /// <summary>
        /// Вызывается таймером. Здесь выполняется ровно один шаг игры:
        /// уменьшение эффектов, расчёт новой головы, проверка столкновений,
        /// поедание еды и бонусов, проверка победы и перерисовка.
        /// </summary>
        void gameTimer_Tick(object sender, EventArgs e)
        {
            // На паузе, до старта и после конца игры шаги не делаем
            if (gameOver || paused || !started) return;

            // Применяем поворот, который игрок нажал в прошлом тике
            direction = nextDirection;

            // ---- уменьшаем время жизни эффектов и бонуса ----
            if (freezeTicks > 0) freezeTicks--;
            if (ghostTicks > 0) ghostTicks--;
            if (speedTicks > 0) speedTicks--;

            if (bonusType != 0)
            {
                bonusLife--;
                if (bonusLife <= 0) bonusType = 0; // время вышло - бонус исчез
            }
            else
            {
                // Бонуса нет - с вероятностью BonusChance% за тик создаём новый
                if (rand.Next(100) < GameSettings.BonusChance) SpawnBonus();
            }

            // ---- новая голова: сдвигаем старую голову на вектор направления ----
            Point head = new Point(snake[0].X + direction.X, snake[0].Y + direction.Y);

            // ---- проверка выхода за границы поля ----
            // Сквозь границы можно, если: включена галочка в настройках,
            // это 1 уровень или сейчас действует призрак.
            bool canThrough = throughWalls || level == 1 || ghostTicks > 0;
            if (head.X < 0 || head.X >= gridSize || head.Y < 0 || head.Y >= gridSize)
            {
                if (canThrough)
                {
                    // Телепортация: вылез за левый край - появился справа, и наоборот
                    if (head.X < 0) head.X = gridSize - 1;
                    if (head.X >= gridSize) head.X = 0;
                    if (head.Y < 0) head.Y = gridSize - 1;
                    if (head.Y >= gridSize) head.Y = 0;
                }
                else
                {
                    GameOver(); // врезался в стену арены
                    return;
                }
            }

            // ---- порталы (только 3 уровень) ----
            // Вошёл в один портал - вышел из второго
            if (portals.Count == 2)
            {
                if (head == portals[0]) head = portals[1];
                else if (head == portals[1]) head = portals[0];
            }

            // ---- столкновение с каменным блоком ----
            // Призрак проходит сквозь блоки, поэтому проверяем только без эффекта
            if (obstacles.Contains(head) && ghostTicks <= 0)
            {
                GameOver();
                return;
            }

            // ---- столкновение с собственным хвостом ----
            // Призрак проходит и сквозь себя
            if (ghostTicks <= 0)
            {
                for (int i = 0; i < snake.Count; i++)
                {
                    if (head == snake[i])
                    {
                        GameOver();
                        return;
                    }
                }
            }

            // Голова добавилась - змейка стала длиннее на один сегмент
            snake.Insert(0, head);

            // ---- поедание обычной еды ----
            if (head == food)
            {
                score += 10;                 // +10 очков
                SoundManager.PlayEat();       // звук поедания
                SpawnFood();                 // новое яблоко
                UpdateSpeed();               // чем длиннее змейка, тем быстрее игра
                // хвост НЕ убираем - змейка выросла
            }
            else
            {
                // Еды нет - хвост сдвигается, длина не меняется
                snake.RemoveAt(snake.Count - 1);
            }

            // ---- подбор бонуса ----
            if (bonusType != 0 && head == bonus)
            {
                SoundManager.PlayBonus();

                if (bonusType == 1)
                {
                    // Золотое яблоко: много очков + временное ускорение
                    score += 50;
                    speedTicks = 50;
                }
                else if (bonusType == 2)
                {
                    // Ножницы: укорачивают хвост на 3 сегмента (но не короче 4)
                    score += 20;
                    for (int i = 0; i < 3 && snake.Count > 4; i++)
                        snake.RemoveAt(snake.Count - 1);
                }
                else if (bonusType == 3)
                {
                    // Заморозка: временное замедление
                    score += 20;
                    freezeTicks = 50;
                }
                else if (bonusType == 4)
                {
                    // Призрак: проход сквозь стены, блоки и свой хвост
                    score += 30;
                    ghostTicks = 50;
                }

                bonusType = 0;     // бонус подобран и исчезает с поля
                UpdateSpeed();     // скорость могла измениться из-за эффекта
            }

            // ---- проверка победы ----
            if (score >= VictoryScore)
            {
                gameOver = true;
                gameTimer.Stop();
                music.Stop();
                SoundManager.PlayWin();
                labelStatus.Text = "Победа!";
                MessageBox.Show("Победа! Вы набрали " + VictoryScore + " очков.", "Змейка");
                panelGame.Invalidate();
                return;
            }

            // ---- обновляем подписи и перерисовываем поле ----
            UpdateLabels();
            panelGame.Invalidate();
        }

        /// <summary>
        /// Пересчитывает интервал таймера: чем длиннее змейка, тем меньше интервал
        /// (то есть игра идёт быстрее). Эффекты заморозки и ускорения тоже учитываются.
        /// </summary>
        void UpdateSpeed()
        {
            // Каждый съеденный сегмент уменьшает интервал на величину acceleration
            int interval = baseSpeed - (snake.Count - 3) * acceleration;

            if (interval < 40) interval = 40;              // не быстрее 40 мс
            if (freezeTicks > 0) interval += 60;           // заморозка замедляет
            if (speedTicks > 0) interval -= 40;            // золотое яблоко ускоряет
            if (interval < 30) interval = 30;              // защита от слишком малого значения

            gameTimer.Interval = interval;
        }

        /// <summary>Завершает игру при столкновении: останавливает таймеры и показывает сообщение.</summary>
        void GameOver()
        {
            gameOver = true;
            gameTimer.Stop();
            music.Stop();
            SoundManager.PlayCrash();       // звук столкновения
            labelStatus.Text = "Игра окончена";
            MessageBox.Show("Столкновение! Игра окончена.\nВаш счёт: " + score, "Змейка");
            panelGame.Invalidate();
        }

        // =====================================================================
        // 8. ОТРИСОВКА ПОЛЯ
        // =====================================================================

        // Всё для рисования создаётся ОДИН раз (static), а не каждый кадр.
        // Иначе GDI+ создаёт десятки объектов в секунду, и картинка дёргается.
        static readonly Pen gridPen = new Pen(Color.LightGray);                                  // линии сетки
        static readonly SolidBrush headBrush = new SolidBrush(Color.DarkGreen);                  // голова
        static readonly SolidBrush bodyBrush = new SolidBrush(Color.Green);                      // тело
        static readonly SolidBrush ghostBrush = new SolidBrush(Color.FromArgb(150, Color.MediumPurple)); // призрак (полупрозрачный)
        static readonly SolidBrush foodBrush = new SolidBrush(Color.Red);                        // яблоко
        static readonly SolidBrush blockBrush = new SolidBrush(Color.Gray);                      // каменные блоки
        static readonly SolidBrush portalBrush = new SolidBrush(Color.Purple);                   // порталы
        static readonly SolidBrush bonusGold = new SolidBrush(Color.Gold);                       // золотое яблоко
        static readonly SolidBrush bonusScissors = new SolidBrush(Color.DarkGray);               // ножницы
        static readonly SolidBrush bonusFreeze = new SolidBrush(Color.LightBlue);                // заморозка
        static readonly SolidBrush bonusGhost = new SolidBrush(Color.MediumPurple);              // призрак
        static readonly Font effectFont = new Font("Arial", 10);                                 // текст эффектов
        static readonly Font timerFont = new Font("Arial", 9);                                   // таймер призрака

        // Готовая картинка с сеткой: рисуем её один раз и переиспользуем каждый кадр.
        Bitmap gridBitmap = null;

        /// <summary>Рисует линии сетки в отдельную картинку (в памяти), чтобы не делать этого каждый кадр.
        /// Размер картинки берётся от текущей клиентской области панели, поэтому поле масштабируется.</summary>
        void BuildGridBitmap()
        {
            int width = panelGame.ClientSize.Width;
            int height = panelGame.ClientSize.Height;
            if (width <= 0 || height <= 0) return;

            if (gridBitmap != null) gridBitmap.Dispose();
            gridBitmap = new Bitmap(width, height);

            using (Graphics gb = Graphics.FromImage(gridBitmap))
            {
                gb.Clear(Color.FromArgb(245, 248, 250));
                for (int i = 0; i <= gridSize; i++)
                {
                    int x = i * width / gridSize;
                    int y = i * height / gridSize;
                    if (x < width) gb.DrawLine(gridPen, x, 0, x, height - 1);
                    if (y < height) gb.DrawLine(gridPen, 0, y, width - 1, y);
                }
                gb.DrawRectangle(Pens.DarkSlateGray, 0, 0, width - 1, height - 1);
            }
        }

        /// <summary>
        /// Обработчик перерисовки игрового поля. Вызывается, когда панель нужно обновить.
        /// Порядок важен: сначала фон, потом препятствия, потом еда, потом змейка.
        /// </summary>
        void panelGame_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Фон-сетка из готовой картинки (один DrawImage вместо десятков DrawLine)
            if (gridBitmap == null ||
                gridBitmap.Width != panelGame.ClientSize.Width ||
                gridBitmap.Height != panelGame.ClientSize.Height)
                BuildGridBitmap();
            if (gridBitmap == null) return;
            g.DrawImageUnscaled(gridBitmap, 0, 0);

            // Каменные блоки (текстура obstacle.png или серый квадрат)
            foreach (Point p in obstacles)
                DrawCell(g, "obstacle.png", blockBrush, GetCellBounds(p), 0, false);

            // Порталы (текстура portal.png или фиолетовый круг)
            foreach (Point p in portals)
                DrawCell(g, "portal.png", portalBrush, GetCellBounds(p), 2, true);

            // Обычная еда - текстура apple.png или красный круг
            DrawCell(g, "apple.png", foodBrush, GetCellBounds(food), 2, true);

            // Бонус - внешний вид зависит от типа
            if (bonusType != 0)
            {
                SolidBrush b = bonusGold;                 // 1 - золотое яблоко
                string tex = "bonus_gold.png";
                if (bonusType == 2) { b = bonusScissors; tex = "bonus_scissors.png"; }   // 2 - ножницы
                else if (bonusType == 3) { b = bonusFreeze; tex = "bonus_freeze.png"; }   // 3 - заморозка
                else if (bonusType == 4) { b = bonusGhost; tex = "bonus_ghost.png"; }     // 4 - призрак

                DrawCell(g, tex, b, GetCellBounds(bonus), 2, true);
            }

            // Змейка: голова темнее, тело светлее, при активном эффекте - полупрозрачная
            bool ghost = ghostTicks > 0;
            for (int i = 0; i < snake.Count; i++)
            {
                SolidBrush b = bodyBrush;
                if (i == 0) b = headBrush;  // snake[0] - это голова
                if (ghost) b = ghostBrush;

                // Текстура snake_head.png / snake_body.png или цветной прямоугольник.
                DrawCell(g, i == 0 ? "snake_head.png" : "snake_body.png",
                            b, GetCellBounds(snake[i]), 1, false);
            }

            // Подписи активных эффектов в левом верхнем углу поля
            string effect = "";
            if (freezeTicks > 0) effect += "Заморозка ";
            if (ghostTicks > 0) effect += "Призрак ";
            if (speedTicks > 0) effect += "Ускорение ";
            if (effect != "")
                g.DrawString(effect, effectFont, Brushes.Blue, 5, 5);

            // Сколько секунд осталось призраку (тики делим на 10)
            if (ghostTicks > 0)
                g.DrawString("Призрак: " + (ghostTicks / 10.0).ToString("0.0") + " c",
                    timerFont, bonusGhost, 5, 22);
        }

        /// <summary>
        /// Рисует одну клетку объекта. Если включены текстуры и файл существует —
        /// выводит картинку, растянутую на клетку. Иначе рисует стандартную фигуру
        /// (круг, если <paramref name="circle"/>, иначе прямоугольник) кистью <paramref name="fallback"/>.
        /// </summary>
        Rectangle GetCellBounds(Point cell)
        {
            int width = panelGame.ClientSize.Width;
            int height = panelGame.ClientSize.Height;
            int left = cell.X * width / gridSize;
            int top = cell.Y * height / gridSize;
            int right = (cell.X + 1) * width / gridSize;
            int bottom = (cell.Y + 1) * height / gridSize;
            return Rectangle.FromLTRB(left, top, right, bottom);
        }

        void DrawCell(Graphics g, string texFile, Brush fallback, Rectangle bounds, int inset, bool circle)
        {
            Rectangle target = Rectangle.FromLTRB(
                bounds.Left + inset, bounds.Top + inset,
                bounds.Right - inset, bounds.Bottom - inset);
            if (target.Width <= 0 || target.Height <= 0) return;

            Image img = GameSettings.UseTextures ? Textures.Get(texFile) : null;
            if (img != null)
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.DrawImage(img, target);
            }
            else if (circle)
            {
                g.FillEllipse(fallback, target);
            }
            else
            {
                g.FillRectangle(fallback, target);
            }
        }

        // =====================================================================
        // 9. УПРАВЛЕНИЕ КЛАВИАТУРОЙ
        // =====================================================================

        /// <summary>
        /// Обработчик нажатий клавиш: стрелки/WASD - движение, пробел - пауза,
        /// Enter - старт, Esc - выход в меню.
        /// </summary>
        void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Нажали клавишу - значит хотим играть, забираем фокус у кнопок
            if (!panelGame.Focused) panelGame.Focus();

            // Стрелки и пробел не должны "нажимать" кнопки и переключать фокус по форме
            e.Handled = true;
            e.SuppressKeyPress = true;

            // Если нажали стрелку до старта - начинаем игру сами, чтобы не искать кнопку
            bool isArrow = e.KeyCode == Keys.Up || e.KeyCode == Keys.W ||
                           e.KeyCode == Keys.Down || e.KeyCode == Keys.S ||
                           e.KeyCode == Keys.Left || e.KeyCode == Keys.A ||
                           e.KeyCode == Keys.Right || e.KeyCode == Keys.D;
            if (isArrow && !started && !gameOver)
            {
                buttonStart_Click(sender, e);
            }

            // Поворот змейки. Запрещаем разворот на 180 градусов:
            // если едем вниз, то вверх повернуть нельзя (иначе змейка сразу съест себя)
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
            {
                if (direction.Y != 1) { nextDirection = new Point(0, -1); SoundManager.PlayTurn(); }
            }
            else if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S)
            {
                if (direction.Y != -1) { nextDirection = new Point(0, 1); SoundManager.PlayTurn(); }
            }
            else if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A)
            {
                if (direction.X != 1) { nextDirection = new Point(-1, 0); SoundManager.PlayTurn(); }
            }
            else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D)
            {
                if (direction.X != -1) { nextDirection = new Point(1, 0); SoundManager.PlayTurn(); }
            }
            else if (e.KeyCode == Keys.Space)
            {
                buttonPause_Click(sender, e);      // пауза / продолжение
            }
            else if (e.KeyCode == Keys.Enter)
            {
                buttonStart_Click(sender, e);      // старт
            }
            else if (e.KeyCode == Keys.Escape)
            {
                buttonMenu_Click(sender, e);       // выход в главное меню
            }
            else if (e.KeyCode == Keys.F11)
            {
                ToggleFullscreen();                // вкл/выкл полноэкранный режим
            }

            panelGame.Focus(); // фокус снова на поле, чтобы следующая клавиша тоже дошла
        }

        // =====================================================================
        // 10. КНОПКИ
        // =====================================================================

        /// <summary>Кнопка "Старт": запускает игру (или снимает паузу).</summary>
        void buttonStart_Click(object sender, EventArgs e)
        {
            if (gameOver) ResetGame();                       // после проигрыша начинаем заново
            if (started && !paused) { panelGame.Focus(); return; } // уже играем - ничего не делаем

            started = true;
            paused = false;

            UpdateSpeed();       // выставляем нужную скорость
            gameTimer.Start();
            music.Start();      // включаем фоновую музыку

            labelStatus.Text = "Игра идёт...";
            panelGame.Focus();
        }

        /// <summary>Кнопка "Пауза": останавливает и снова запускает игру.</summary>
        void buttonPause_Click(object sender, EventArgs e)
        {
            if (!started || gameOver) return;   // на паузу можно ставить только идущую игру

            paused = !paused;                   // переключаем флаг

            if (paused)
            {
                gameTimer.Stop();
                music.Stop();
                labelStatus.Text = "Пауза";
            }
            else
            {
                gameTimer.Start();
                music.Start();
                labelStatus.Text = "Игра идёт...";
            }

            panelGame.Focus();
        }

        /// <summary>Кнопка "Заново": возвращает игру в начальное состояние.</summary>
        void buttonRestart_Click(object sender, EventArgs e)
        {
            ResetGame();
            music.RestartFromBeginning();   // и музыка начинается заново
            panelGame.Focus();
        }

        /// <summary>Кнопка "В меню": останавливает игру и закрывает окно.</summary>
        void buttonMenu_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
            music.Stop();
            this.Close();   // управление вернётся в главное меню
        }

        // =====================================================================
        // 11. ПОДПИСИ СО СТАТИСТИКОЙ
        // =====================================================================

        // Запоминаем последние показанные значения, чтобы не переписывать
        // подписи без необходимости (лишние обновления Text тоже вызывают перерисовку).
        int lastScore = -1, lastLevel = -1, lastLength = -1;

        /// <summary>Обновляет подписи "Счёт", "Уровень" и "Длина", если значения изменились.</summary>
        void UpdateLabels()
        {
            if (score != lastScore)
            {
                labelScore.Text = "Счёт: " + score;
                lastScore = score;
            }

            if (level != lastLevel)
            {
                labelLevel.Text = "Уровень: " + level;
                lastLevel = level;
            }

            if (snake.Count != lastLength)
            {
                labelLength.Text = "Длина: " + snake.Count;
                lastLength = snake.Count;
            }
        }

        // =====================================================================
        // 12. ПОЛНОЭКРАННЫЙ РЕЖИМ
        // Поле растягивается и центрируется, панель управления уезжает вправо,
        // чтобы не перекрывать игровое поле. Возврат — та же кнопка или F11.
        // =====================================================================

        /// <summary>
        /// Раскладывает элементы окна для полноэкранного/оконного режима.
        /// В полноэкранном режиме поле — большой квадрат по центру, а громкость,
        /// подсказки и кнопка переключения режима прижаты к правому краю.
        /// </summary>
        void ApplyFullscreenLayout(bool on)
        {
            if (on)
            {
                int cw = ClientSize.Width, ch = ClientSize.Height;
                int left = 20, top = 70, right = 190, bottom = 20;
                int availW = Math.Max(100, cw - left - right);
                int availH = Math.Max(100, ch - top - bottom);
                int s = Math.Min(availW, availH);          // сторона квадратного поля
                int bx = left + (availW - s) / 2;
                int by = top + (availH - s) / 2;
                panelGame.Location = new Point(bx, by);
                panelGame.Size = new Size(s, s);

                int rx = cw - 180;
                trackBarVolume.Location = new Point(rx, 70);
                labelVolume.Location = new Point(rx, 115);
                labelTrack.Location = new Point(rx, 135);
                labelHint.Location = new Point(rx, 195);
                labelHint.Size = new Size(170, 150);
            }
            else
            {
                panelGame.Location = new Point(12, 70);
                panelGame.Size = new Size(500, 500);
                trackBarVolume.Location = new Point(530, 70);
                labelVolume.Location = new Point(530, 115);
                labelTrack.Location = new Point(530, 135);
                labelHint.Location = new Point(530, 195);
                labelHint.Size = new Size(145, 120);
            }
            panelGame.Invalidate();
        }

        /// <summary>Переключает между полноэкранным и оконным режимом.</summary>
        void ToggleFullscreen()
        {
            GameSettings.Fullscreen = !GameSettings.Fullscreen;
        }

        void GameSettings_FullscreenChanged(bool fullscreen)
        {
            SetFullscreen(fullscreen);
        }

        void SetFullscreen(bool fullscreen)
        {
            isFullscreen = fullscreen;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = fullscreen ? FormWindowState.Maximized : FormWindowState.Normal;
            ApplyFullscreenLayout(fullscreen);
        }
    }
}
