using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AiubSteam
{
    public partial class AddChannelDashBoard : Form
    {
        string connectionString = AiubSteam.DbHelper.ConnectionString;

        public AddChannelDashBoard()
        {
            InitializeComponent();
            AiubSteam.Theme.Apply(this);
            ChanneldataGridView.CellContentClick += ChanneldataGridView_CellContentClick;
        }
        private void ChanneldataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == ChanneldataGridView.Columns["Remove"].Index && e.RowIndex >= 0)
            {
                int channelID = Convert.ToInt32(ChanneldataGridView.Rows[e.RowIndex].Cells["ChannelID"].Value);
                string studentID = ChanneldataGridView.Rows[e.RowIndex].Cells["StudentID"].Value.ToString();

                DialogResult result = MessageBox.Show($"Are you sure you want to remove student {studentID} from this channel?",
                    "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    RemoveStudentFromChannel(channelID, studentID);
                }
            }
        }

        private void RemoveStudentFromChannel(int channelID, string studentID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Check if the student is the only one in the channel
                    string countStudentsQuery = "SELECT COUNT(*) FROM ChannelStudents WHERE ChannelID = @ChannelID";
                    int studentCount = 0;

                    using (SqlCommand command = new SqlCommand(countStudentsQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelID", channelID);
                        studentCount = (int)command.ExecuteScalar();
                    }

                    if (studentCount == 1)
                    {
                        // If the student is the only one, delete the entire channel and associated data
                        DeleteChannel(channelID);
                    }
                    else
                    {
                        // Otherwise, only remove the student from the channel
                        string deleteStudentQuery = "DELETE FROM ChannelStudents WHERE ChannelID = @ChannelID AND StudentID = @StudentID";
                        using (SqlCommand command = new SqlCommand(deleteStudentQuery, connection))
                        {
                            command.Parameters.AddWithValue("@ChannelID", channelID);
                            command.Parameters.AddWithValue("@StudentID", studentID);
                            command.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Student {studentID} removed from the channel.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // Refresh the data grid
                    LoadChannelData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error removing student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void DeleteChannel(int channelID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Delete associated submissions first to maintain referential integrity
                    string deleteSubmissionsQuery = "DELETE FROM Submissions WHERE ChannelID = @ChannelID";
                    using (SqlCommand command = new SqlCommand(deleteSubmissionsQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelID", channelID);
                        command.ExecuteNonQuery();
                    }

                    // Delete associated assignments from Assignments table
                    string deleteAssignmentsQuery = "DELETE FROM Assignments WHERE ChannelID = @ChannelID";
                    using (SqlCommand command = new SqlCommand(deleteAssignmentsQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelID", channelID);
                        command.ExecuteNonQuery();
                    }

                    // Delete associated students from ChannelStudents table
                    string deleteStudentsQuery = "DELETE FROM ChannelStudents WHERE ChannelID = @ChannelID";
                    using (SqlCommand command = new SqlCommand(deleteStudentsQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelID", channelID);
                        command.ExecuteNonQuery();
                    }

                    // Delete associated messages from Messages table
                    string deleteMessagesQuery = "DELETE FROM Messages WHERE ChannelID = @ChannelID";
                    using (SqlCommand command = new SqlCommand(deleteMessagesQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelID", channelID);
                        command.ExecuteNonQuery();
                    }

                    // Finally, delete the channel itself from Channels table
                    string deleteChannelQuery = "DELETE FROM Channels WHERE ChannelID = @ChannelID";
                    using (SqlCommand command = new SqlCommand(deleteChannelQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelID", channelID);
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Channel removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh the data grid
                    LoadChannelData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error removing channel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }




        private void AddChannelDashBoard_Load(object sender, EventArgs e)
        {
            LoadStudentCheckedListBox();
            LoadFacultyComboBox();
            LoadChannelData();
            LoadCoursesComboBox();
            coursecomboBox.SelectedIndexChanged += coursecomboBox_SelectedIndexChanged;

            // Attach single-click toggle event
            StudentCheckedListBox.MouseUp += StudentCheckedListBox_MouseUp;
        }

        private void LoadStudentCheckedListBox()
        {
            string query = "SELECT UserID FROM AiubSteam WHERE Role = 'Student'";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                StudentCheckedListBox.Items.Add(reader["UserID"].ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading students: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void StudentCheckedListBox_MouseUp(object sender, MouseEventArgs e)
        {
            int index = StudentCheckedListBox.IndexFromPoint(e.Location);
            if (index != ListBox.NoMatches && e.Button == MouseButtons.Left)
            {
                // Toggle the checked state on single click
                bool currentState = StudentCheckedListBox.GetItemChecked(index);
                StudentCheckedListBox.SetItemChecked(index, !currentState);
            }
        }

        private void LoadChannelData()
        {
            string query = @"SELECT Channels.ChannelID, Channels.ChannelName, Channels.FacultyID, ChannelStudents.StudentID FROM Channels INNER JOIN ChannelStudents ON Channels.ChannelID = ChannelStudents.ChannelID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        ChanneldataGridView.DataSource = dataTable;

                        if (!ChanneldataGridView.Columns.Contains("Remove"))
                        {
                            DataGridViewButtonColumn removeButtonColumn = new DataGridViewButtonColumn
                            {
                                Name = "Remove",
                                HeaderText = "Remove",
                                Text = "Remove",
                                UseColumnTextForButtonValue = true
                            };
                            ChanneldataGridView.Columns.Add(removeButtonColumn);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading channel data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadCoursesComboBox()
        {
            string query = "SELECT CourseName FROM Courses";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            coursecomboBox.Items.Clear();
                            while (reader.Read())
                            {
                                coursecomboBox.Items.Add(reader["CourseName"].ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading courses: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadFacultyComboBox()
        {
            string query = "SELECT UserID FROM AiubSteam WHERE Role = 'Faculty'";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                FacultycomboBox.Items.Add(reader["UserID"].ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading faculties: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void coursecomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCourse = coursecomboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedCourse))
            {
                MessageBox.Show("Please select a course.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ShowRegisteredStudents(selectedCourse);
        }

        private void ShowRegisteredStudents(string courseName)
        {
            string query = @"SELECT DISTINCT a.UserID FROM Registrations r INNER JOIN Courses c ON r.CourseID = c.CourseID INNER JOIN AiubSteam a ON r.SerialNo = a.UserID WHERE c.CourseName = @courseName AND a.Role = 'Student'";

            StudentCheckedListBox.Items.Clear();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@courseName", courseName);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                StudentCheckedListBox.Items.Add(reader["UserID"].ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading registered students: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void exitbutton_Click_1(object sender, EventArgs e)
        {
            AdminMainPage adminMainPage = new AdminMainPage();
            adminMainPage.Show();
            this.Hide();
        }

        private void createbutton_Click_1(object sender, EventArgs e)
        {
            string channelName = ChannelnametextBox.Text.Trim();

            if (string.IsNullOrEmpty(channelName))
            {
                MessageBox.Show("Please enter a channel name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (FacultycomboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a faculty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (StudentCheckedListBox.CheckedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string facultyID = FacultycomboBox.SelectedItem.ToString();
            List<string> selectedStudents = new List<string>();

            foreach (var item in StudentCheckedListBox.CheckedItems)
            {
                selectedStudents.Add(item.ToString());
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Insert channel into the Channels table
                    string insertChannelQuery = "INSERT INTO Channels (ChannelName, FacultyID) OUTPUT INSERTED.ChannelID VALUES (@ChannelName, @FacultyID)";
                    int channelId;

                    using (SqlCommand command = new SqlCommand(insertChannelQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ChannelName", channelName);
                        command.Parameters.AddWithValue("@FacultyID", facultyID);

                        channelId = (int)command.ExecuteScalar();
                    }

                    // Insert students into the ChannelStudents table
                    string insertStudentsQuery = "INSERT INTO ChannelStudents (ChannelID, StudentID) VALUES (@ChannelID, @StudentID)";

                    foreach (string studentID in selectedStudents)
                    {
                        using (SqlCommand command = new SqlCommand(insertStudentsQuery, connection))
                        {
                            command.Parameters.AddWithValue("@ChannelID", channelId);
                            command.Parameters.AddWithValue("@StudentID", studentID);
                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Channel created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reset the form
                    ChannelnametextBox.Clear();
                    FacultycomboBox.SelectedIndex = -1;
                    for (int i = 0; i < StudentCheckedListBox.Items.Count; i++)
                    {
                        StudentCheckedListBox.SetItemChecked(i, false);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creating channel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            LoadChannelData();
        }

       
    }
}
