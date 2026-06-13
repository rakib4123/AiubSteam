using System;
using System.Data.SqlClient;
using System.IO;

namespace AiubSteam
{
    /// <summary>
    /// Makes the project clone-and-run friendly. The database binary
    /// (DataBase\AiubSteam.mdf) is intentionally NOT committed to git, so on a
    /// fresh clone it will not exist. This class creates the LocalDB database file
    /// and the AiubSteam table automatically if they are missing.
    ///
    /// It is fully guarded: when the database already exists this is effectively a
    /// no-op, and any failure is swallowed so the app simply falls back to its
    /// normal behaviour (and its usual connection error, if any).
    /// </summary>
    public static class DbInitializer
    {
        private const string AutoDbName = "AiubSteamAuto";

        public static void Ensure()
        {
            try
            {
                var csb = new SqlConnectionStringBuilder(DbHelper.ConnectionString);
                string mdfPath = csb.AttachDBFilename;
                string dataSource = csb.DataSource;
                if (string.IsNullOrEmpty(mdfPath)) return;

                // 1) Create the .mdf via the master database if it doesn't exist.
                if (!File.Exists(mdfPath))
                {
                    string dir = Path.GetDirectoryName(mdfPath);
                    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                        Directory.CreateDirectory(dir);

                    var masterCsb = new SqlConnectionStringBuilder
                    {
                        DataSource = dataSource,
                        InitialCatalog = "master",
                        IntegratedSecurity = true
                    };

                    using (var master = new SqlConnection(masterCsb.ConnectionString))
                    {
                        master.Open();
                        // Detach any stale registration of the same logical name first.
                        Exec(master,
                            "IF DB_ID(N'" + AutoDbName + "') IS NOT NULL " +
                            "BEGIN ALTER DATABASE [" + AutoDbName + "] SET OFFLINE WITH ROLLBACK IMMEDIATE; " +
                            "EXEC sp_detach_db '" + AutoDbName + "'; END");
                        Exec(master,
                            "CREATE DATABASE [" + AutoDbName + "] ON (NAME = N'" + AutoDbName +
                            "', FILENAME = '" + mdfPath + "')");
                        // Detach so the app can re-attach it via AttachDbFilename.
                        Exec(master, "EXEC sp_detach_db '" + AutoDbName + "'");
                    }
                }

                // 2) Ensure the AiubSteam table exists (attach via the app's string).
                using (var conn = new SqlConnection(DbHelper.ConnectionString))
                {
                    conn.Open();
                    Exec(conn, TableSql);            // users table
                    Exec(conn, SupportingTablesSql); // channels, courses, assignments, etc.
                    Exec(conn, SeedCoursesSql);      // a few sample courses if empty
                }
            }
            catch { /* non-fatal: fall back to normal behaviour */ }
        }

        private static void Exec(SqlConnection conn, string sql)
        {
            using (var cmd = new SqlCommand(sql, conn))
                cmd.ExecuteNonQuery();
        }

        private const string TableSql =
            "IF OBJECT_ID('dbo.AiubSteam','U') IS NULL " +
            "CREATE TABLE [dbo].[AiubSteam] (" +
            "[Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY, " +
            "[Name] VARCHAR(50) NULL, [Phone] INT NULL, [UserID] VARCHAR(50) NULL, " +
            "[Email] VARCHAR(50) NULL, [Photo] VARBINARY(MAX) NULL, [DOB] DATETIME NULL, " +
            "[Password] VARCHAR(50) NULL, [Role] VARCHAR(50) NULL, [Status] VARCHAR(50) NULL);";

        // Supporting tables used by the channels, courses, assignments, grades and
        // messaging features. Each is created only if it doesn't already exist, so
        // the app is fully clone-and-run without a pre-built database.
        private const string SupportingTablesSql = @"
IF OBJECT_ID('dbo.Channels','U') IS NULL
CREATE TABLE [dbo].[Channels](
    [ChannelID] INT IDENTITY(1,1) PRIMARY KEY,
    [ChannelName] VARCHAR(200) NULL,
    [FacultyID] VARCHAR(50) NULL);

IF OBJECT_ID('dbo.ChannelStudents','U') IS NULL
CREATE TABLE [dbo].[ChannelStudents](
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [ChannelID] INT NULL,
    [StudentID] VARCHAR(50) NULL);

IF OBJECT_ID('dbo.Messages','U') IS NULL
CREATE TABLE [dbo].[Messages](
    [MessageID] INT IDENTITY(1,1) PRIMARY KEY,
    [ChannelID] INT NULL,
    [SenderID] VARCHAR(50) NULL,
    [MessageText] NVARCHAR(MAX) NULL,
    [Timestamp] DATETIME NULL);

IF OBJECT_ID('dbo.Courses','U') IS NULL
CREATE TABLE [dbo].[Courses](
    [CourseID] INT IDENTITY(1,1) PRIMARY KEY,
    [CourseName] VARCHAR(200) NULL);

IF OBJECT_ID('dbo.Semesters','U') IS NULL
CREATE TABLE [dbo].[Semesters](
    [SemesterID] INT IDENTITY(1,1) PRIMARY KEY,
    [SemesterNumber] INT NULL,
    [SerialNo] VARCHAR(50) NULL);

IF OBJECT_ID('dbo.Registrations','U') IS NULL
CREATE TABLE [dbo].[Registrations](
    [RegistrationID] INT IDENTITY(1,1) PRIMARY KEY,
    [SerialNo] VARCHAR(50) NULL,
    [CourseID] INT NULL,
    [SemesterID] INT NULL,
    [CGPA] FLOAT NULL);

IF OBJECT_ID('dbo.Assignments','U') IS NULL
CREATE TABLE [dbo].[Assignments](
    [AssignmentID] INT IDENTITY(1,1) PRIMARY KEY,
    [ChannelID] INT NULL,
    [Description] NVARCHAR(MAX) NULL,
    [DueTime] DATETIME NULL,
    [IsActive] BIT NULL,
    [FilePath] NVARCHAR(500) NULL,
    [CreatedAt] DATETIME NULL);

IF OBJECT_ID('dbo.Submissions','U') IS NULL
CREATE TABLE [dbo].[Submissions](
    [SubmissionID] INT IDENTITY(1,1) PRIMARY KEY,
    [AssignmentID] INT NULL,
    [ChannelID] INT NULL,
    [FilePath] NVARCHAR(500) NULL,
    [FileData] VARBINARY(MAX) NULL,
    [UserID] VARCHAR(50) NULL,
    [SubmittedAt] DATETIME NULL DEFAULT GETDATE());";

        // Seed a few sample courses so the course-registration dropdown isn't empty
        // on a brand-new database.
        private const string SeedCoursesSql = @"
IF NOT EXISTS (SELECT 1 FROM Courses)
INSERT INTO Courses (CourseName) VALUES
    ('Introduction to Programming'),
    ('Data Structures'),
    ('Object Oriented Programming'),
    ('Database Management Systems'),
    ('Web Technologies'),
    ('Software Engineering'),
    ('Computer Networks'),
    ('Artificial Intelligence');";
    }
}
