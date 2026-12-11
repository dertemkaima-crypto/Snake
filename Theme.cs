using System;
using System.Drawing;
using System.Windows.Forms;

namespace Snake
{
    /// <summary>
    /// Единая тёмная тема оформления всех окон игры.
    /// Цвета, шрифты и способы стилизации кнопок/подписей вынесены сюда,
    /// чтобы каждое окно (меню, выбор уровня, настройки, игра) выглядело одинаково.
    /// </summary>
    public static class Theme
    {
        // ---- палитра ----
        public static readonly Color Background = Color.FromArgb(24, 28, 38);    // тёмно-синий фон окна
        public static readonly Color Panel      = Color.FromArgb(33, 39, 53);    // чуть светлее фона
        public static readonly Color Surface    = Color.FromArgb(44, 52, 70);    // поверхности/карточки
        public static readonly Color Accent     = Color.FromArgb(46, 204, 113);  // зелёный акцент (змейка)
        public static readonly Color AccentDark = Color.FromArgb(35, 155, 85);   // тёмно-зелёный
        public static readonly Color TextLight  = Color.FromArgb(236, 240, 241); // основной светлый текст
        public static readonly Color TextMuted  = Color.FromArgb(150, 160, 175); // приглушённый текст

        // ---- шрифты ----
        public static readonly Font Heading = new Font("Segoe UI", 26, FontStyle.Bold);
        public static readonly Font SubHead = new Font("Segoe UI", 12, FontStyle.Bold);
        public static readonly Font Regular = new Font("Segoe UI", 10);

        /// <summary>Применяет тему к форме: фон, цвет текста, шрифт, центрирование при показе.</summary>
        public static void ApplyForm(Form f, string title)
        {
            f.BackColor = Background;
            f.ForeColor = TextLight;
            f.Font = Regular;
            f.Text = title;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.FormBorderStyle = FormBorderStyle.Sizable;
        }

        /// <summary>Основная (акцентная) кнопка: зелёная, без рамки, с белым текстом.</summary>
        public static void StyleButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Accent;
            b.ForeColor = Color.White;
            b.Font = SubHead;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        /// <summary>Вторичная кнопка: тёмная с зелёной рамкой.</summary>
        public static void StyleButtonSecondary(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Accent;
            b.BackColor = Panel;
            b.ForeColor = TextLight;
            b.Font = SubHead;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        /// <summary>Подпись-заголовок (крупный жирный светлый текст).</summary>
        public static void StyleHeading(Label l)
        {
            l.ForeColor = TextLight;
            l.Font = Heading;
            l.AutoSize = true;
        }

        /// <summary>Обычная подпись в стиле темы.</summary>
        public static void StyleLabel(Label l)
        {
            l.ForeColor = TextLight;
            l.Font = Regular;
        }

        /// <summary>
        /// Добавляет на форму единую верхнюю панель с свертыванием,
        /// полноэкранным режимом и закрытием окна.
        /// </summary>
        public static void ApplyChrome(Form form, string title, Action toggleFullscreen)
        {
            form.FormBorderStyle = FormBorderStyle.None;
            form.Text = title;

            Panel titleBar = new Panel();
            titleBar.Dock = DockStyle.Top;
            titleBar.Height = 38;
            titleBar.BackColor = Panel;

            Label titleLabel = new Label();
            titleLabel.Text = title.ToUpper();
            titleLabel.Location = new Point(14, 11);
            titleLabel.AutoSize = true;
            titleLabel.ForeColor = TextLight;
            titleLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            Button minimize = CreateChromeButton("_");
            Button fullscreen = CreateChromeButton("[]");
            Button close = CreateChromeButton("X", true);

            minimize.Click += (s, e) => form.WindowState = FormWindowState.Minimized;
            fullscreen.Click += (s, e) => toggleFullscreen();
            close.Click += (s, e) => form.Close();

            titleBar.Controls.Add(titleLabel);
            titleBar.Controls.Add(minimize);
            titleBar.Controls.Add(fullscreen);
            titleBar.Controls.Add(close);
            form.Controls.Add(titleBar);
            titleBar.BringToFront();

            PositionChromeButtons(form, minimize, fullscreen, close);
            form.Resize += (s, e) => PositionChromeButtons(form, minimize, fullscreen, close);

            titleBar.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && form.WindowState != FormWindowState.Maximized)
                    DragWindow(form);
            };
            titleLabel.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && form.WindowState != FormWindowState.Maximized)
                    DragWindow(form);
            };

            form.KeyPreview = true;
        }

        private static Button CreateChromeButton(string text, bool close = false)
        {
            Button button = new Button();
            button.Text = text;
            button.Size = new Size(40, 38);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Panel;
            button.ForeColor = TextLight;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.MouseEnter += (s, e) =>
                button.BackColor = close ? Color.FromArgb(196, 64, 64) : Surface;
            button.MouseLeave += (s, e) => button.BackColor = Panel;
            return button;
        }

        private static void PositionChromeButtons(Form form, Button minimize, Button fullscreen, Button close)
        {
            minimize.Location = new Point(form.ClientSize.Width - 120, 0);
            fullscreen.Location = new Point(form.ClientSize.Width - 80, 0);
            close.Location = new Point(form.ClientSize.Width - 40, 0);
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private static void DragWindow(Form form)
        {
            ReleaseCapture();
            SendMessage(form.Handle, 0xA1, 0xF012, 0);
        }
    }
}
