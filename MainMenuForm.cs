using Snake;
using System;
using System.Drawing;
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

            // ---- обработчики нажатий ----
            buttonPlay.Click += buttonPlay_Click;          // начать игру (выбор уровня)
            buttonSettings.Click += buttonSettings_Click;  // открыть настройки
            buttonExit.Click += buttonExit_Click;          // закрыть программу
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
