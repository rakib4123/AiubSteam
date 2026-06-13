using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AiubSteam
{
    public partial class GradeUpload : Form
    {
        private Form previousForm;
        private string connectionString = AiubSteam.DbHelper.ConnectionString;
        private string FacultyID;

        public GradeUpload(Form previousForm, string facultyID)
        {
            InitializeComponent();
            AiubSteam.Theme.Apply(this);
            this.previousForm = previousForm;
            FacultyID = facultyID;
            cgpatext.ReadOnly = true;

            studentcheckedListBox.MouseUp += studentcheckedListBox_MouseUp;
        }

        private void LoadChannels()
        {
            string query = "SELECT ChannelName FROM Channels WHERE FacultyID = @FacultyID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FacultyID", FacultyID);
                        SqlDataReader reader = command.ExecuteReader();

                        channelcomboBox.Items.Clear();
                        while (reader.Read())
                        {
                            channelcomboBox.Items.Add(reader["ChannelName"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading channels: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void channelcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudentsForChannel();
            cgpatext.Clear();
        }

        private void LoadStudentsForChannel()
        {
            string selectedChannel = channelcomboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedChannel)) return;

            string query = @"
                SELECT CS.StudentID 
                FROM ChannelStudents CS
                INNER JOIN Channels C ON CS.ChannelID = C.ChannelID
                WHERE C.ChannelName = @ChannelName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelName", selectedChannel);
                        SqlDataReader reader = command.ExecuteReader();

                        studentcheckedListBox.Items.Clear();
                        while (reader.Read())
                        {
                            studentcheckedListBox.Items.Add(reader["StudentID"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading students: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void studentcheckedListBox_MouseUp(object sender, MouseEventArgs e)
        {
            int index = studentcheckedListBox.IndexFromPoint(e.Location);

            if (index != ListBox.NoMatches && e.Button == MouseButtons.Left)
            {
                // Toggle checked state and ensure only one item is checked
                bool isChecked = studentcheckedListBox.GetItemChecked(index);

                for (int i = 0; i < studentcheckedListBox.Items.Count; i++)
                {
                    studentcheckedListBox.SetItemChecked(i, false);
                }

                studentcheckedListBox.SetItemChecked(index, !isChecked);
            }
        }


        private void studentcheckedListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            cgpatext.Clear();

            if (studentcheckedListBox.SelectedItem == null) return;

            string selectedStudentID = studentcheckedListBox.SelectedItem.ToString();
            string selectedChannel = channelcomboBox.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedStudentID) || string.IsNullOrEmpty(selectedChannel))
            {
                MessageBox.Show("Please select a valid student and channel.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DisplayStudentCGPA(selectedStudentID, selectedChannel);
        }

        private void DisplayStudentCGPA(string studentID, string channelName)
        {
            string query = @"
                SELECT R.CGPA 
                FROM Registrations R
                INNER JOIN Courses CO ON R.CourseID = CO.CourseID
                INNER JOIN Channels C ON C.ChannelName = CO.CourseName
                WHERE R.SerialNo = @StudentID AND C.ChannelName = @ChannelName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StudentID", studentID);
                        command.Parameters.AddWithValue("@ChannelName", channelName);

                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            object cgpa = reader["CGPA"];
                            cgpatext.Text = cgpa != DBNull.Value ? cgpa.ToString() : "N/A";
                        }
                        else
                        {
                            cgpatext.Text = "No CGPA found";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading CGPA: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void updatebutton_Click(object sender, EventArgs e)
        {
            if (studentcheckedListBox.CheckedItems.Count != 1)
            {
                MessageBox.Show("Please select a single student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedStudentID = studentcheckedListBox.CheckedItems[0].ToString();
            string selectedChannel = channelcomboBox.SelectedItem?.ToString();
            string cgpaValue = cgpatextBox.Text.Trim();

            if (string.IsNullOrEmpty(cgpaValue) || !decimal.TryParse(cgpaValue, out decimal cgpa))
            {
                MessageBox.Show("Please enter a valid CGPA.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cgpa < 0.0m || cgpa > 4.0m)
            {
                MessageBox.Show("CGPA must be between 0.0 and 4.0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UpdateStudentCGPA(selectedStudentID, selectedChannel, cgpa);
            cgpatextBox.Clear();
        }

        private void UpdateStudentCGPA(string studentID, string channelName, decimal cgpa)
        {
            string query = @"
                UPDATE R
                SET R.CGPA = @CGPA
                FROM Registrations R
                INNER JOIN Channels C ON C.ChannelName = @ChannelName
                INNER JOIN Courses CO ON CO.CourseName = C.ChannelName
                WHERE R.SerialNo = @StudentID AND R.CourseID = CO.CourseID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CGPA", cgpa);
                        command.Parameters.AddWithValue("@StudentID", studentID);
                        command.Parameters.AddWithValue("@ChannelName", channelName);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("CGPA updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DisplayStudentCGPA(studentID, channelName);
                        }
                        else
                        {
                            MessageBox.Show("CGPA update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating CGPA: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            previousForm.Show();
            this.Close();
        }

        private void GradeUpload_Load(object sender, EventArgs e)
        {
            LoadChannels();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
