using System;
using System.Drawing;
using System.Windows.Forms;

namespace Snake
{
    /// <summary>
    /// Окно выбора уровня. Открывается по кнопке "Играть".
    /// Внешний вид - в LevelSelectForm.Designer.cs, здесь только логика.
    /// Номер уровня после закрытия окна забирает главное меню
    /// через свойство SelectedLevel.
    /// </summary>
    public partial class LevelSelectForm : Form
    {
        /// <summary>Выбранный игроком уровень (1, 2 или 3). По умолчанию первый.</summary>
        public int SelectedLevel = 1;

        public LevelSelectForm()
        {
            InitializeComponent();   // создаёт кнопки из Designer.cs

            // ---- оформление в едином стиле ----
            Theme.ApplyForm(this, "Выбор уровня");
            Theme.ApplyChrome(this, "Выбор уровня", ToggleFullscreen);
            Theme.StyleHeading(labelTitle);
            Theme.StyleButton(buttonLevel1);
            Theme.StyleButton(buttonLevel2);
            Theme.StyleButton(buttonLevel3);

            // ---- обработчики кнопок: каждая выбирает свой уровень ----
            buttonLevel1.Click += (s, e) => Choose(1);
            buttonLevel2.Click += (s, e) => Choose(2);
            buttonLevel3.Click += (s, e) => Choose(3);

            // F11 переключает полноэкранный режим
            this.KeyPreview = true;
            this.KeyDown += LevelSelectForm_KeyDown;
            this.Resize += (s, e) => { if (isFullscreen) LayoutContent(true); };
            GameSettings.FullscreenChanged += GameSettings_FullscreenChanged;
            this.FormClosed += (s, e) => GameSettings.FullscreenChanged -= GameSettings_FullscreenChanged;

            LayoutContent(false);
            SetFullscreen(GameSettings.Fullscreen);
        }

        /// <summary>Находимся ли в полноэкранном режиме.</summary>
        bool isFullscreen = false;

        /// <summary>Центрирует содержимое в полноэкранном режиме, иначе — как в дизайнере.</summary>
        void LayoutContent(bool full)
        {
            int cx = (ClientSize.Width - buttonLevel1.Width) / 2;
            if (full)
            {
                labelTitle.Location = new Point((ClientSize.Width - labelTitle.Width) / 2, Math.Max(30, ClientSize.Height / 2 - 170));
                buttonLevel1.Location = new Point(cx, ClientSize.Height / 2 - 80);
                buttonLevel2.Location = new Point(cx, ClientSize.Height / 2 - 20);
                buttonLevel3.Location = new Point(cx, ClientSize.Height / 2 + 40);
            }
            else
            {
                labelTitle.Location = new Point(56, 51);
                buttonLevel1.Location = new Point(81, 96);
                buttonLevel2.Location = new Point(81, 150);
                buttonLevel3.Location = new Point(81, 203);
            }
        }

        /// <summary>Переключает полноэкранный/оконный режим.</summary>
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
        void LevelSelectForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11) { ToggleFullscreen(); e.Handled = true; }
        }

        /// <summary>
        /// Запоминает выбранный уровень и закрывает окно с результатом OK -
        /// именно этот результат проверяет главное меню.
        /// </summary>
        void Choose(int lvl)
        {
            SelectedLevel = lvl;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
