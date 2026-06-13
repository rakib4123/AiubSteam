using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace CalendarSystem
{
    public partial class CalendarForm : Form
    {
        private SqlConnection con = new SqlConnection(AiubSteam.DbHelper.ConnectionString);
        private Form previousForm;
        private string UserID;

        public CalendarForm(Form previousForm, string UserID)
        {
            InitializeComponent();
            AiubSteam.Theme.Apply(this);
            this.previousForm = previousForm;
            this.UserID = UserID;

            monthCalendar1.Width = 400;
            monthCalendar1.Height = 300;
            monthCalendar1.Font = new Font("Arial", 12, FontStyle.Bold);
        }

        private void CalendarForm_Load(object sender, EventArgs e)
        {
            LoadReminders(DateTime.Today);
            SendReminderEmail();
        }

        private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
        {
            LoadReminders(e.Start);
        }

        private void listBoxReminders_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxReminders.SelectedItem != null)
            {
                txtReminder.Text = listBoxReminders.SelectedItem.ToString();
            }
        }

        private void LoadReminders(DateTime date)
        {
            listBoxReminders.Items.Clear();
            con.Open();

            string query = "SELECT ReminderText FROM Reminders WHERE ReminderDate = @date AND UserID = @UserID";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@UserID", UserID);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        listBoxReminders.Items.Add(reader["ReminderText"].ToString());
                    }
                }
            }
            con.Close();
        }

        private void btnAddReminder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReminder.Text))
            {
                MessageBox.Show("Enter Reminder Text.","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                con.Open();
                string query = "INSERT INTO Reminders (UserID, ReminderDate, ReminderText) VALUES (@UserID, @date, @text)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@date", monthCalendar1.SelectionStart);
                    cmd.Parameters.AddWithValue("@text", txtReminder.Text);
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                MessageBox.Show("Reminder Added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadReminders(monthCalendar1.SelectionStart);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteReminder_Click(object sender, EventArgs e)
        {
            if (listBoxReminders.SelectedItem == null)
            {
                MessageBox.Show("Select a reminder to delete.");
                return;
            }
            try
            {
                con.Open();
                string query = "DELETE FROM Reminders WHERE ReminderDate = @date AND ReminderText = @text AND UserID = @UserID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@date", monthCalendar1.SelectionStart);
                    cmd.Parameters.AddWithValue("@text", listBoxReminders.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                MessageBox.Show("Reminder Deleted!");
                LoadReminders(monthCalendar1.SelectionStart);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SendReminderEmail()
        {
            try
            {
                con.Open();

                // Get the user's email from AiubSteam table
                string emailQuery = "SELECT Email FROM AiubSteam WHERE UserID = @UserID";
                string userEmail = "";

                using (SqlCommand emailCmd = new SqlCommand(emailQuery, con))
                {
                    emailCmd.Parameters.AddWithValue("@UserID", UserID);
                    using (SqlDataReader emailReader = emailCmd.ExecuteReader())
                    {
                        if (emailReader.Read())
                        {
                            userEmail = emailReader["Email"].ToString();
                        }
                    }
                }

                // Get the reminders for today
                string reminderQuery = "SELECT ReminderText FROM Reminders WHERE ReminderDate = @date AND UserID = @UserID";
                string reminderText = "";

                using (SqlCommand reminderCmd = new SqlCommand(reminderQuery, con))
                {
                    reminderCmd.Parameters.AddWithValue("@date", DateTime.Today);
                    reminderCmd.Parameters.AddWithValue("@UserID", UserID);

                    using (SqlDataReader reminderReader = reminderCmd.ExecuteReader())
                    {
                        while (reminderReader.Read())
                        {
                            reminderText += reminderReader["ReminderText"].ToString() + "\n";
                        }
                    }
                }

                con.Close();

                if (!string.IsNullOrEmpty(userEmail) && !string.IsNullOrEmpty(reminderText))
                {
                    SendEmail(userEmail, reminderText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending reminder email: " + ex.Message);
            }
        }

        private void SendEmail(string toEmail, string reminderText)
        {
            try
            {
                // SMTP credentials read from App.config (see appSettings).
                string smtpUser = System.Configuration.ConfigurationManager.AppSettings["SmtpUser"];
                string smtpPassword = System.Configuration.ConfigurationManager.AppSettings["SmtpPassword"];

                if (string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPassword))
                {
                    MessageBox.Show("Email is not configured. Add SmtpUser and SmtpPassword in App.config (use a Gmail App Password).", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SmtpClient client = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(smtpUser, smtpPassword),
                    EnableSsl = true
                };

                MailMessage mailMessage = new MailMessage()
                {
                    From = new MailAddress(smtpUser, "AiubSteam"),
                    Subject = "Daily Reminder",
                    Body = "Here are your reminders for today:\n" + reminderText,
                    IsBodyHtml = false
                };

                mailMessage.To.Add(toEmail);
                client.Send(mailMessage);
                MessageBox.Show("Reminder email sent successfully to " + toEmail, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to send email: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            previousForm.Show();
            this.Close();
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            txtReminder.Text = "";
        }
    }
}
