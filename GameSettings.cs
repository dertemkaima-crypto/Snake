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
        private static bool fullscreen;

        /// <summary>Raised whenever all application windows should change display mode.</summary>
        public static event Action<bool> FullscreenChanged;

        /// <summary>Whether every open and subsequently created form uses fullscreen mode.</summary>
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

        /// <summary>Selected difficulty preset: 0 custom, 1 easy, 2 medium, 3 hard.</summary>
        public static int DifficultyPreset = 0;
    }
}
