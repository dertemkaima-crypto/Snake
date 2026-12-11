namespace Snake
{
    partial class MainMenuForm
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
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.buttonPlay = new System.Windows.Forms.Button();
            this.buttonSettings = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.titleBar = new System.Windows.Forms.Panel();
            this.titleBarText = new System.Windows.Forms.Label();
            this.buttonMinimize = new System.Windows.Forms.Button();
            this.buttonChromeFullscreen = new System.Windows.Forms.Button();
            this.buttonChromeClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // titleBar
            //
            this.titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleBar.Height = 38;
            this.titleBar.Name = "titleBar";
            this.titleBar.Controls.Add(this.buttonChromeClose);
            this.titleBar.Controls.Add(this.buttonChromeFullscreen);
            this.titleBar.Controls.Add(this.buttonMinimize);
            this.titleBar.Controls.Add(this.titleBarText);
            // 
            // titleBarText
            // 
            this.titleBarText.AutoSize = true;
            this.titleBarText.Location = new System.Drawing.Point(14, 11);
            this.titleBarText.Name = "titleBarText";
            this.titleBarText.Size = new System.Drawing.Size(70, 13);
            this.titleBarText.Text = "ЗМЕЙКА";
            // 
            // buttonMinimize
            // 
            this.buttonMinimize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.buttonMinimize.Location = new System.Drawing.Point(402, 0);
            this.buttonMinimize.Name = "buttonMinimize";
            this.buttonMinimize.Size = new System.Drawing.Size(39, 38);
            this.buttonMinimize.Text = "_";
            // 
            // buttonChromeFullscreen
            // 
            this.buttonChromeFullscreen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.buttonChromeFullscreen.Location = new System.Drawing.Point(441, 0);
            this.buttonChromeFullscreen.Name = "buttonChromeFullscreen";
            this.buttonChromeFullscreen.Size = new System.Drawing.Size(39, 38);
            this.buttonChromeFullscreen.Text = "[]";
            // 
            // buttonChromeClose
            // 
            this.buttonChromeClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.buttonChromeClose.Location = new System.Drawing.Point(480, 0);
            this.buttonChromeClose.Name = "buttonChromeClose";
            this.buttonChromeClose.Size = new System.Drawing.Size(40, 38);
            this.buttonChromeClose.Text = "X";
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(110, 68);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(300, 48);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "ЗМЕЙКА";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelSubtitle
            // 
            this.labelSubtitle.AutoSize = false;
            this.labelSubtitle.Location = new System.Drawing.Point(110, 124);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Size = new System.Drawing.Size(300, 24);
            this.labelSubtitle.TabIndex = 1;
            this.labelSubtitle.Text = "КЛАССИЧЕСКАЯ АРКАДА";
            this.labelSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonPlay
            // 
            this.buttonPlay.Location = new System.Drawing.Point(110, 188);
            this.buttonPlay.Name = "buttonPlay";
            this.buttonPlay.Size = new System.Drawing.Size(300, 58);
            this.buttonPlay.TabIndex = 2;
            this.buttonPlay.Text = "ИГРАТЬ";
            this.buttonPlay.UseVisualStyleBackColor = true;
            // 
            // buttonSettings
            // 
            this.buttonSettings.Location = new System.Drawing.Point(110, 258);
            this.buttonSettings.Name = "buttonSettings";
            this.buttonSettings.Size = new System.Drawing.Size(300, 52);
            this.buttonSettings.TabIndex = 3;
            this.buttonSettings.Text = "НАСТРОЙКИ";
            this.buttonSettings.UseVisualStyleBackColor = true;
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(110, 322);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(300, 54);
            this.buttonExit.TabIndex = 4;
            this.buttonExit.Text = "ВЫХОД";
            this.buttonExit.UseVisualStyleBackColor = true;
            // MainMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 520);
            this.Controls.Add(this.labelSubtitle);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonSettings);
            this.Controls.Add(this.buttonPlay);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.titleBar);
            this.Name = "MainMenuForm";
            this.Text = "MainMenuForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
        private System.Windows.Forms.Button buttonPlay;
        private System.Windows.Forms.Button buttonSettings;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Panel titleBar;
        private System.Windows.Forms.Label titleBarText;
        private System.Windows.Forms.Button buttonMinimize;
        private System.Windows.Forms.Button buttonChromeFullscreen;
        private System.Windows.Forms.Button buttonChromeClose;
    }
}