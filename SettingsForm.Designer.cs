namespace Snake
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelDifficulty = new System.Windows.Forms.Label();
            this.comboDifficulty = new System.Windows.Forms.ComboBox();
            this.labelSpeed = new System.Windows.Forms.Label();
            this.labelSpeedVal = new System.Windows.Forms.Label();
            this.trackSpeed = new System.Windows.Forms.TrackBar();
            this.labelAccel = new System.Windows.Forms.Label();
            this.labelAccelVal = new System.Windows.Forms.Label();
            this.trackAccel = new System.Windows.Forms.TrackBar();
            this.labelGrid = new System.Windows.Forms.Label();
            this.labelGridVal = new System.Windows.Forms.Label();
            this.trackGrid = new System.Windows.Forms.TrackBar();
            this.labelBonus = new System.Windows.Forms.Label();
            this.labelBonusVal = new System.Windows.Forms.Label();
            this.trackBonus = new System.Windows.Forms.TrackBar();
            this.checkWalls = new System.Windows.Forms.CheckBox();
            this.checkTextures = new System.Windows.Forms.CheckBox();
            this.buttonOk = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonOpenTextures = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.trackSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackAccel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBonus)).BeginInit();
            this.SuspendLayout();
            //
            // labelDifficulty
            //
            this.labelDifficulty.AutoSize = true;
            this.labelDifficulty.Location = new System.Drawing.Point(20, 47);
            this.labelDifficulty.Name = "labelDifficulty";
            this.labelDifficulty.Size = new System.Drawing.Size(110, 13);
            this.labelDifficulty.TabIndex = 0;
            this.labelDifficulty.Text = "Уровень сложности:";
            //
            // comboDifficulty
            //
            this.comboDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDifficulty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboDifficulty.FormattingEnabled = true;
            this.comboDifficulty.Items.AddRange(new object[] {
            "Своя настройка",
            "Лёгкая",
            "Средняя",
            "Сложная"});
            this.comboDifficulty.Location = new System.Drawing.Point(180, 43);
            this.comboDifficulty.Name = "comboDifficulty";
            this.comboDifficulty.Size = new System.Drawing.Size(200, 21);
            this.comboDifficulty.TabIndex = 0;
            // 
            // labelSpeed
            // 
            this.labelSpeed.AutoSize = true;
            this.labelSpeed.Location = new System.Drawing.Point(20, 22);
            this.labelSpeed.Name = "labelSpeed";
            this.labelSpeed.TabIndex = 0;
            this.labelSpeed.Text = "Базовая скорость (мс на шаг):";
            // 
            // labelSpeedVal
            // 
            this.labelSpeedVal.AutoSize = true;
            this.labelSpeedVal.Location = new System.Drawing.Point(300, 22);
            this.labelSpeedVal.Name = "labelSpeedVal";
            this.labelSpeedVal.TabIndex = 0;
            this.labelSpeedVal.Text = "120";
            // 
            // trackSpeed
            // 
            this.trackSpeed.Location = new System.Drawing.Point(20, 42);
            this.trackSpeed.Minimum = 40;
            this.trackSpeed.Maximum = 250;
            this.trackSpeed.TickFrequency = 10;
            this.trackSpeed.Value = 120;
            this.trackSpeed.Name = "trackSpeed";
            this.trackSpeed.Size = new System.Drawing.Size(360, 45);
            this.trackSpeed.TabIndex = 1;
            // 
            // labelAccel
            // 
            this.labelAccel.AutoSize = true;
            this.labelAccel.Location = new System.Drawing.Point(20, 95);
            this.labelAccel.Name = "labelAccel";
            this.labelAccel.TabIndex = 0;
            this.labelAccel.Text = "Ускорение за каждый сегмент:";
            // 
            // labelAccelVal
            // 
            this.labelAccelVal.AutoSize = true;
            this.labelAccelVal.Location = new System.Drawing.Point(300, 95);
            this.labelAccelVal.Name = "labelAccelVal";
            this.labelAccelVal.TabIndex = 0;
            this.labelAccelVal.Text = "+2";
            // 
            // trackAccel
            // 
            this.trackAccel.Location = new System.Drawing.Point(20, 115);
            this.trackAccel.Minimum = 0;
            this.trackAccel.Maximum = 10;
            this.trackAccel.TickFrequency = 1;
            this.trackAccel.Value = 2;
            this.trackAccel.Name = "trackAccel";
            this.trackAccel.Size = new System.Drawing.Size(360, 45);
            this.trackAccel.TabIndex = 2;
            // 
            // labelGrid
            // 
            this.labelGrid.AutoSize = true;
            this.labelGrid.Location = new System.Drawing.Point(20, 172);
            this.labelGrid.Name = "labelGrid";
            this.labelGrid.TabIndex = 0;
            this.labelGrid.Text = "Размер поля (клеток):";
            // 
            // labelGridVal
            // 
            this.labelGridVal.AutoSize = true;
            this.labelGridVal.Location = new System.Drawing.Point(300, 172);
            this.labelGridVal.Name = "labelGridVal";
            this.labelGridVal.TabIndex = 0;
            this.labelGridVal.Text = "20×20";
            // 
            // trackGrid
            // 
            this.trackGrid.Location = new System.Drawing.Point(20, 192);
            this.trackGrid.Minimum = 0;
            this.trackGrid.Maximum = 2;
            this.trackGrid.TickFrequency = 1;
            this.trackGrid.Value = 1;
            this.trackGrid.Name = "trackGrid";
            this.trackGrid.Size = new System.Drawing.Size(360, 45);
            this.trackGrid.TabIndex = 3;
            // 
            // labelBonus
            // 
            this.labelBonus.AutoSize = true;
            this.labelBonus.Location = new System.Drawing.Point(20, 250);
            this.labelBonus.Name = "labelBonus";
            this.labelBonus.TabIndex = 0;
            this.labelBonus.Text = "Частота появления бонусов:";
            // 
            // labelBonusVal
            // 
            this.labelBonusVal.AutoSize = true;
            this.labelBonusVal.Location = new System.Drawing.Point(300, 250);
            this.labelBonusVal.Name = "labelBonusVal";
            this.labelBonusVal.TabIndex = 0;
            this.labelBonusVal.Text = "2 %";
            // 
            // trackBonus
            // 
            this.trackBonus.Location = new System.Drawing.Point(20, 270);
            this.trackBonus.Minimum = 0;
            this.trackBonus.Maximum = 15;
            this.trackBonus.TickFrequency = 1;
            this.trackBonus.Value = 2;
            this.trackBonus.Name = "trackBonus";
            this.trackBonus.Size = new System.Drawing.Size(360, 45);
            this.trackBonus.TabIndex = 4;
            // 
            // checkWalls
            // 
            this.checkWalls.AutoSize = true;
            this.checkWalls.Location = new System.Drawing.Point(20, 330);
            this.checkWalls.Name = "checkWalls";
            this.checkWalls.Size = new System.Drawing.Size(240, 17);
            this.checkWalls.TabIndex = 5;
            this.checkWalls.Text = "Проходить сквозь стены (телепортация)";
            this.checkWalls.UseVisualStyleBackColor = true;
            // 
            // checkTextures
            // 
            this.checkTextures.AutoSize = true;
            this.checkTextures.Location = new System.Drawing.Point(20, 358);
            this.checkTextures.Name = "checkTextures";
            this.checkTextures.Size = new System.Drawing.Size(240, 17);
            this.checkTextures.TabIndex = 6;
            this.checkTextures.Text = "Использовать текстуры из файлов";
            this.checkTextures.UseVisualStyleBackColor = true;
            // 
            // buttonOk
            // 
            this.buttonOk.Location = new System.Drawing.Point(20, 402);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(160, 38);
            this.buttonOk.TabIndex = 7;
            this.buttonOk.Text = "OK";
            this.buttonOk.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(200, 402);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(160, 38);
            this.buttonCancel.TabIndex = 8;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // 
            // buttonOpenTextures
            // 
            this.buttonOpenTextures.Location = new System.Drawing.Point(200, 456);
            this.buttonOpenTextures.Name = "buttonOpenTextures";
            this.buttonOpenTextures.Size = new System.Drawing.Size(165, 34);
            this.buttonOpenTextures.TabIndex = 10;
            this.buttonOpenTextures.Text = "Папка текстур";
            this.buttonOpenTextures.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 560);
            this.Controls.Add(this.labelDifficulty);
            this.Controls.Add(this.comboDifficulty);
            this.Controls.Add(this.buttonOpenTextures);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOk);
            this.Controls.Add(this.checkTextures);
            this.Controls.Add(this.checkWalls);
            this.Controls.Add(this.trackBonus);
            this.Controls.Add(this.labelBonusVal);
            this.Controls.Add(this.labelBonus);
            this.Controls.Add(this.trackGrid);
            this.Controls.Add(this.labelGridVal);
            this.Controls.Add(this.labelGrid);
            this.Controls.Add(this.trackAccel);
            this.Controls.Add(this.labelAccelVal);
            this.Controls.Add(this.labelAccel);
            this.Controls.Add(this.trackSpeed);
            this.Controls.Add(this.labelSpeedVal);
            this.Controls.Add(this.labelSpeed);
            this.Name = "SettingsForm";
            this.Text = "Настройки сложности";
            ((System.ComponentModel.ISupportInitialize)(this.trackSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackAccel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBonus)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelDifficulty;
        private System.Windows.Forms.ComboBox comboDifficulty;
        private System.Windows.Forms.Label labelSpeed;
        private System.Windows.Forms.Label labelSpeedVal;
        private System.Windows.Forms.TrackBar trackSpeed;
        private System.Windows.Forms.Label labelAccel;
        private System.Windows.Forms.Label labelAccelVal;
        private System.Windows.Forms.TrackBar trackAccel;
        private System.Windows.Forms.Label labelGrid;
        private System.Windows.Forms.Label labelGridVal;
        private System.Windows.Forms.TrackBar trackGrid;
        private System.Windows.Forms.Label labelBonus;
        private System.Windows.Forms.Label labelBonusVal;
        private System.Windows.Forms.TrackBar trackBonus;
        private System.Windows.Forms.CheckBox checkWalls;
        private System.Windows.Forms.CheckBox checkTextures;
        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonOpenTextures;
    }
}
