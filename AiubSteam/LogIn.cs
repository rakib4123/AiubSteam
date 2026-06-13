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
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
            AiubSteam.Theme.Apply(this);
        }

        private void Backbutton_Click(object sender, EventArgs e)
        {
            HomePage homePage = new HomePage();
            homePage.Show();
            this.Hide();
        }

        private void LogIn_Load(object sender, EventArgs e)
        {
            passtextbox.Text = "Enter Your Password";
            passtextbox.UseSystemPasswordChar = false;
           
        }

        private void signintext_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ForgetPage forgetPage = new ForgetPage();
            forgetPage.Show();
            this.Hide();
        }


        private void clearbutton_Click(object sender, EventArgs e)
        {
            idtextbox.Clear();
            idtextbox.Text = "Enter Your ID";
            passtextbox.Clear();
            passtextbox.Text = "Enter Your Password";
            passtextbox.UseSystemPasswordChar = false;  
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            HomePage homePage = new HomePage();
            homePage.Show();
            this.Hide();
        }

        private void createaccountbutton_Click(object sender, EventArgs e)
        {
            RegistrationPage registrationPage = new RegistrationPage();
            registrationPage.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                passtextbox.UseSystemPasswordChar = false; // Show password
            }
            else if (passtextbox.Text == "Enter Your Password")
            {
                passtextbox.UseSystemPasswordChar = false;
            }
            else
            {
                passtextbox.UseSystemPasswordChar = true; // Hide password
            }

        }

        private void passtextbox_Leave_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(passtextbox.Text))
            {
                passtextbox.Text = "Enter Your Password";
                passtextbox.ForeColor = SystemColors.WindowText;
                passtextbox.UseSystemPasswordChar = false; // Show text as normal
            }
           
        }

        private void passtextbox_Enter_1(object sender, EventArgs e)
        {
            if (passtextbox.Text == "Enter Your Password")
            {
                passtextbox.Text = "";
                passtextbox.UseSystemPasswordChar = true;
                passtextbox.ForeColor = SystemColors.WindowText;
            }
        }

        private void idtextbox_Enter_1(object sender, EventArgs e)
        {
            if (idtextbox.Text == "Enter Your ID")
            {
                idtextbox.Text = "";
                idtextbox.ForeColor = SystemColors.WindowText;
            }
        }

        private void idtextbox_Leave_1(object sender, EventArgs e)
        {
            if (idtextbox.Text == "")
            {
                idtextbox.Text = "Enter Your ID";
                idtextbox.ForeColor = SystemColors.WindowText;
            }
        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            if (idtextbox.Text == "Enter Your ID" || string.IsNullOrWhiteSpace(idtextbox.Text))
            {
                MessageBox.Show("Please enter your ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (passtextbox.Text == "Enter Your Password" || string.IsNullOrWhiteSpace(passtextbox.Text))
            {
                MessageBox.Show("Please enter your password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Database connection string
            string connectionString = AiubSteam.DbHelper.ConnectionString;

            // SQL query to check if UserID and Password match
            string query = "SELECT Role, Status, UserID FROM AiubSteam WHERE UserID = @UserID AND Password = @Password";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", idtextbox.Text.Trim());
                        command.Parameters.AddWithValue("@Password", passtextbox.Text.Trim());

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string role = reader["Role"].ToString();
                                string status = reader["Status"].ToString();
                                string loggedInUserID = reader["UserID"].ToString();

                                if (status == "Registered")
                                {
                                    // Redirect to the respective page based on the role
                                    if (role == "Student")
                                    {
                                        StudentMainPage studentMainPage = new StudentMainPage(loggedInUserID);
                                        studentMainPage.Show();
                                        this.Hide();
                                    }
                                    else if (role == "Faculty")
                                    {
                                        FacultyMainPage facultyMainPage = new FacultyMainPage(loggedInUserID);
                                        facultyMainPage.Show();
                                        this.Hide();
                                    }
                                    else
                                    {
                                        MessageBox.Show("Invalid role found in the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                                else if (status == "Pending")
                                {
                                    MessageBox.Show("Your account is under review. Please try again later.", "Account Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show("Your account status is not valid. Please contact support.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Invalid UserID or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                                 
               
            }
        }

        private void gamebutton_Click(object sender, EventArgs e)
        {
            TicTacToe ticTacToe = new TicTacToe();
            ticTacToe.Show();
            this.Hide();
        }
    }
}
