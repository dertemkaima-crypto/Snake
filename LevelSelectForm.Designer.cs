namespace Snake
{
    partial class LevelSelectForm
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
            this.labelTitle = new System.Windows.Forms.Label();
            this.buttonLevel1 = new System.Windows.Forms.Button();
            this.buttonLevel2 = new System.Windows.Forms.Button();
            this.buttonLevel3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(56, 51);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(101, 13);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Выберите уровень";
            // 
            // buttonLevel1
            // 
            this.buttonLevel1.Location = new System.Drawing.Point(81, 96);
            this.buttonLevel1.Name = "buttonLevel1";
            this.buttonLevel1.Size = new System.Drawing.Size(250, 48);
            this.buttonLevel1.TabIndex = 1;
            this.buttonLevel1.Text = "1 уровень - открытое поле";
            this.buttonLevel1.UseVisualStyleBackColor = true;
            // 
            // buttonLevel2
            // 
            this.buttonLevel2.Location = new System.Drawing.Point(81, 150);
            this.buttonLevel2.Name = "buttonLevel2";
            this.buttonLevel2.Size = new System.Drawing.Size(250, 47);
            this.buttonLevel2.TabIndex = 1;
            this.buttonLevel2.Text = "2 уровень - замкнутая арена";
            this.buttonLevel2.UseVisualStyleBackColor = true;
            // 
            // buttonLevel3
            // 
            this.buttonLevel3.Location = new System.Drawing.Point(81, 203);
            this.buttonLevel3.Name = "buttonLevel3";
            this.buttonLevel3.Size = new System.Drawing.Size(250, 46);
            this.buttonLevel3.TabIndex = 1;
            this.buttonLevel3.Text = "3 уровень - лабиринт";
            this.buttonLevel3.UseVisualStyleBackColor = true;
            // 
            // 
            // LevelSelectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 343);
            this.Controls.Add(this.buttonLevel3);
            this.Controls.Add(this.buttonLevel2);
            this.Controls.Add(this.buttonLevel1);
            this.Controls.Add(this.labelTitle);
            this.Name = "LevelSelectForm";
            this.Text = "LevelSelectForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Button buttonLevel1;
        private System.Windows.Forms.Button buttonLevel2;
        private System.Windows.Forms.Button buttonLevel3;
    }
}