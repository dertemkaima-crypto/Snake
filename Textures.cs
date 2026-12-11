using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace Snake
{
    /// <summary>
    /// Загрузка пользовательских текстур из папки <c>Textures</c> рядом с программой.
    /// Каждый объект (змейка, яблоко, бонусы, блоки, порталы) может быть заменён
    /// своей картинкой. Если файл отсутствует — игра рисует стандартные цветные фигуры,
    /// поэтому кастомизация полностью добровольная.
    /// </summary>
    public static class Textures
    {
        /// <summary>Папка с текстурами относительно места запуска программы.</summary>
        public const string Folder = "Textures";

        // Кэш загруженных картинок, чтобы не читать файл с диска каждый кадр.
        private static readonly Dictionary<string, Image> cache = new Dictionary<string, Image>();

        /// <summary>
        /// Возвращает картинку по имени файла (например, "snake_head.png").
        /// Если файла нет или он битый — возвращает <c>null</c>.
        /// </summary>
        public static Image Get(string fileName)
        {
            if (cache.TryGetValue(fileName, out Image img)) return img;

            string path = Path.Combine(Folder, fileName);
            if (File.Exists(path))
            {
                try { img = Image.FromFile(path); }
                catch { img = null; }
            }

            cache[fileName] = img;
            return img;
        }

        /// <summary>Сбрасывает кэш — пригодится, если пользователь добавил новые файлы в папку.</summary>
        public static void Reload()
        {
            foreach (var img in cache.Values)
                img?.Dispose();
            cache.Clear();
        }
    }
}
