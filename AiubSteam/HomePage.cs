using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AiubSteam
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
            AiubSteam.Theme.Apply(this);
        }

        private void LogInButton_MouseEnter(object sender, EventArgs e)
        {
            LogInButton.BackColor = SystemColors.HotTrack;
            LogInButton.ForeColor = SystemColors.MenuText;

        }

        private void LogInButton_MouseLeave(object sender, EventArgs e)
        {
            LogInButton.BackColor = SystemColors.MenuHighlight;
            LogInButton.ForeColor = SystemColors.ButtonHighlight;
        }

        private void ExitButton_MouseLeave(object sender, EventArgs e)
        {
            ExitButton.BackColor = Color.Brown;
            ExitButton.ForeColor = SystemColors.ButtonHighlight;
        }

        private void ExitButton_MouseEnter(object sender, EventArgs e)
        {
            ExitButton.BackColor = Color.DarkRed;
            ExitButton.ForeColor = SystemColors.MenuText;
        }

        private void AdminButton_MouseLeave(object sender, EventArgs e)
        {
            AdminButton.BackColor = Color.Green;
            AdminButton.ForeColor = SystemColors.ButtonHighlight;
        }

        private void AdminButton_MouseEnter(object sender, EventArgs e)
        {
            AdminButton.BackColor = Color.DarkGreen;
           AdminButton.ForeColor = SystemColors.MenuText;
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LogInButton_Click(object sender, EventArgs e)
        {
            LogIn logIn = new LogIn();
            logIn.Show();
            this.Hide();
        }

        private void HomePage_Load(object sender, EventArgs e)
        {
            WelcomeImage.Parent = AiubImage;
            WelcomeImage.BackColor = Color.Transparent;

            // Load the rebranded AIUB STEAM logo + welcome banner from the Images
            // folder at runtime (the designer still holds the old embedded copies).
            // Falls back silently to the embedded image if the file isn't found.
            LoadBrandImage(pictureBox1, "logo1.png");
            LoadBrandImage(WelcomeImage, "WelcomeText.png");

            // Author credit footer bar (added at runtime so the designer layout
            // is untouched). Sits across the bottom of the hero image.
            Label credit = new Label
            {
                Text = "Where Leaders Are Created",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = AiubSteam.Theme.Primary,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(AiubImage.Width, 30),
                Location = new Point(0, AiubImage.Height - 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            AiubImage.Controls.Add(credit);
            credit.BringToFront();
        }

        // Loads an image from the project's Images folder (searched relative to the
        // running .exe) and copies it so the file isn't locked. Silently does
        // nothing if the file can't be found, leaving the designer image in place.
        private void LoadBrandImage(PictureBox box, string fileName)
        {
            try
            {
                var dir = new System.IO.DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                for (int i = 0; i < 6 && dir != null; i++)
                {
                    string candidate = System.IO.Path.Combine(dir.FullName, "Images", fileName);
                    if (System.IO.File.Exists(candidate))
                    {
                        using (var loaded = Image.FromFile(candidate))
                            box.Image = new Bitmap(loaded);
                        return;
                    }
                    dir = dir.Parent;
                }
            }
            catch { }
        }

        private void AdminButton_Click(object sender, EventArgs e)
        {
            AdminLoginPage adminLoginPage = new AdminLoginPage();
            adminLoginPage.Show();
            this.Hide();
        }

        private void WelcomeImage_Click(object sender, EventArgs e)
        {

        }
    }
}
