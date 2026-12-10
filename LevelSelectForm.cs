using System;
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

            // ---- обработчики кнопок: каждая выбирает свой уровень ----
            buttonLevel1.Click += (s, e) => Choose(1);
            buttonLevel2.Click += (s, e) => Choose(2);
            buttonLevel3.Click += (s, e) => Choose(3);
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
