using System;
using System.Windows.Forms;

namespace Snake
{
    /// <summary>
    /// Точка входа в программу.
    /// Здесь программа запускается: сначала открывается главное меню,
    /// а игра и настройки открываются уже из него.
    /// </summary>
    static class Program
    {
        /// <summary>
        /// Главный метод. Атрибут [STAThread] обязателен для WinForms -
        /// он включает правильную модель потоков для диалогов и буфера обмена.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Включаем современный вид кнопок и элементов управления (стили Windows)
            Application.EnableVisualStyles();

            // Текст в элементах рисуем через GDI+ (нужно для русских букв и шрифтов)
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаем цикл сообщений приложения с главным меню.
            // Когда меню закрывается - программа завершается.
            Application.Run(new MainMenuForm());
        }
    }
}
