using System;

namespace Snake
{
    /// <summary>
    /// Общие настройки сложности игры.
    /// Класс static, то есть значения одни на всю программу: их заполняет
    /// окно настроек, а читает окно игры. Так не нужно передавать параметры
    /// через конструкторы форм.
    /// </summary>
    public static class GameSettings
    {
        // Текущее значение режима, общее для всех открытых окон приложения.
        private static bool fullscreen;

        /// <summary>Сообщает открытым окнам, что нужно переключить режим отображения.</summary>
        public static event Action<bool> FullscreenChanged;

        /// <summary>Определяет полноэкранный режим для открытых и новых окон.</summary>
        public static bool Fullscreen
        {
            get { return fullscreen; }
            set
            {
                if (fullscreen == value) return;
                fullscreen = value;
                FullscreenChanged?.Invoke(fullscreen);
            }
        }

        /// <summary>Базовая скорость: интервал таймера в миллисекундах (чем меньше, тем быстрее).</summary>
        public static int BaseSpeed = 120;

        /// <summary>Сколько миллисекунд убирать из интервала за каждый съеденный сегмент.</summary>
        public static int Acceleration = 2;

        /// <summary>Размер сетки: 15, 20 или 25 клеток по стороне.</summary>
        public static int GridSize = 20;

        /// <summary>Разрешить проходить сквозь стены (телепортация через границу поля).</summary>
        public static bool ThroughWalls = false;

        /// <summary>Шанс появления бонуса за один шаг таймера, в процентах (0..15).</summary>
        public static int BonusChance = 2;

        /// <summary>Рисовать ли текстуры из папки Textures (true) или стандартные цветные фигуры (false).</summary>
        public static bool UseTextures = true;

        /// <summary>Выбранная сложность: 0 — своя настройка, 1 — лёгкая, 2 — средняя, 3 — сложная.</summary>
        public static int DifficultyPreset = 0;
    }
}
