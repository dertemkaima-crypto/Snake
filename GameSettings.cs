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
        /// <summary>Базовая скорость: интервал таймера в миллисекундах (чем меньше, тем быстрее).</summary>
        public static int BaseSpeed = 120;

        /// <summary>Сколько миллисекунд убирать из интервала за каждый съеденный сегмент.</summary>
        public static int Acceleration = 2;

        /// <summary>Размер сетки: 15, 20 или 25 клеток по стороне.</summary>
        public static int GridSize = 20;

        /// <summary>Разрешить проходить сквозь стены (телепортация через границу поля).</summary>
        public static bool ThroughWalls = false;
    }
}
