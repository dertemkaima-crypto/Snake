using Snake;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace Snake
{
    /// <summary>
    /// Окно настроек сложности. Открывается из главного меню.
    /// Сложность задаётся ползунками (скорость, ускорение, размер поля,
    /// частота бонусов) и двумя переключателями (стены, текстуры).
    /// Значения хранятся в статическом классе GameSettings, поэтому их
    /// сразу видит окно игры.
    /// </summary>
    public partial class SettingsForm : Form
    {
        /// <summary>Создаёт окно и заполняет элементы текущими значениями игровых настроек.</summary>
        public SettingsForm()
        {
            InitializeComponent();   // создаёт все поля из Designer.cs

            // ---- оформление в едином стиле ----
            Theme.ApplyForm(this, "Настройки сложности");
            Theme.ApplyChrome(this, "Настройки сложности", ToggleFullscreen);
            Theme.StyleLabel(labelDifficulty);
            Theme.StyleLabel(labelSpeed);
            Theme.StyleLabel(labelSpeedVal);
            Theme.StyleLabel(labelAccel);
            Theme.StyleLabel(labelAccelVal);
            Theme.StyleLabel(labelGrid);
            Theme.StyleLabel(labelGridVal);
            Theme.StyleLabel(labelBonus);
            Theme.StyleLabel(labelBonusVal);
            Theme.StyleButton(buttonOk);
            Theme.StyleButtonSecondary(buttonCancel);
            Theme.StyleButtonSecondary(buttonOpenTextures);
            comboDifficulty.BackColor = Theme.Surface;
            comboDifficulty.ForeColor = Theme.TextLight;
            comboDifficulty.SelectedIndex = Math.Max(0, Math.Min(3, GameSettings.DifficultyPreset));

            // ---- показываем текущие настройки из GameSettings ----
            trackSpeed.Value = GameSettings.BaseSpeed;
            trackAccel.Value = GameSettings.Acceleration;
            trackGrid.Value = GridToIndex(GameSettings.GridSize);
            trackBonus.Value = GameSettings.BonusChance;
            checkWalls.Checked = GameSettings.ThroughWalls;
            checkTextures.Checked = GameSettings.UseTextures;
            UpdateLabels();

            // ---- обновление подписей при движении ползунков ----
            trackSpeed.Scroll += (s, e) => UpdateLabels();
            trackAccel.Scroll += (s, e) => UpdateLabels();
            trackGrid.Scroll += (s, e) => UpdateLabels();
            trackBonus.Scroll += (s, e) => UpdateLabels();
            trackSpeed.Scroll += (s, e) => MarkCustomDifficulty();
            trackAccel.Scroll += (s, e) => MarkCustomDifficulty();
            trackGrid.Scroll += (s, e) => MarkCustomDifficulty();
            trackBonus.Scroll += (s, e) => MarkCustomDifficulty();
            checkWalls.CheckedChanged += (s, e) => MarkCustomDifficulty();
            comboDifficulty.SelectedIndexChanged += comboDifficulty_SelectedIndexChanged;

            // ---- обработчики кнопок ----
            buttonOk.Click += buttonOk_Click;
            buttonCancel.Click += buttonCancel_Click;
            buttonOpenTextures.Click += buttonOpenTextures_Click;

            // F11 переключает полноэкранный режим
            this.KeyPreview = true;
            this.KeyDown += SettingsForm_KeyDown;
            this.Resize += (s, e) => responsiveLayout?.Apply(isFullscreen);
            GameSettings.FullscreenChanged += GameSettings_FullscreenChanged;
            this.FormClosed += (s, e) => GameSettings.FullscreenChanged -= GameSettings_FullscreenChanged;

            LayoutContent(false);
            // Сохраняем исходную раскладку до включения полноэкранного режима.
            responsiveLayout = new ResponsiveLayout(this);
            this.FormClosed += (s, e) => responsiveLayout.Dispose();
            SetFullscreen(GameSettings.Fullscreen);
        }

        /// <summary>Переводит размер сетки (15/20/25) в индекс ползунка (0/1/2).</summary>
        static int GridToIndex(int size)
        {
            if (size <= 15) return 0;
            if (size >= 25) return 2;
            return 1;
        }

        /// <summary>Переводит индекс ползунка (0/1/2) в размер сетки (15/20/25).</summary>
        static int IndexToGrid(int index)
        {
            if (index <= 0) return 15;
            if (index >= 2) return 25;
            return 20;
        }

        /// <summary>Обновляет текстовые значения рядом с ползунками.</summary>
        /// <summary>Обновляет текстовые значения рядом с ползунками настроек.</summary>
        void UpdateLabels()
        {
            labelSpeedVal.Text = trackSpeed.Value + " мс";
            labelAccelVal.Text = "+" + trackAccel.Value;
            int g = IndexToGrid(trackGrid.Value);
            labelGridVal.Text = g + "×" + g;
            labelBonusVal.Text = trackBonus.Value + " %";
        }

        // Не даёт изменениям ползунков при выборе пресета переключить его на «свой».
        bool applyingPreset;

        /// <summary>Применяет значения выбранного уровня сложности к элементам формы.</summary>
        void comboDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboDifficulty.SelectedIndex == 0) return;

            applyingPreset = true;
            try
            {
                if (comboDifficulty.SelectedIndex == 1)
                {
                    trackSpeed.Value = 180;
                    trackAccel.Value = 1;
                    trackGrid.Value = 2;
                    trackBonus.Value = 3;
                    checkWalls.Checked = true;
                }
                else if (comboDifficulty.SelectedIndex == 2)
                {
                    trackSpeed.Value = 120;
                    trackAccel.Value = 2;
                    trackGrid.Value = 1;
                    trackBonus.Value = 2;
                    checkWalls.Checked = false;
                }
                else if (comboDifficulty.SelectedIndex == 3)
                {
                    trackSpeed.Value = 65;
                    trackAccel.Value = 6;
                    trackGrid.Value = 0;
                    trackBonus.Value = 1;
                    checkWalls.Checked = false;
                }
                UpdateLabels();
            }
            finally
            {
                // Флаг снимается и при исключении, чтобы ручное редактирование не блокировалось.
                applyingPreset = false;
            }
        }

        /// <summary>Переводит пресет в «свою настройку» после ручного изменения параметра.</summary>
        void MarkCustomDifficulty()
        {
            if (!applyingPreset && comboDifficulty.SelectedIndex != 0)
                comboDifficulty.SelectedIndex = 0;
        }

        /// <summary>Кнопка OK: переносит значения из полей в GameSettings и закрывает окно.</summary>
        void buttonOk_Click(object sender, EventArgs e)
        {
            GameSettings.BaseSpeed = trackSpeed.Value;
            GameSettings.Acceleration = trackAccel.Value;
            GameSettings.GridSize = IndexToGrid(trackGrid.Value);
            GameSettings.BonusChance = trackBonus.Value;
            GameSettings.ThroughWalls = checkWalls.Checked;
            GameSettings.UseTextures = checkTextures.Checked;
            GameSettings.DifficultyPreset = comboDifficulty.SelectedIndex;

            DialogResult = DialogResult.OK;   // сообщаем, что настройки сохранены
            Close();
        }

        /// <summary>Кнопка Отмена: закрывает окно без сохранения изменений.</summary>
        void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>Открывает папку Textures в проводнике, чтобы было проще подложить свои текстуры.</summary>
        void buttonOpenTextures_Click(object sender, EventArgs e)
        {
            try
            {
                // Создаём папку, если пользователь ещё не добавлял туда файлы
                if (!Directory.Exists(Textures.Folder))
                    Directory.CreateDirectory(Textures.Folder);
                Process.Start(new ProcessStartInfo(Textures.Folder) { UseShellExecute = true });
            }
            catch { /* если не открылось — просто ничего не делаем */ }
        }

        // =====================================================================
        // ПОЛНОЭКРАННЫЙ РЕЖИМ
        // =====================================================================

        /// <summary>Находимся ли в полноэкранном режиме.</summary>
        bool isFullscreen = false;
        ResponsiveLayout responsiveLayout;

        /// <summary>Исходные позиции элементов (запоминаются при первом вызове).</summary>
        System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Point> originalPos = null;

        /// <summary>Центрирует всю группу элементов в полноэкранном режиме.</summary>
        void LayoutContent(bool full)
        {
            if (originalPos == null)
            {
                originalPos = new System.Collections.Generic.Dictionary<System.Windows.Forms.Control, System.Drawing.Point>();
                foreach (System.Windows.Forms.Control c in Controls)
                {
                    if (c.Dock == DockStyle.Top) continue;
                    System.Drawing.Point position = c.Location;
                    if (c != labelDifficulty && c != comboDifficulty)
                        position.Y += 50;
                    originalPos[c] = position;
                }
            }

            if (full)
            {
                int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
                foreach (var kv in originalPos)
                {
                    System.Drawing.Point p = kv.Value;
                    minX = System.Math.Min(minX, p.X);
                    minY = System.Math.Min(minY, p.Y);
                    maxX = System.Math.Max(maxX, p.X + kv.Key.Width);
                    maxY = System.Math.Max(maxY, p.Y + kv.Key.Height);
                }
                int dx = (ClientSize.Width - (maxX - minX)) / 2 - minX;
                int dy = (ClientSize.Height - (maxY - minY)) / 2 - minY;
                foreach (var kv in originalPos)
                    kv.Key.Location = new System.Drawing.Point(kv.Value.X + dx, kv.Value.Y + dy);
            }
            else
            {
                foreach (var kv in originalPos)
                    kv.Key.Location = kv.Value;
            }
        }

        /// <summary>Переключает полноэкранный/оконный режим.</summary>
        void ToggleFullscreen()
        {
            GameSettings.Fullscreen = !GameSettings.Fullscreen;
        }

        /// <summary>Обновляет окно настроек при изменении общего полноэкранного режима.</summary>
        void GameSettings_FullscreenChanged(bool fullscreen)
        {
            SetFullscreen(fullscreen);
        }

        /// <summary>Переключает состояние окна и масштабирует элементы настроек.</summary>
        void SetFullscreen(bool fullscreen)
        {
            isFullscreen = fullscreen;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = fullscreen ? FormWindowState.Maximized : FormWindowState.Normal;
            responsiveLayout.Apply(fullscreen);
        }

        /// <summary>Клавиша F11 — вкл/выкл полноэкранный режим.</summary>
        void SettingsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11) { ToggleFullscreen(); e.Handled = true; }
        }
    }
}
