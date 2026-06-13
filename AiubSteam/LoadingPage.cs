using System;
using System.Windows.Forms;

namespace AiubSteam
{
    public partial class LoadingPage : Form
    {
        private int progress = 0;

        public LoadingPage()
        {
            InitializeComponent();
            AiubSteam.Theme.Apply(this);
        }

        private void LoadingPage_Load(object sender, EventArgs e)
        {
            progress = 0;
            fillPanel.Width = 0;
            PercentLevel.Text = "0%";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progress = Math.Min(100, progress + 2);
            PercentLevel.Text = progress + "%";
            fillPanel.Width = (int)(trackPanel.Width * (progress / 100.0));

            if (progress >= 100)
            {
                timer1.Enabled = false;
                HomePage homePage = new HomePage();
                homePage.Show();
                this.Hide();
            }
        }
    }
}
