using System;
using System.IO;

namespace AiubSteam
{
    /// <summary>
    /// Centralizes the database connection string so the app no longer depends
    /// on a hardcoded absolute path (the old "E:\CS Final Project\..." path).
    /// The location of DataBase\AiubSteam.mdf is resolved at runtime relative to
    /// the running executable, so the project works no matter where it is copied.
    /// </summary>
    public static class DbHelper
    {
        private static readonly string _connectionString = BuildConnectionString();

        /// <summary>The connection string every form should use.</summary>
        public static string ConnectionString => _connectionString;

        private static string BuildConnectionString()
        {
            string mdfPath = ResolveMdfPath();
            return @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + mdfPath +
                   ";Integrated Security=True;Connect Timeout=30;Encrypt=false";
        }

        /// <summary>
        /// Finds DataBase\AiubSteam.mdf by walking up from the executable folder.
        /// At runtime the .exe lives in ...\AiubSteam\bin\Debug, while the database
        /// sits in ...\AiubSteam\DataBase, so we search a few parent levels.
        /// </summary>
        private static string ResolveMdfPath()
        {
            const string relative = @"DataBase\AiubSteam.mdf";
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            DirectoryInfo dir = new DirectoryInfo(baseDir);
            for (int i = 0; i < 6 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, relative);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
                dir = dir.Parent;
            }

            // Fallback: assume the conventional project layout (two levels up from
            // bin\Debug). Returns a path even if the file is missing so the SQL
            // error message is clear about where it looked.
            string fallback = Path.GetFullPath(Path.Combine(baseDir, @"..\..", relative));
            return fallback;
        }
    }
}
