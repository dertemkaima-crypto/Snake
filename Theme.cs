using System;
using System.Collections.Generic;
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
        /// <summary>Основной тёмный фон окон.</summary>
        public static readonly Color Background = Color.FromArgb(24, 28, 38);
        /// <summary>Цвет верхних панелей и вторичных поверхностей.</summary>
        public static readonly Color Panel = Color.FromArgb(33, 39, 53);
        /// <summary>Цвет списков и карточек интерфейса.</summary>
        public static readonly Color Surface = Color.FromArgb(44, 52, 70);
        /// <summary>Основной зелёный цвет акцента.</summary>
        public static readonly Color Accent = Color.FromArgb(46, 204, 113);
        /// <summary>Затемнённый вариант акцента для состояний наведения.</summary>
        public static readonly Color AccentDark = Color.FromArgb(35, 155, 85);
        /// <summary>Основной цвет текста на тёмном фоне.</summary>
        public static readonly Color TextLight = Color.FromArgb(236, 240, 241);
        /// <summary>Приглушённый цвет вторичных подписей.</summary>
        public static readonly Color TextMuted = Color.FromArgb(150, 160, 175);

        // ---- шрифты ----
        /// <summary>Единая гарнитура текста интерфейса.</summary>
        public const string FontName = "Segoe UI";
        /// <summary>Крупный шрифт заголовков окон и экранов.</summary>
        public static readonly Font Heading = new Font(FontName, 26, FontStyle.Bold);
        /// <summary>Шрифт основных акцентных кнопок.</summary>
        public static readonly Font SubHead = new Font(FontName, 12, FontStyle.Bold);
        /// <summary>Базовый шрифт элементов интерфейса.</summary>
        public static readonly Font Regular = new Font(FontName, 10);
        /// <summary>Небольшой полужирный шрифт для подписей и заголовка окна.</summary>
        public static readonly Font Caption = new Font(FontName, 9, FontStyle.Bold);

        /// <summary>Применяет тему к форме: фон, цвет текста, шрифт, центрирование при показе.</summary>
        public static void ApplyForm(Form f, string title)
        {
            f.BackColor = Background;
            f.ForeColor = TextLight;
            f.Font = Regular;
            f.Text = title;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.FormBorderStyle = FormBorderStyle.Sizable;
            ApplyControlStyles(f.Controls);
        }

        /// <summary>Рекурсивно применяет базовые цвета и шрифты к элементам формы.</summary>
        static void ApplyControlStyles(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                control.Font = Regular;

                if (control is Label)
                {
                    control.ForeColor = TextLight;
                }
                else if (control is Button)
                {
                    StyleButtonSecondary((Button)control);
                }
                else if (control is CheckBox)
                {
                    control.ForeColor = TextLight;
                    control.BackColor = Background;
                    ((CheckBox)control).UseVisualStyleBackColor = false;
                }
                else if (control is ComboBox)
                {
                    control.ForeColor = TextLight;
                    control.BackColor = Surface;
                    ((ComboBox)control).FlatStyle = FlatStyle.Flat;
                }
                else if (control is TrackBar)
                {
                    control.BackColor = Panel;
                }

                ApplyControlStyles(control.Controls);
            }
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
            titleLabel.Font = Caption;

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

        /// <summary>Создаёт плоскую кнопку управления в стиле верхней панели.</summary>
        private static Button CreateChromeButton(string text, bool close = false)
        {
            Button button = new Button();
            button.Text = text;
            button.Size = new Size(40, 38);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Panel;
            button.ForeColor = TextLight;
            button.Font = Caption;
            button.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.MouseEnter += (s, e) =>
                button.BackColor = close ? Color.FromArgb(196, 64, 64) : Surface;
            button.MouseLeave += (s, e) => button.BackColor = Panel;
            return button;
        }

        /// <summary>Выравнивает системные кнопки у правого края окна.</summary>
        private static void PositionChromeButtons(Form form, Button minimize, Button fullscreen, Button close)
        {
            minimize.Location = new Point(form.ClientSize.Width - 120, 0);
            fullscreen.Location = new Point(form.ClientSize.Width - 80, 0);
            close.Location = new Point(form.ClientSize.Width - 40, 0);
        }

        /// <summary>Освобождает захват мыши для перемещения окна без системной рамки.</summary>
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        /// <summary>Передаёт Windows сообщение для перетаскивания пользовательского заголовка.</summary>
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        /// <summary>Запускает системное перемещение формы за пользовательскую верхнюю панель.</summary>
        private static void DragWindow(Form form)
        {
            ReleaseCapture();
            // WM_NCLBUTTONDOWN и HTCAPTION сообщают Windows, что пользователь тянет заголовок окна.
            SendMessage(form.Handle, 0xA1, 0xF012, 0);
        }
    }

    /// <summary>Сохраняет исходную раскладку формы и пересчитывает её при масштабировании.</summary>
    sealed class ResponsiveLayout : IDisposable
    {
        /// <summary>Снимок исходных размеров, шрифта и привязок отдельного элемента.</summary>
        sealed class ControlState
        {
            public Control Control;             // исходный контрол
            public Rectangle Bounds;             // его положение и размер до масштабирования
            public Font OriginalFont;            // исходный шрифт, который нужно восстановить
            public Font ScaledFont;              // временный масштабированный шрифт
            public bool IsDocked;                // элемент управляется Dock вместо координат
            public AnchorStyles Anchor;           // привязка краёв до изменения размеров
            public Size ParentClientSize;         // исходный размер родителя для расчёта отступов
        }

        readonly Form form;
        readonly Size originalClientSize;
        readonly List<ControlState> states = new List<ControlState>();
        float currentScale = -1f;

        /// <summary>Текущий единый коэффициент увеличения элементов.</summary>
        public float Scale { get; private set; } = 1f;
        /// <summary>Смещение масштабированной группы относительно центра формы.</summary>
        public Point Offset { get; private set; } = Point.Empty;

        /// <summary>Снимает исходные параметры формы и всех вложенных контролов.</summary>
        public ResponsiveLayout(Form form)
        {
            this.form = form;
            originalClientSize = form.ClientSize;
            CaptureControls(form.Controls);
        }

        /// <summary>Сохраняет исходные параметры контролов, включая вложенные элементы.</summary>
        void CaptureControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                states.Add(new ControlState
                {
                    Control = control,
                    Bounds = control.Bounds,
                    OriginalFont = control.Font,
                    IsDocked = control.Dock != DockStyle.None,
                    Anchor = control.Anchor,
                    ParentClientSize = control.Parent.ClientSize
                });
                CaptureControls(control.Controls);
            }
        }

        /// <summary>Восстанавливает исходную раскладку либо подгоняет её под текущий размер формы.</summary>
        public void Apply(bool enabled)
        {
            // Берём меньший коэффициент по ширине/высоте, чтобы вся группа поместилась без искажения пропорций.
            float scale = enabled && originalClientSize.Width > 0 && originalClientSize.Height > 0
                ? Math.Min((float)form.ClientSize.Width / originalClientSize.Width,
                           (float)form.ClientSize.Height / originalClientSize.Height)
                : 1f;
            scale = Math.Max(0.5f, scale);

            // Центрируем группу, если соотношение сторон экрана отличается от исходного окна.
            int offsetX = enabled ? (int)((form.ClientSize.Width - originalClientSize.Width * scale) / 2f) : 0;
            int offsetY = enabled ? (int)((form.ClientSize.Height - originalClientSize.Height * scale) / 2f) : 0;
            Scale = scale;
            Offset = new Point(offsetX, offsetY);

            foreach (ControlState state in states)
            {
                Control control = state.Control;
                Rectangle bounds = state.Bounds;
                int x = (int)Math.Round(bounds.X * scale);
                int y = (int)Math.Round(bounds.Y * scale);
                int width = Math.Max(1, (int)Math.Round(bounds.Width * scale));
                int height = Math.Max(1, (int)Math.Round(bounds.Height * scale));

                if (control.Parent == form && !state.IsDocked)
                {
                    x += offsetX;
                    y += offsetY;
                }

                if ((state.Anchor & AnchorStyles.Right) != 0 && !state.IsDocked)
                {
                    // Сохраняем исходный отступ от правого края для элементов с Anchor.Right.
                    int parentWidth = control.Parent == form
                        ? (int)Math.Round(originalClientSize.Width * scale)
                        : control.Parent.ClientSize.Width;
                    int parentOffset = control.Parent == form ? offsetX : 0;
                    x = parentOffset + parentWidth -
                        (int)Math.Round((state.ParentClientSize.Width - bounds.Right) * scale) - width;
                }

                if ((state.Anchor & AnchorStyles.Bottom) != 0 && !state.IsDocked)
                {
                    // Аналогично сохраняем нижний отступ для Anchor.Bottom.
                    int parentHeight = control.Parent == form
                        ? (int)Math.Round(originalClientSize.Height * scale)
                        : control.Parent.ClientSize.Height;
                    int parentOffset = control.Parent == form ? offsetY : 0;
                    y = parentOffset + parentHeight -
                        (int)Math.Round((state.ParentClientSize.Height - bounds.Bottom) * scale) - height;
                }

                if (!state.IsDocked)
                    control.Bounds = new Rectangle(x, y, width, height);
                else
                    // Dock самостоятельно задаёт положение и ширину, поэтому меняем только высоту.
                    control.Height = height;

                if (Math.Abs(currentScale - scale) > 0.001f)
                {
                    if (state.ScaledFont != null)
                    {
                        control.Font = state.OriginalFont;
                        state.ScaledFont.Dispose();
                        state.ScaledFont = null;
                    }

                    if (Math.Abs(scale - 1f) > 0.001f)
                    {
                        // Создаём отдельный шрифт для масштаба, не меняя общий ресурс Theme.
                        state.ScaledFont = new Font(state.OriginalFont.FontFamily,
                            Math.Max(6f, state.OriginalFont.Size * scale), state.OriginalFont.Style,
                            state.OriginalFont.Unit, state.OriginalFont.GdiCharSet,
                            state.OriginalFont.GdiVerticalFont);
                        control.Font = state.ScaledFont;
                    }
                    else
                    {
                        control.Font = state.OriginalFont;
                    }
                }
            }

            currentScale = scale;
        }

        /// <summary>Освобождает созданные шрифты и возвращает контролам исходные.</summary>
        public void Dispose()
        {
            foreach (ControlState state in states)
            {
                if (state.ScaledFont != null)
                {
                    state.Control.Font = state.OriginalFont;
                    state.ScaledFont.Dispose();
                    state.ScaledFont = null;
                }
            }
        }
    }
}
