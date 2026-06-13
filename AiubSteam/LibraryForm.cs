using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace LibrarySystem
{
    public partial class LibraryForm : Form
    {
        private Form previousForm;
        private string jsonFilePath = "books.json";  // JSON file to store book records
        private string booksFolder = "Books";
        private string role;

        public LibraryForm(Form previousForm, string role)
        {
            InitializeComponent();
            AiubSteam.Theme.Apply(this);
            InitializeDataGridView();
            this.previousForm = previousForm;
            this.role = role;
        }

        private void LibraryForm_Load(object sender, EventArgs e)
        {
            LoadBooks();

            // Handle role-based UI configurations
            if (role == "Student")
            {
                infopanel.Visible = false;
                if (dataGridView.Columns["DeleteButton"] != null)
                {
                    dataGridView.Columns["DeleteButton"].Visible = false;
                }
            }
            else 
            {
                infopanel.Visible = true;
                if (dataGridView.Columns["DeleteButton"] != null)
                {
                    dataGridView.Columns["DeleteButton"].Visible = true;
                }
            }
           
        }

        private void InitializeDataGridView()
        {
            // Configure DataGridView columns
            dataGridView.Columns.Clear();
            dataGridView.AutoGenerateColumns = false;
            dataGridView.AllowUserToAddRows = false; // Disable placeholder row

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Title", HeaderText = "Title" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Author", HeaderText = "Author" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Genre", HeaderText = "Genre" });

            // Add Open button column
            var openButtonColumn = new DataGridViewButtonColumn
            {
                Name = "OpenButton",
                HeaderText = "Open",
                Text = "Open File",
                UseColumnTextForButtonValue = true
            };
            dataGridView.Columns.Add(openButtonColumn);

            // Add Delete button column
            var deleteButtonColumn = new DataGridViewButtonColumn
            {
                Name = "DeleteButton",
                HeaderText = "Delete",
                Text = "Delete",
                UseColumnTextForButtonValue = true
            };
            dataGridView.Columns.Add(deleteButtonColumn);

            dataGridView.CellClick += DataGridView_CellClick;
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            // Validate input fields
            if (!ValidateInput())
            {
                return;
            }

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "All Files|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                UploadBook(txtTitle.Text.Trim(), txtAuthor.Text.Trim(), txtGenre.Text.Trim(), filePath);
                LoadBooks();

                MessageBox.Show("Book uploaded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear the textboxes after a successful upload
                ClearInputFields();
            }
        }

        // Method to validate input fields
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Author cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAuthor.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtGenre.Text))
            {
                MessageBox.Show("Genre cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGenre.Focus();
                return false;
            }

            return true;
        }

        // Method to clear the input fields
        private void ClearInputFields()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtGenre.Clear();
        }


        private void UploadBook(string title, string author, string genre, string filePath)
        {
            if (!Directory.Exists(booksFolder))
                Directory.CreateDirectory(booksFolder);

            if (!File.Exists(jsonFilePath))
                File.WriteAllText(jsonFilePath, "[]");

            string destPath = Path.Combine(booksFolder, Path.GetFileName(filePath));
            File.Copy(filePath, destPath, true);

            List<Book> books = GetBooks();
            books.Add(new Book { Title = title, Author = author, Genre = genre, FilePath = destPath });

            File.WriteAllText(jsonFilePath, JsonConvert.SerializeObject(books, Formatting.Indented));
        }

        private List<Book> GetBooks()
        {
            if (!File.Exists(jsonFilePath)) return new List<Book>();

            string jsonContent = File.ReadAllText(jsonFilePath);
            return JsonConvert.DeserializeObject<List<Book>>(jsonContent) ?? new List<Book>();
        }

        private void LoadBooks()
        {
            dataGridView.DataSource = null;
            dataGridView.DataSource = GetBooks();
            dataGridView.Refresh(); // Ensure the DataGridView is refreshed
        }

        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView.Rows.Count) // Ensure valid row
            {
                var books = GetBooks();
                var selectedBook = books[e.RowIndex];

                if (e.ColumnIndex == dataGridView.Columns["OpenButton"].Index)
                {
                    OpenBookFile(selectedBook.FilePath);
                }
                else if (e.ColumnIndex == dataGridView.Columns["DeleteButton"].Index)
                {
                    DeleteBookRecord(selectedBook);
                }
            }
        }

        private void OpenBookFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                System.Diagnostics.Process.Start(filePath);
            }
            else
            {
                MessageBox.Show("File not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteBookRecord(Book book)
        {
            var books = GetBooks();
            var bookToRemove = books.Find(b => b.Title == book.Title && b.Author == book.Author && b.FilePath == book.FilePath);
            if (bookToRemove != null)
            {
                books.Remove(bookToRemove);

                // Delete the file if it exists
                if (File.Exists(book.FilePath))
                {
                    File.Delete(book.FilePath);
                }

                File.WriteAllText(jsonFilePath, JsonConvert.SerializeObject(books, Formatting.Indented));
                LoadBooks(); // Refresh DataGridView after deletion

                MessageBox.Show("Book record deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Book record not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            previousForm.Show();
            this.Close();
        }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public string FilePath { get; set; }
    }
}
