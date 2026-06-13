using GoogleMeetApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace AiubSteam
{
    public partial class channels : Form
    {
        private Form previousForm;
        private string userID;
        private string role;
        string connectionString = AiubSteam.DbHelper.ConnectionString;

        public channels(Form previousForm, string userID, string role)
        {
            InitializeComponent();
            AiubSteam.Theme.Apply(this);
            this.previousForm = previousForm;
            this.userID = userID;
            this.role = role;

            LoadChannels();
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {

            previousForm.Show();
            this.Close();

        }

        private void Meetingbutton_Click(object sender, EventArgs e)
        {
            VideoConf videoConf = new VideoConf(this, role);
            videoConf.Show();
            this.Hide();
        }


        private void LoadChannels()
        {
            // Database connection string

            string query;

            // Check the role and build the appropriate query
            if (role == "Student")
            {
                query = @"
            SELECT c.ChannelName 
            FROM Channels c
            INNER JOIN ChannelStudents cs ON c.ChannelID = cs.ChannelID
            WHERE cs.StudentID = @UserID";
            }
            else if (role == "Faculty")
            {
                query = @"
            SELECT ChannelName 
            FROM Channels 
            WHERE FacultyID = @UserID";
            }
            else
            {
                MessageBox.Show("Invalid role. Unable to load channels.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Add channel names to the checkedListBox
                                checkedListBox.Items.Add(reader["ChannelName"].ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while loading channels: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

          
        }

        private void Assigmentbutton_Click(object sender, EventArgs e)
        {
            if (checkedListBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a channel.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedChannel = checkedListBox.SelectedItem.ToString();
            string channelId = GetChannelIdByName(selectedChannel);

            if (string.IsNullOrEmpty(channelId))
            {
                MessageBox.Show("Unable to find ChannelID for the selected channel.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (role == "Faculty")
            {
                // Open the AssignmentRetrive form for faculty
                AssignmentRetrive assignmentRetriveForm = new AssignmentRetrive(this, selectedChannel);
                assignmentRetriveForm.Show();
                this.Hide();
            }
            else if (role == "Student")
            {
                // Check if there's an active assignment for the selected channel
                if (HasActiveAssignment(selectedChannel))
                {
                    // Open the AssignmentUpload form for students
                    AssignmentUpload assignmentUploadForm = new AssignmentUpload(this, userID, channelId);
                    assignmentUploadForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("No active assignment for this channel.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private string GetChannelIdByName(string channelName)
        {
            string channelId = null;
            string query = "SELECT ChannelID FROM Channels WHERE ChannelName = @ChannelName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelName", channelName);

                        object result = command.ExecuteScalar();
                        if (result != null)
                        {
                            channelId = result.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching ChannelID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return channelId;
        }

        private bool HasActiveAssignment(string channelName)
        {
            bool hasAssignment = false;

            string connectionString = AiubSteam.DbHelper.ConnectionString;

            string query = @"
        SELECT COUNT(*) 
        FROM Assignments 
        INNER JOIN Channels ON Assignments.ChannelID = Channels.ChannelID
        WHERE Channels.ChannelName = @ChannelName AND Assignments.IsActive = 1";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelName", channelName);

                        int count = (int)command.ExecuteScalar();
                        hasAssignment = count > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while checking for active assignments: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return hasAssignment;
        }

        private void checkedListBox_Click(object sender, EventArgs e)
        {
            // Get the index of the item clicked
            int index = checkedListBox.IndexFromPoint(checkedListBox.PointToClient(Cursor.Position));

            // Check if the item clicked is valid (i.e., not an empty click)
            if (index != ListBox.NoMatches)
            {
                // Check the item immediately on click
                checkedListBox.SetItemChecked(index, true);

                // Uncheck all other items
                for (int i = 0; i < checkedListBox.Items.Count; i++)
                {
                    if (i != index)
                    {
                        checkedListBox.SetItemChecked(i, false);
                    }
                }
            }
        }



        private void SaveMessageToDatabase(string channelName, string senderID, string message)
        {
            string connectionString = AiubSteam.DbHelper.ConnectionString;

            string query = @"
        INSERT INTO Messages (ChannelID, SenderID, MessageText, Timestamp) 
        SELECT c.ChannelID, @SenderID, @MessageText, GETDATE()
        FROM Channels c WHERE c.ChannelName = @ChannelName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelName", channelName);
                        command.Parameters.AddWithValue("@SenderID", senderID);
                        command.Parameters.AddWithValue("@MessageText", message);

                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving message: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void checkedListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            msgbox.Items.Clear(); // Clear previous messages
            if (checkedListBox.SelectedItem != null)
            {
                string selectedChannel = checkedListBox.SelectedItem.ToString();
                LoadMessages(selectedChannel);
            }
        }

        private void LoadMessages(string channelName)
        {
            msgbox.Items.Clear(); // Clear previous messages

            string connectionString = AiubSteam.DbHelper.ConnectionString;

            string query = @"
    SELECT SenderID, MessageText, Timestamp
    FROM Messages
    INNER JOIN Channels ON Messages.ChannelID = Channels.ChannelID
    WHERE Channels.ChannelName = @ChannelName
    ORDER BY Timestamp ASC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelName", channelName);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                MessageBox.Show("No previous messages found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            while (reader.Read())
                            {
                                string sender = reader["SenderID"].ToString();
                                string message = reader["MessageText"].ToString();
                                string time = Convert.ToDateTime(reader["Timestamp"]).ToString("HH:mm");

                                msgbox.Items.Add($"[{time}] {sender}: {message}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading messages: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



        private void Sendbutton_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter a message.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (checkedListBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a channel first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedChannel = checkedListBox.SelectedItem.ToString();
            string message = textBox1.Text.Trim();

            // Save message to ListBox
            msgbox.Items.Add($"{userID}: {message}");

            // Optional: Save to database
            SaveMessageToDatabase(selectedChannel, userID, message);

            // Clear the input box
            textBox1.Clear();
        }

        private void channels_Load(object sender, EventArgs e)
        {

        }
    }
}