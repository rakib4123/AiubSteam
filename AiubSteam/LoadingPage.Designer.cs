namespace AiubSteam
{
    partial class LoadingPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.components = new System.ComponentModel.Container();
            this.accentBar = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subLabel = new System.Windows.Forms.Label();
            this.trackPanel = new System.Windows.Forms.Panel();
            this.fillPanel = new System.Windows.Forms.Panel();
            this.PercentLevel = new System.Windows.Forms.Label();
            this.LoadingText = new System.Windows.Forms.Label();
            this.creditLabel = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.trackPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // accentBar
            //
            this.accentBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(182)))), ((int)(((byte)(0)))));
            this.accentBar.Location = new System.Drawing.Point(0, 0);
            this.accentBar.Name = "accentBar";
            this.accentBar.Size = new System.Drawing.Size(780, 5);
            this.accentBar.TabIndex = 0;
            //
            // titleLabel
            //
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 46F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(0, 140);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(780, 72);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "AIUB STEAM";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // subLabel
            //
            this.subLabel.BackColor = System.Drawing.Color.Transparent;
            this.subLabel.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.subLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(182)))), ((int)(((byte)(0)))));
            this.subLabel.Location = new System.Drawing.Point(0, 214);
            this.subLabel.Name = "subLabel";
            this.subLabel.Size = new System.Drawing.Size(780, 28);
            this.subLabel.TabIndex = 2;
            this.subLabel.Text = "Where Leaders Are Created";
            this.subLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // trackPanel
            //
            this.trackPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(92)))), ((int)(((byte)(146)))));
            this.trackPanel.Controls.Add(this.fillPanel);
            this.trackPanel.Location = new System.Drawing.Point(160, 300);
            this.trackPanel.Name = "trackPanel";
            this.trackPanel.Size = new System.Drawing.Size(460, 8);
            this.trackPanel.TabIndex = 3;
            //
            // fillPanel
            //
            this.fillPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(182)))), ((int)(((byte)(0)))));
            this.fillPanel.Location = new System.Drawing.Point(0, 0);
            this.fillPanel.Name = "fillPanel";
            this.fillPanel.Size = new System.Drawing.Size(0, 8);
            this.fillPanel.TabIndex = 0;
            //
            // PercentLevel
            //
            this.PercentLevel.BackColor = System.Drawing.Color.Transparent;
            this.PercentLevel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.PercentLevel.ForeColor = System.Drawing.Color.White;
            this.PercentLevel.Location = new System.Drawing.Point(0, 318);
            this.PercentLevel.Name = "PercentLevel";
            this.PercentLevel.Size = new System.Drawing.Size(780, 26);
            this.PercentLevel.TabIndex = 4;
            this.PercentLevel.Text = "0%";
            this.PercentLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // LoadingText
            //
            this.LoadingText.BackColor = System.Drawing.Color.Transparent;
            this.LoadingText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.LoadingText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(210)))), ((int)(((byte)(225)))));
            this.LoadingText.Location = new System.Drawing.Point(0, 346);
            this.LoadingText.Name = "LoadingText";
            this.LoadingText.Size = new System.Drawing.Size(780, 24);
            this.LoadingText.TabIndex = 5;
            this.LoadingText.Text = "Loading...";
            this.LoadingText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // creditLabel
            //
            this.creditLabel.BackColor = System.Drawing.Color.Transparent;
            this.creditLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.creditLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(185)))), ((int)(((byte)(205)))));
            this.creditLabel.Location = new System.Drawing.Point(0, 432);
            this.creditLabel.Name = "creditLabel";
            this.creditLabel.Size = new System.Drawing.Size(780, 24);
            this.creditLabel.TabIndex = 6;
            this.creditLabel.Text = "© 2026 AIUB STEAM";
            this.creditLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // timer1
            //
            this.timer1.Enabled = true;
            this.timer1.Interval = 30;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // LoadingPage
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(45)))), ((int)(((byte)(95)))));
            this.ClientSize = new System.Drawing.Size(780, 470);
            this.Controls.Add(this.creditLabel);
            this.Controls.Add(this.LoadingText);
            this.Controls.Add(this.PercentLevel);
            this.Controls.Add(this.trackPanel);
            this.Controls.Add(this.subLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.accentBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoadingPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AIUB STEAM";
            this.Load += new System.EventHandler(this.LoadingPage_Load);
            this.trackPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel accentBar;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subLabel;
        private System.Windows.Forms.Panel trackPanel;
        private System.Windows.Forms.Panel fillPanel;
        private System.Windows.Forms.Label PercentLevel;
        private System.Windows.Forms.Label LoadingText;
        private System.Windows.Forms.Label creditLabel;
        private System.Windows.Forms.Timer timer1;
    }
}
