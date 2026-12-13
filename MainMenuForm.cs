using Snake;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Snake
{
    /// <summary>
    /// Главное меню программы (открывается при запуске).
    /// Содержит кнопки "Играть", "Настройки" и "Выход".
    /// Внешний вид и расстановка кнопок описаны в MainMenuForm.Designer.cs,
    /// здесь только логика - обработчики нажатий.
    /// </summary>
    public partial class MainMenuForm : Form
    {
        /// <summary>Создаёт главное меню и подключает обработчики его элементов.</summary>
        public MainMenuForm()
        {
            InitializeComponent();   // создаёт кнопки и заголовок из Designer.cs

            // ---- оформление в едином стиле ----
            Theme.ApplyForm(this, "Змейка");
            Theme.StyleHeading(labelTitle);
            Theme.StyleLabel(labelSubtitle);
            Theme.StyleButton(buttonPlay);
            Theme.StyleButton(buttonSettings);
            Theme.StyleButton(buttonExit);
            labelSubtitle.ForeColor = Theme.TextMuted;
            labelSubtitle.Font = Theme.Caption;
            labelSubtitle.AutoSize = false;

            this.FormBorderStyle = FormBorderStyle.None;
            this.MinimumSize = new Size(520, 520);
            this.DoubleBuffered = true;
            this.Paint += MainMenuForm_Paint;
            SetupTitleBar();
            ApplyButtonHover(buttonPlay, true);
            ApplyButtonHover(buttonSettings, false);
            ApplyButtonHover(buttonExit, false);

            // ---- обработчики нажатий ----
            buttonPlay.Click += buttonPlay_Click;          // начать игру (выбор уровня)
            buttonSettings.Click += buttonSettings_Click;  // открыть настройки
            buttonExit.Click += buttonExit_Click;          // закрыть программу

            // F11 переключает полноэкранный режим
            this.KeyPreview = true;
            this.KeyDown += MainMenuForm_KeyDown;
            this.Resize += (s, e) => responsiveLayout?.Apply(isFullscreen);
            GameSettings.FullscreenChanged += GameSettings_FullscreenChanged;
            this.FormClosed += (s, e) => GameSettings.FullscreenChanged -= GameSettings_FullscreenChanged;

            LayoutContent(false); // расставляем элементы по местам
            // Сохраняем исходную раскладку до включения полноэкранного режима.
            responsiveLayout = new ResponsiveLayout(this);
            this.FormClosed += (s, e) => responsiveLayout.Dispose();
            SetFullscreen(GameSettings.Fullscreen);
        }

        /// <summary>Хранит, находимся ли мы в полноэкранном режиме.</summary>
        bool isFullscreen = false;
        ResponsiveLayout responsiveLayout;

        /// <summary>
        /// Расставляет элементы меню: по центру в полноэкранном режиме,
        /// по умолчанию — как задано в дизайнере.
        /// </summary>
        void LayoutContent(bool full)
        {
            int cx = (ClientSize.Width - buttonPlay.Width) / 2;
            if (full)
            {
                int top = Math.Max(40, ClientSize.Height / 2 - 230);
                labelTitle.Location = new Point((ClientSize.Width - labelTitle.Width) / 2, top);
                labelSubtitle.Location = new Point((ClientSize.Width - labelSubtitle.Width) / 2, top + 56);
                buttonPlay.Location = new Point(cx, top + 120);
                buttonSettings.Location = new Point(cx, top + 190);
                buttonExit.Location = new Point(cx, top + 254);
            }
            else
            {
                labelTitle.Location = new Point((ClientSize.Width - labelTitle.Width) / 2, 68);
                labelSubtitle.Location = new Point((ClientSize.Width - labelSubtitle.Width) / 2, 124);
                buttonPlay.Location = new Point((ClientSize.Width - buttonPlay.Width) / 2, 188);
                buttonSettings.Location = new Point((ClientSize.Width - buttonSettings.Width) / 2, 258);
                buttonExit.Location = new Point((ClientSize.Width - buttonExit.Width) / 2, 322);
            }
        }

        /// <summary>Освобождает захват мыши перед перетаскиванием окна без рамки.</summary>
        [DllImport("user32.dll")]
        static extern bool ReleaseCapture();

        /// <summary>Отправляет оконное сообщение Windows для перемещения формы.</summary>
        [DllImport("user32.dll")]
        static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        /// <summary>Настраивает заголовок окна и его управляющие кнопки.</summary>
        void SetupTitleBar()
        {
            titleBar.BackColor = Theme.Panel;
            titleBarText.ForeColor = Theme.TextLight;
            titleBarText.Font = Theme.Caption;

            ConfigureChromeButton(buttonMinimize);
            ConfigureChromeButton(buttonChromeFullscreen);
            ConfigureChromeButton(buttonChromeClose, true);

            buttonMinimize.Click += (s, e) => WindowState = FormWindowState.Minimized;
            buttonChromeFullscreen.Click += (s, e) => ToggleFullscreen();
            buttonChromeClose.Click += (s, e) => Close();

            titleBar.MouseDown += TitleBar_MouseDown;
            titleBarText.MouseDown += TitleBar_MouseDown;
        }

        /// <summary>Задаёт внешний вид кнопки заголовка и её состояния наведения.</summary>
        void ConfigureChromeButton(Button button, bool close = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Theme.Panel;
            button.ForeColor = Theme.TextLight;
            button.Font = Theme.Caption;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.MouseEnter += (s, e) =>
            {
                button.BackColor = close ? Color.FromArgb(196, 64, 64) : Theme.Surface;
            };
            button.MouseLeave += (s, e) => button.BackColor = Theme.Panel;
        }

        /// <summary>Позволяет перетаскивать окно за пользовательскую верхнюю панель.</summary>
        void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !isFullscreen)
            {
                ReleaseCapture();
                // WM_NCLBUTTONDOWN вместе с HTCAPTION передаёт перемещение окна системе Windows.
                SendMessage(Handle, 0xA1, 0xF012, 0);
            }
        }

        /// <summary>Настраивает цвета наведения и ручную отрисовку текста кнопки.</summary>
        void ApplyButtonHover(Button button, bool primary)
        {
            Color normal = primary ? Theme.Accent : (button == buttonExit ? Theme.Surface : Theme.Panel);
            Color hover = primary ? Theme.AccentDark : Theme.Surface;
            button.MouseEnter += (s, e) => { button.BackColor = hover; button.Invalidate(); };
            button.MouseLeave += (s, e) => { button.BackColor = normal; button.Invalidate(); };
            button.Paint += (s, e) =>
            {
                Button target = (Button)s;
                e.Graphics.Clear(target.BackColor);
                TextRenderer.DrawText(e.Graphics, target.Text, target.Font,
                    target.ClientRectangle, target.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
        }

        /// <summary>Рисует градиентный фон и масштабируемую карточку главного меню.</summary>
        void MainMenuForm_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush background = new LinearGradientBrush(
                ClientRectangle, Theme.Background, Color.FromArgb(18, 23, 32), 90f))
            {
                e.Graphics.FillRectangle(background, ClientRectangle);
            }

            float scale = responsiveLayout == null ? 1f : responsiveLayout.Scale;
            Point offset = responsiveLayout == null ? Point.Empty : responsiveLayout.Offset;
            Rectangle card = new Rectangle(
                offset.X + (int)(52 * scale),
                offset.Y + (int)(42 * scale),
                (int)(416 * scale),
                (int)(434 * scale));
            using (SolidBrush cardBrush = new SolidBrush(Color.FromArgb(235, 29, 35, 48)))
            using (Pen border = new Pen(Color.FromArgb(70, Theme.Accent), 1))
            {
                e.Graphics.FillRectangle(cardBrush, card);
                e.Graphics.DrawRectangle(border, card);
            }

            using (SolidBrush accent = new SolidBrush(Theme.Accent))
            using (Pen dot = new Pen(Color.FromArgb(120, Theme.Accent), 2))
            {
                e.Graphics.FillEllipse(accent, card.Left + 28, card.Top + 28, 10, 10);
                e.Graphics.DrawArc(dot, card.Left + 42, card.Top + 29, 46, 46, 90, 180);
                e.Graphics.FillEllipse(accent, card.Right - 38, card.Bottom - 38, 10, 10);
            }
        }

        /// <summary>Переключает между полноэкранным и оконным режимом.</summary>
        void ToggleFullscreen()
        {
            GameSettings.Fullscreen = !GameSettings.Fullscreen;
        }

        /// <summary>Обновляет меню при изменении общего полноэкранного режима.</summary>
        void GameSettings_FullscreenChanged(bool fullscreen)
        {
            SetFullscreen(fullscreen);
        }

        /// <summary>Меняет состояние окна и применяет масштаб его содержимого.</summary>
        void SetFullscreen(bool fullscreen)
        {
            isFullscreen = fullscreen;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = fullscreen ? FormWindowState.Maximized : FormWindowState.Normal;
            responsiveLayout.Apply(fullscreen);
            Invalidate();
        }

        /// <summary>Клавиша F11 — вкл/выкл полноэкранный режим.</summary>
        void MainMenuForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11) { ToggleFullscreen(); e.Handled = true; }
        }

        /// <summary>
        /// Кнопка "Играть": открывает выбор уровня, затем саму игру.
        /// После выхода из игры главное меню показывается снова.
        /// </summary>
        void buttonPlay_Click(object sender, EventArgs e)
        {
            LevelSelectForm lf = new LevelSelectForm();

            // ShowDialog блокирует меню, пока уровень не выбран или окно не закрыто
            if (lf.ShowDialog(this) == DialogResult.OK)
            {
                this.Hide();                              // прячем меню на время игры
                Form1 game = new Form1(lf.SelectedLevel);  // игра с выбранным уровнем
                game.ShowDialog(this);
                this.Show();                              // вернулись из игры - показываем меню
            }
        }

        /// <summary>
        /// Кнопка "Настройки": открывает окно настроек сложности.
        /// Настройки пишутся в GameSettings и сразу видны игре.
        /// </summary>
        void buttonSettings_Click(object sender, EventArgs e)
        {
            SettingsForm f = new SettingsForm();
            f.ShowDialog(this);
        }

        /// <summary>Кнопка "Выход": закрывает главное меню, а вместе с ним и программу.</summary>
        void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
