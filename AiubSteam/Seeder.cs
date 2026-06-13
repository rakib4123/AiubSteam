using System;
using System.Data;
using System.Data.SqlClient;

namespace AiubSteam
{
    /// <summary>
    /// Ensures a ready-to-use demo account exists so the app can be logged into
    /// immediately after a fresh clone. Runs once at startup and is a no-op if the
    /// account already exists or the database is unavailable (errors are swallowed
    /// so startup can never be blocked by seeding).
    /// </summary>
    public static class Seeder
    {
        // Generic demo account so the app can be logged into on a fresh clone.
        public const string DemoUserId   = "00-00000-0";
        public const string DemoPassword = "demo1234";
        public const string DemoName     = "Demo Student";

        public static void EnsureDemoAccount()
        {
            try
            {
                using (var connection = new SqlConnection(DbHelper.ConnectionString))
                {
                    connection.Open();

                    using (var check = new SqlCommand(
                        "SELECT COUNT(*) FROM AiubSteam WHERE UserID = @UserID", connection))
                    {
                        check.Parameters.AddWithValue("@UserID", DemoUserId);
                        if ((int)check.ExecuteScalar() > 0) return; // already seeded
                    }

                    using (var insert = new SqlCommand(
                        "INSERT INTO AiubSteam (Name, Phone, UserID, Email, Photo, DOB, Password, Role, Status) " +
                        "VALUES (@Name, @Phone, @UserID, @Email, @Photo, @DOB, @Password, @Role, @Status)",
                        connection))
                    {
                        insert.Parameters.AddWithValue("@Name", DemoName);
                        insert.Parameters.AddWithValue("@Phone", 1712345678);
                        insert.Parameters.AddWithValue("@UserID", DemoUserId);
                        insert.Parameters.AddWithValue("@Email", "demo@example.com");
                        insert.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = DBNull.Value;
                        insert.Parameters.AddWithValue("@DOB", new DateTime(2002, 1, 1));
                        insert.Parameters.AddWithValue("@Password", DemoPassword);
                        insert.Parameters.AddWithValue("@Role", "Student");
                        insert.Parameters.AddWithValue("@Status", "Registered");
                        insert.ExecuteNonQuery();
                    }
                }
            }
            catch { /* never block startup on seeding */ }
        }
    }
}
