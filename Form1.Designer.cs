// ============================================================================
//  Файл: Form1.Designer.cs
//  Этот файл создаётся автоматически дизайнером Visual Studio, но при желании
//  его можно править и руками. Здесь только описания элементов управления
//  (кнопки, поле, подписи) и их расположение. Логики игры тут нет.
// ============================================================================
namespace Snake
{
    partial class Form1
    {
        // Список компонентов, которые нужно освободить при закрытии окна
        private System.ComponentModel.IContainer components = null;

        // ---- элементы управления игрового окна ----
        private BufferedPanel panelGame;                 // игровое поле (панель с двойной буферизацией)
        private System.Windows.Forms.Label labelScore;   // подпись "Счёт"
        private System.Windows.Forms.Label labelLevel;   // подпись "Уровень"
        private System.Windows.Forms.Label labelLength;  // подпись "Длина"
        private System.Windows.Forms.Label labelStatus;  // подпись состояния (пауза / игра идёт / победа)
        private System.Windows.Forms.Button buttonStart;    // кнопка "Старт"
        private System.Windows.Forms.Button buttonPause;    // кнопка "Пауза"
        private System.Windows.Forms.Button buttonRestart;  // кнопка "Заново"
        private System.Windows.Forms.Button buttonMenu;     // кнопка "В меню"
        private System.Windows.Forms.TrackBar trackBarVolume; // ползунок громкости
        private System.Windows.Forms.Label labelVolume;   // подпись под ползунком
        private System.Windows.Forms.Label labelTrack;    // инфо о папке с музыкой
        private System.Windows.Forms.Label labelHint;     // подсказка по управлению

        /// <summary>
        /// Освобождает ресурсы окна при его закрытии.
        /// Метод стандартный, его создаёт сама Visual Studio.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Создаёт и настраивает все элементы управления игрового окна.
        /// Вызывается один раз из конструктора Form1.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelGame = new Snake.BufferedPanel();
            this.labelScore = new System.Windows.Forms.Label();
            this.labelLevel = new System.Windows.Forms.Label();
            this.labelLength = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.buttonStart = new System.Windows.Forms.Button();
            this.buttonPause = new System.Windows.Forms.Button();
            this.buttonRestart = new System.Windows.Forms.Button();
            this.buttonMenu = new System.Windows.Forms.Button();
            this.trackBarVolume = new System.Windows.Forms.TrackBar();
            this.labelVolume = new System.Windows.Forms.Label();
            this.labelTrack = new System.Windows.Forms.Label();
            this.labelHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarVolume)).BeginInit();
            this.SuspendLayout();
            // 
            // panelGame
            // 
            this.panelGame.BackColor = System.Drawing.Color.White;
            this.panelGame.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelGame.Location = new System.Drawing.Point(12, 70);
            this.panelGame.Name = "panelGame";
            this.panelGame.Size = new System.Drawing.Size(500, 500);
            this.panelGame.TabIndex = 0;
            this.panelGame.TabStop = true;
            // 
            // labelScore
            // 
            this.labelScore.AutoSize = true;
            this.labelScore.Location = new System.Drawing.Point(12, 12);
            this.labelScore.Name = "labelScore";
            this.labelScore.Size = new System.Drawing.Size(42, 13);
            this.labelScore.TabIndex = 11;
            this.labelScore.Text = "Счёт: 0";
            // 
            // labelLevel
            // 
            this.labelLevel.AutoSize = true;
            this.labelLevel.Location = new System.Drawing.Point(110, 12);
            this.labelLevel.Name = "labelLevel";
            this.labelLevel.Size = new System.Drawing.Size(63, 13);
            this.labelLevel.TabIndex = 10;
            this.labelLevel.Text = "Уровень: 1";
            // 
            // labelLength
            // 
            this.labelLength.AutoSize = true;
            this.labelLength.Location = new System.Drawing.Point(210, 12);
            this.labelLength.Name = "labelLength";
            this.labelLength.Size = new System.Drawing.Size(52, 13);
            this.labelLength.TabIndex = 9;
            this.labelLength.Text = "Длина: 3";
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(320, 12);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(86, 13);
            this.labelStatus.TabIndex = 8;
            this.labelStatus.Text = "Нажмите Старт";
            // 
            // buttonStart
            // 
            this.buttonStart.Location = new System.Drawing.Point(12, 35);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(75, 23);
            this.buttonStart.TabIndex = 6;
            this.buttonStart.Text = "Старт";
            // 
            // buttonPause
            // 
            this.buttonPause.Location = new System.Drawing.Point(93, 35);
            this.buttonPause.Name = "buttonPause";
            this.buttonPause.Size = new System.Drawing.Size(75, 23);
            this.buttonPause.TabIndex = 5;
            this.buttonPause.Text = "Пауза";
            // 
            // buttonRestart
            // 
            this.buttonRestart.Location = new System.Drawing.Point(174, 35);
            this.buttonRestart.Name = "buttonRestart";
            this.buttonRestart.Size = new System.Drawing.Size(75, 23);
            this.buttonRestart.TabIndex = 4;
            this.buttonRestart.Text = "Заново";
            // 
            // buttonMenu
            // 
            this.buttonMenu.Location = new System.Drawing.Point(255, 35);
            this.buttonMenu.Name = "buttonMenu";
            this.buttonMenu.Size = new System.Drawing.Size(90, 23);
            this.buttonMenu.TabIndex = 7;
            this.buttonMenu.Text = "В меню";
            // 
            // trackBarVolume
            // 
            this.trackBarVolume.Location = new System.Drawing.Point(530, 70);
            this.trackBarVolume.Maximum = 100;
            this.trackBarVolume.Name = "trackBarVolume";
            this.trackBarVolume.Size = new System.Drawing.Size(151, 45);
            this.trackBarVolume.TabIndex = 3;
            this.trackBarVolume.Value = 50;
            // 
            // labelVolume
            // 
            this.labelVolume.AutoSize = true;
            this.labelVolume.Location = new System.Drawing.Point(530, 115);
            this.labelVolume.Name = "labelVolume";
            this.labelVolume.Size = new System.Drawing.Size(151, 13);
            this.labelVolume.TabIndex = 1;
            this.labelVolume.Text = "Громкость (музыка и звуки)";
            // 
            // labelTrack
            // 
            this.labelTrack.Location = new System.Drawing.Point(530, 135);
            this.labelTrack.Name = "labelTrack";
            this.labelTrack.Size = new System.Drawing.Size(150, 50);
            this.labelTrack.TabIndex = 2;
            this.labelTrack.Text = "Музыка: ...";
            // 
            // labelHint
            // 
            this.labelHint.Location = new System.Drawing.Point(530, 195);
            this.labelHint.Name = "labelHint";
            this.labelHint.Size = new System.Drawing.Size(145, 120);
            this.labelHint.TabIndex = 0;
            // 
            this.labelHint.Text = "Управление: стрелки или WASD\r\nПробел - пауза\r\nEnter - старт\r\nEsc - выход в меню\r\n" +
    "\r\nЦель: 300 очков - победа!";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(690, 590);
            this.Controls.Add(this.labelHint);
            this.Controls.Add(this.labelVolume);
            this.Controls.Add(this.labelTrack);
            this.Controls.Add(this.trackBarVolume);
            this.Controls.Add(this.buttonRestart);
            this.Controls.Add(this.buttonPause);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.buttonMenu);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.labelLength);
            this.Controls.Add(this.labelLevel);
            this.Controls.Add(this.labelScore);
            this.Controls.Add(this.panelGame);
            this.Name = "Form1";
            this.Text = "Змейка - игра";
            ((System.ComponentModel.ISupportInitialize)(this.trackBarVolume)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
