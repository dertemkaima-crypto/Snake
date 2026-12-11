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
            labelSubtitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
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
            this.Resize += (s, e) => { if (isFullscreen) LayoutContent(true); };
            GameSettings.FullscreenChanged += GameSettings_FullscreenChanged;
            this.FormClosed += (s, e) => GameSettings.FullscreenChanged -= GameSettings_FullscreenChanged;

            LayoutContent(false); // расставляем элементы по местам
            SetFullscreen(GameSettings.Fullscreen);
        }

        /// <summary>Хранит, находимся ли мы в полноэкранном режиме.</summary>
        bool isFullscreen = false;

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

        [DllImport("user32.dll")]
        static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        void SetupTitleBar()
        {
            titleBar.BackColor = Theme.Panel;
            titleBarText.ForeColor = Theme.TextLight;
            titleBarText.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            ConfigureChromeButton(buttonMinimize);
            ConfigureChromeButton(buttonChromeFullscreen);
            ConfigureChromeButton(buttonChromeClose, true);

            buttonMinimize.Click += (s, e) => WindowState = FormWindowState.Minimized;
            buttonChromeFullscreen.Click += (s, e) => ToggleFullscreen();
            buttonChromeClose.Click += (s, e) => Close();

            titleBar.MouseDown += TitleBar_MouseDown;
            titleBarText.MouseDown += TitleBar_MouseDown;
        }

        void ConfigureChromeButton(Button button, bool close = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Theme.Panel;
            button.ForeColor = Theme.TextLight;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.MouseEnter += (s, e) =>
            {
                button.BackColor = close ? Color.FromArgb(196, 64, 64) : Theme.Surface;
            };
            button.MouseLeave += (s, e) => button.BackColor = Theme.Panel;
        }

        void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !isFullscreen)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0xF012, 0);
            }
        }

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

        void MainMenuForm_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush background = new LinearGradientBrush(
                ClientRectangle, Theme.Background, Color.FromArgb(18, 23, 32), 90f))
            {
                e.Graphics.FillRectangle(background, ClientRectangle);
            }

            Rectangle card = new Rectangle(52, 42, ClientSize.Width - 104, 434);
            if (card.Width < 300) card.Width = 300;
            if (card.Height > ClientSize.Height - 84) card.Height = Math.Max(200, ClientSize.Height - 84);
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

        void GameSettings_FullscreenChanged(bool fullscreen)
        {
            SetFullscreen(fullscreen);
        }

        void SetFullscreen(bool fullscreen)
        {
            isFullscreen = fullscreen;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = fullscreen ? FormWindowState.Maximized : FormWindowState.Normal;
            LayoutContent(fullscreen);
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
