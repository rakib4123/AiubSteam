namespace AiubSteam
{
    partial class LogIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogIn));
            this.Backbutton = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.gamebutton = new System.Windows.Forms.Button();
            this.idtextbox = new System.Windows.Forms.TextBox();
            this.passtextbox = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.exitbutton = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.clearbutton = new System.Windows.Forms.Button();
            this.loginbutton = new System.Windows.Forms.Button();
            this.createaccountbutton = new System.Windows.Forms.Button();
            this.forgotbutton = new System.Windows.Forms.Button();
            this.signintext = new System.Windows.Forms.Label();
            this.LoginText = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Backbutton
            // 
            this.Backbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(173)))));
            this.Backbutton.FlatAppearance.BorderSize = 0;
            this.Backbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Backbutton.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Backbutton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Backbutton.Location = new System.Drawing.Point(12, 12);
            this.Backbutton.Name = "Backbutton";
            this.Backbutton.Size = new System.Drawing.Size(110, 37);
            this.Backbutton.TabIndex = 0;
            this.Backbutton.Text = "← Back";
            this.Backbutton.UseVisualStyleBackColor = false;
            this.Backbutton.Click += new System.EventHandler(this.Backbutton_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(172)))), ((int)(((byte)(223)))));
            this.panel2.Controls.Add(this.gamebutton);
            this.panel2.Controls.Add(this.idtextbox);
            this.panel2.Controls.Add(this.passtextbox);
            this.panel2.Controls.Add(this.checkBox1);
            this.panel2.Controls.Add(this.exitbutton);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.clearbutton);
            this.panel2.Controls.Add(this.loginbutton);
            this.panel2.Controls.Add(this.createaccountbutton);
            this.panel2.Controls.Add(this.forgotbutton);
            this.panel2.Controls.Add(this.signintext);
            this.panel2.Controls.Add(this.LoginText);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(525, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(737, 673);
            this.panel2.TabIndex = 3;
            // 
            // gamebutton
            // 
            this.gamebutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(172)))), ((int)(((byte)(223)))));
            this.gamebutton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.gamebutton.FlatAppearance.BorderSize = 0;
            this.gamebutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gamebutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gamebutton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gamebutton.Location = new System.Drawing.Point(0, 617);
            this.gamebutton.Name = "gamebutton";
            this.gamebutton.Size = new System.Drawing.Size(251, 44);
            this.gamebutton.TabIndex = 16;
            this.gamebutton.Text = "Still Account Under Review?";
            this.gamebutton.UseVisualStyleBackColor = false;
            this.gamebutton.Click += new System.EventHandler(this.gamebutton_Click);
            // 
            // idtextbox
            // 
            this.idtextbox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(172)))), ((int)(((byte)(223)))));
            this.idtextbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.idtextbox.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.8F);
            this.idtextbox.Location = new System.Drawing.Point(178, 240);
            this.idtextbox.Name = "idtextbox";
            this.idtextbox.Size = new System.Drawing.Size(388, 23);
            this.idtextbox.TabIndex = 15;
            this.idtextbox.Text = "Enter Your ID";
            this.idtextbox.Enter += new System.EventHandler(this.idtextbox_Enter_1);
            this.idtextbox.Leave += new System.EventHandler(this.idtextbox_Leave_1);
            // 
            // passtextbox
            // 
            this.passtextbox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(172)))), ((int)(((byte)(223)))));
            this.passtextbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.passtextbox.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.8F);
            this.passtextbox.Location = new System.Drawing.Point(178, 330);
            this.passtextbox.Name = "passtextbox";
            this.passtextbox.Size = new System.Drawing.Size(388, 23);
            this.passtextbox.TabIndex = 14;
            this.passtextbox.Text = "Enter Your Password";
            this.passtextbox.Enter += new System.EventHandler(this.passtextbox_Enter_1);
            this.passtextbox.Leave += new System.EventHandler(this.passtextbox_Leave_1);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.checkBox1.Location = new System.Drawing.Point(178, 373);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(125, 20);
            this.checkBox1.TabIndex = 13;
            this.checkBox1.Text = "Show Password";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // exitbutton
            // 
            this.exitbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(172)))), ((int)(((byte)(223)))));
            this.exitbutton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("exitbutton.BackgroundImage")));
            this.exitbutton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.exitbutton.FlatAppearance.BorderSize = 0;
            this.exitbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exitbutton.ForeColor = System.Drawing.Color.Transparent;
            this.exitbutton.Location = new System.Drawing.Point(679, 12);
            this.exitbutton.Name = "exitbutton";
            this.exitbutton.Size = new System.Drawing.Size(46, 44);
            this.exitbutton.TabIndex = 12;
            this.exitbutton.UseVisualStyleBackColor = false;
            this.exitbutton.Click += new System.EventHandler(this.exitbutton_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Black;
            this.panel3.Location = new System.Drawing.Point(178, 358);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(388, 1);
            this.panel3.TabIndex = 11;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(178, 269);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(388, 1);
            this.panel1.TabIndex = 10;
            // 
            // clearbutton
            // 
            this.clearbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(172)))), ((int)(((byte)(223)))));
            this.clearbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearbutton.ForeColor = System.Drawing.SystemColors.MenuText;
            this.clearbutton.Location = new System.Drawing.Point(178, 467);
            this.clearbutton.Name = "clearbutton";
            this.clearbutton.Size = new System.Drawing.Size(145, 41);
            this.clearbutton.TabIndex = 9;
            this.clearbutton.Text = "Clear";
            this.clearbutton.UseVisualStyleBackColor = false;
            this.clearbutton.Click += new System.EventHandler(this.clearbutton_Click);
            // 
            // loginbutton
            // 
            this.loginbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(172)))), ((int)(((byte)(223)))));
            this.loginbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginbutton.Location = new System.Drawing.Point(421, 467);
            this.loginbutton.Name = "loginbutton";
            this.loginbutton.Size = new System.Drawing.Size(145, 41);
            this.loginbutton.TabIndex = 8;
            this.loginbutton.Text = "Log In";
            this.loginbutton.UseVisualStyleBackColor = false;
            this.loginbutton.Click += new System.EventHandler(this.loginbutton_Click);
            // 
            // createaccountbutton
            // 
            this.createaccountbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(172)))), ((int)(((byte)(223)))));
            this.createaccountbutton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.createaccountbutton.FlatAppearance.BorderSize = 0;
            this.createaccountbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.createaccountbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.createaccountbutton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.createaccountbutton.Location = new System.Drawing.Point(529, 624);
            this.createaccountbutton.Name = "createaccountbutton";
            this.createaccountbutton.Size = new System.Drawing.Size(205, 33);
            this.createaccountbutton.TabIndex = 7;
            this.createaccountbutton.Text = "Create An Account";
            this.createaccountbutton.UseVisualStyleBackColor = false;
            this.createaccountbutton.Click += new System.EventHandler(this.createaccountbutton_Click);
            // 
            // forgotbutton
            // 
            this.forgotbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(172)))), ((int)(((byte)(223)))));
            this.forgotbutton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.forgotbutton.FlatAppearance.BorderSize = 0;
            this.forgotbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.forgotbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.forgotbutton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.forgotbutton.Location = new System.Drawing.Point(416, 365);
            this.forgotbutton.Name = "forgotbutton";
            this.forgotbutton.Size = new System.Drawing.Size(178, 33);
            this.forgotbutton.TabIndex = 6;
            this.forgotbutton.Text = "Forgot password?";
            this.forgotbutton.UseVisualStyleBackColor = false;
            this.forgotbutton.Click += new System.EventHandler(this.button1_Click);
            // 
            // signintext
            // 
            this.signintext.AutoSize = true;
            this.signintext.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signintext.Location = new System.Drawing.Point(288, 127);
            this.signintext.Name = "signintext";
            this.signintext.Size = new System.Drawing.Size(177, 25);
            this.signintext.TabIndex = 1;
            this.signintext.Text = "Sign in to Continue";
            this.signintext.Click += new System.EventHandler(this.signintext_Click);
            // 
            // LoginText
            // 
            this.LoginText.AutoSize = true;
            this.LoginText.Font = new System.Drawing.Font("Elephant", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginText.Location = new System.Drawing.Point(213, 24);
            this.LoginText.Name = "LoginText";
            this.LoginText.Size = new System.Drawing.Size(320, 103);
            this.LoginText.TabIndex = 0;
            this.LoginText.Text = "Log In";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1262, 673);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // LogIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.Backbutton);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "LogIn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LogIn";
            this.Load += new System.EventHandler(this.LogIn_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Backbutton;
        private System.Windows.Forms.Label LoginText;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label signintext;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button forgotbutton;
        private System.Windows.Forms.Button createaccountbutton;
        private System.Windows.Forms.Button loginbutton;
        private System.Windows.Forms.Button clearbutton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button exitbutton;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TextBox passtextbox;
        private System.Windows.Forms.TextBox idtextbox;
        private System.Windows.Forms.Button gamebutton;
    }
}