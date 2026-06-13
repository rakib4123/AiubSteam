using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UniversityRegistrationSystem;

namespace AiubSteam
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Point |DataDirectory| at the project folder so the connection
            // string in App.config resolves to DataBase\AiubSteam.mdf regardless
            // of where the project is installed.
            string projectDir = System.IO.Path.GetFullPath(
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\.."));
            AppDomain.CurrentDomain.SetData("DataDirectory", projectDir);

            // Create the LocalDB database + table on first run if missing
            // (the .mdf is not committed to git), then make sure the generic demo
            // account exists so the app can be logged into right away.
            // Both are no-ops once everything already exists.
            DbInitializer.Ensure();
            Seeder.EnsureDemoAccount();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoadingPage());
        }
    }
}
