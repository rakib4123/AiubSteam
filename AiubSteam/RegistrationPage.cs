using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AiubSteam
{
    public partial class RegistrationPage : Form
    {

        string otpCode;

        public RegistrationPage()
        {
            InitializeComponent();
            AiubSteam.Theme.Apply(this);
        }

        private string connectionString = AiubSteam.DbHelper.ConnectionString;

        private void backbutton_Click(object sender, EventArgs e)
        {
            LogIn logIn = new LogIn();
            logIn.Show();
            this.Hide();
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            HomePage homePage = new HomePage();
            homePage.Show();
            this.Hide();
        }

        private void studentcheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (studentcheckBox.Checked) 
            {
                
                faccheckBox.Checked = false;
                studentpanel.Visible = true;
                sendcodepanel.Visible = false;
                stlabel.Visible = true;
                 
            }
            else
            {
                
                studentpanel.Visible = false;
                stlabel.Visible= false;
                
            }
        }

        private void RegistrationPage_Load(object sender, EventArgs e)
        {
            studentpanel.Visible = false;
            stlabel.Visible = false;
            faclabel.Visible = false;
            sendcodepanel.Visible = false;
            submitbutton.Visible = false;
        }

      
        private void faccheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (faccheckBox.Checked)
            {
                studentcheckBox.Checked = false;
                sendcodepanel.Visible = false;
                faclabel.Visible = true;
                studentpanel.Visible = true;
            }
           
            else
            {
                studentpanel.Visible = false;
                faclabel.Visible = false;  
            }
        }

        private void PIClabel_Click(object sender, EventArgs e)
        {

        }

        private void submitbutton_Click(object sender, EventArgs e)
        {
            // Validate that all required fields are filled
            if (string.IsNullOrWhiteSpace(nametextBox.Text) ||
                string.IsNullOrWhiteSpace(phonetextBox.Text) ||
                string.IsNullOrWhiteSpace(idtextBox.Text) ||
                string.IsNullOrWhiteSpace(emailtextBox.Text) ||
                pictureBox1.Image == null ||
                string.IsNullOrWhiteSpace(passtextBox.Text) ||
                string.IsNullOrWhiteSpace(confirmpasstextBox.Text))
            {
                MessageBox.Show("Please fill all the fields and upload a photo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate Name (must be alphabets and spaces only)
            if (!System.Text.RegularExpressions.Regex.IsMatch(nametextBox.Text, @"^[A-Za-z\s]+$"))
            {
                MessageBox.Show("Name can only contain alphabets and spaces.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate Phone Number (must be 11 digits)
            if (!int.TryParse(phonetextBox.Text, out _) || phonetextBox.Text.Length != 11)
            {
                MessageBox.Show("Phone number must be interger and contains exactly 11 digits.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate User ID
            if (studentcheckBox.Checked)
            {
                // Student ID must follow the format **-*****-*
                if (!System.Text.RegularExpressions.Regex.IsMatch(idtextBox.Text, @"^\d{2}-\d{5}-\d$"))
                {
                    MessageBox.Show("Student ID must follow the format **-*****-*.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else if (faccheckBox.Checked)
            {
                // Faculty ID must follow the format ***-****-**
                if (!System.Text.RegularExpressions.Regex.IsMatch(idtextBox.Text, @"^\d{4}-\d{4}-\d{2}$"))
                {
                    MessageBox.Show("Faculty ID must follow the format ****-****-**.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Validate Email (must end with @gmail.com)
            if (!emailtextBox.Text.EndsWith("@gmail.com"))
            {
                MessageBox.Show("Email must end with '@gmail.com'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate Date of Birth (must be year 2004 or earlier)
            if (dateTimePicker1.Value.Year > 2004)
            {
                MessageBox.Show("Date of Birth must be the year 2004 or earlier.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate Password (must match confirm password)
            if (passtextBox.Text != confirmpasstextBox.Text)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // If all validations pass, proceed with the registration process
            try
            {
                string userID = idtextBox.Text.Trim();

                if (IsUserIDExists(userID))
                {
                    MessageBox.Show("The UserID already exists. Please use a different UserID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Collect user input
                string name = nametextBox.Text.Trim();
                int phone = int.Parse(phonetextBox.Text.Trim());
                string email = emailtextBox.Text.Trim();
                DateTime dob = dateTimePicker1.Value;
                string password = passtextBox.Text.Trim();
                byte[] photo = GetPhotoData(); // Retrieve photo data from PictureBox
                string role;
                string status = "Pending";
                if (studentcheckBox.Checked)
                {
                    role = "Student";
                }
                else
                {
                    role = "Faculty";
                }
                // Create UserInfo object
                UserInfo newUser = new UserInfo(name, phone, userID, email, photo, dob, password,role,status);

                // Insert user into database
                InsertUserIntoDatabase(newUser);

                MessageBox.Show("Registration Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear form after successful registration
                ClearForm();
            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Invalid input format: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

           
            LogIn logIn = new LogIn();
            logIn.Show();
            this.Hide();

        }

        private bool IsUserIDExists(string userID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM AiubSteam WHERE UserID = @UserID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    int count = (int)command.ExecuteScalar();
                    return count > 0; // Return true if UserID exists, otherwise false
                }
            }
        }

        private byte[] GetPhotoData()
        {
            // Convert photo from PictureBox into a byte array
            if (pictureBox1.Image != null)
            {
                using (var ms = new System.IO.MemoryStream())
                {
                    pictureBox1.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    return ms.ToArray();
                }
            }
            return null;
        }


        private void InsertUserIntoDatabase(UserInfo user)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "INSERT INTO AiubSteam (Name, Phone, UserID, Email, Photo, DOB, Password, Role, Status) " +
                               "VALUES (@Name, @Phone, @UserID, @Email, @Photo, @DOB, @Password, @Role, @Status)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", user.Name);
                    command.Parameters.AddWithValue("@Phone", user.Phone);
                    command.Parameters.AddWithValue("@UserID", user.UserID);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = user.Photo ?? (object)DBNull.Value;
                    command.Parameters.AddWithValue("@DOB", user.DOB);
                    command.Parameters.AddWithValue("@Password", user.Password);
                    command.Parameters.AddWithValue("@Role", user.Role);
                    command.Parameters.AddWithValue("@Status", user.Status);

                    command.ExecuteNonQuery();
                }
            }
        }

        private void ClearForm()
        {
            // Clear all input fields
            nametextBox.Clear();
            phonetextBox.Clear();
            idtextBox.Clear();
            emailtextBox.Clear();
            passtextBox.Clear();
            pictureBox1.Image = null;
            studentcheckBox.Checked = false;
            faccheckBox.Checked = false;
        }


        private void submitbutton_Enter(object sender, EventArgs e)
        {
            
        }

        private void submitbutton_MouseEnter(object sender, EventArgs e)
        {
            submitbutton.BackColor = SystemColors.MenuHighlight;
            submitbutton.ForeColor = SystemColors.MenuText;
        }

        private void submitbutton_MouseLeave(object sender, EventArgs e)
        {
            submitbutton.BackColor = SystemColors.HotTrack;
            submitbutton.ForeColor = SystemColors.ButtonHighlight;
        }

        private void uploadbutton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select a Photo";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Display the selected image in the PictureBox
                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName);

                    // Optional: You can also store the file path if needed
                    string selectedFilePath = openFileDialog.FileName;
                }
            }
        }

        private void sendcodebutton_Click(object sender, EventArgs e)
        {
            sendcodepanel.Visible = true;

            Random rnd = new Random();
            otpCode = rnd.Next(100000, 1000000).ToString(); // always a 6-digit code
            string message = "Your OTP Verification Code Is: " + otpCode + "\n";

            // SMTP credentials are read from App.config (appSettings) so they are
            // not hardcoded in source. Set SmtpUser / SmtpPassword there.
            string smtpUser = System.Configuration.ConfigurationManager.AppSettings["SmtpUser"];
            string smtpPassword = System.Configuration.ConfigurationManager.AppSettings["SmtpPassword"];

            if (string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPassword))
            {
                MessageBox.Show("Email is not configured. Add SmtpUser and SmtpPassword in App.config (use a Gmail App Password).", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SmtpClient Client = new SmtpClient()
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential()
                {
                    UserName = smtpUser,
                    Password = smtpPassword
                }
            };

            MailAddress FromEmail = new MailAddress(smtpUser, "AiubSteam");
            MailAddress ToEmail = null;

            try
            {
                if (studentcheckBox.Checked)
                {
                    if (string.IsNullOrWhiteSpace(emailtextBox.Text))
                    {
                        MessageBox.Show("Email field cannot be empty!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (!emailtextBox.Text.Contains("@") || !emailtextBox.Text.Contains("."))
                    {
                        MessageBox.Show("Invalid email format!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    ToEmail = new MailAddress(emailtextBox.Text, "Receiver");
                    faccheckBox.Visible = false;
                }
                else if (faccheckBox.Checked)
                {
                    if (string.IsNullOrWhiteSpace(emailtextBox.Text))
                    {
                        MessageBox.Show("Email field cannot be empty!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (!emailtextBox.Text.Contains("@") || !emailtextBox.Text.Contains("."))
                    {
                        MessageBox.Show("Invalid email format!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    ToEmail = new MailAddress("ai.api.rakib@gmail.com", "Receiver");
                    studentcheckBox.Visible = false;
                }
                else
                {
                    MessageBox.Show("Please select either Student or Faculty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MailMessage Message = new MailMessage()
                {
                    From = FromEmail,
                    Subject = "Account Verification Code",
                    Body = message + "You Don't Need To Reply To This Mail..."
                };
                Message.To.Add(ToEmail);

                try
                {
                    Client.Send(Message);
                    MessageBox.Show($"OTP has been sent successfully to {ToEmail.Address}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SmtpException smtpEx)
                {
                    MessageBox.Show($"Failed to send email. SMTP Error: {smtpEx.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while sending the email: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException formatEx)
            {
                MessageBox.Show($"Invalid email address format: {formatEx.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void verifybutton_Click(object sender, EventArgs e)
        {
           
                if (verifytextBox.Text == otpCode)
                {
                    submitbutton.Visible = true;
                    MessageBox.Show("Email Verification Is Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                  MessageBox.Show($"UnSuccessful,You Have Inputted Wrong OTP", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
           
            
                
            
        }
    }

        
}

