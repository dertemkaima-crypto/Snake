using Snake;
using System;
using System.Windows.Forms;

namespace Snake
{
    /// <summary>
    /// Окно настроек сложности. Открывается из главного меню.
    /// Внешний вид (поля, галочка, кнопки) описан в SettingsForm.Designer.cs,
    /// здесь только логика: загрузить текущие значения и сохранить новые.
    /// Значения хранятся в статическом классе GameSettings,
    /// поэтому их сразу видит окно игры.
    /// </summary>
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();   // создаёт все поля из Designer.cs

            // ---- показываем текущие настройки из GameSettings ----
            numSpeed.Value = GameSettings.BaseSpeed;
            numAccel.Value = GameSettings.Acceleration;

            comboGrid.SelectedItem = GameSettings.GridSize.ToString(); // выбранный размер сетки
            if (comboGrid.SelectedIndex < 0) comboGrid.SelectedIndex = 1; // если не нашли - 20x20

            checkWalls.Checked = GameSettings.ThroughWalls;

            // ---- обработчики кнопок ----
            buttonOk.Click += buttonOk_Click;
            buttonCancel.Click += buttonCancel_Click;
        }

        /// <summary>
        /// Кнопка OK: переносит значения из полей в GameSettings и закрывает окно.
        /// Проверять диапазоны не нужно - NumericUpDown сам держит Min/Max.
        /// </summary>
        void buttonOk_Click(object sender, EventArgs e)
        {
            GameSettings.BaseSpeed = (int)numSpeed.Value;
            GameSettings.Acceleration = (int)numAccel.Value;
            GameSettings.GridSize = int.Parse(comboGrid.SelectedItem.ToString());
            GameSettings.ThroughWalls = checkWalls.Checked;

            DialogResult = DialogResult.OK;   // сообщаем, что настройки сохранены
            Close();
        }

        /// <summary>Кнопка Отмена: закрывает окно без сохранения изменений.</summary>
        void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
