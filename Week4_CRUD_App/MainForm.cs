
using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace Week4_CRUD_App
{
    public partial class MainForm : Form
    {
        private StudentDatabase database = new StudentDatabase();

        private TextBox txtName = new TextBox();
        private TextBox txtCourse = new TextBox();
        private TextBox txtSearch = new TextBox();

        private NumericUpDown numYear = new NumericUpDown();
        private DataGridView dgvStudents = new DataGridView();

        private Button btnAdd = new Button();
        private Button btnUpdate = new Button();
        private Button btnDelete = new Button();
        private Button btnClear = new Button();
        private Button btnRefresh = new Button();
        private Button btnLogout = new Button();
        private Button btnExit = new Button();
        private Button btnSearch = new Button();
        private Button btnResetSearch = new Button();
        private Button btnExport = new Button();
        private Button btnImport = new Button();

        private Label lblWelcome = new Label();
        private Label lblStudentCount = new Label();

        public MainForm()
        {
            CreateInterface();
            LoadStudents();
        }

        private void CreateInterface()
        {
            Text = "Student Records Management System";
            Size = new Size(950, 680);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label();
            title.Text = "STUDENT RECORDS MANAGEMENT";
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.Location = new Point(25, 20);
            title.Size = new Size(600, 35);
            Controls.Add(title);

            lblWelcome.Text = "Welcome, Admin!";
            lblWelcome.Font = new Font("Arial", 10, FontStyle.Bold);
            lblWelcome.Location = new Point(700, 25);
            lblWelcome.Size = new Size(200, 25);
            Controls.Add(lblWelcome);

            lblStudentCount.Text = "Total Students: 0";
            lblStudentCount.Font = new Font("Arial", 11, FontStyle.Bold);
            lblStudentCount.ForeColor = Color.DarkBlue;
            lblStudentCount.Location = new Point(700, 50);
            lblStudentCount.Size = new Size(200, 25);
            Controls.Add(lblStudentCount);

            AddLabel("Full Name:", 30, 90);
            txtName.Location = new Point(150, 85);
            txtName.Size = new Size(220, 25);
            Controls.Add(txtName);

            AddLabel("Course:", 30, 135);
            txtCourse.Location = new Point(150, 130);
            txtCourse.Size = new Size(220, 25);
            Controls.Add(txtCourse);

            AddLabel("Year Level:", 30, 180);
            numYear.Location = new Point(150, 175);
            numYear.Minimum = 1;
            numYear.Maximum = 4;
            numYear.Value = 1;
            Controls.Add(numYear);

            btnAdd.Text = "Add";
            btnAdd.Location = new Point(420, 85);
            btnAdd.Size = new Size(70, 30);
            btnAdd.Click += BtnAdd_Click;
            Controls.Add(btnAdd);

            btnUpdate.Text = "Update";
            btnUpdate.Location = new Point(500, 85);
            btnUpdate.Size = new Size(70, 30);
            btnUpdate.Click += BtnUpdate_Click;
            Controls.Add(btnUpdate);

            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(420, 130);
            btnDelete.Size = new Size(70, 30);
            btnDelete.Click += BtnDelete_Click;
            Controls.Add(btnDelete);

            btnClear.Text = "Clear";
            btnClear.Location = new Point(500, 130);
            btnClear.Size = new Size(70, 30);
            btnClear.Click += BtnClear_Click;
            Controls.Add(btnClear);

            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(580, 85);
            btnRefresh.Size = new Size(80, 30);
            btnRefresh.Click += (s, e) => LoadStudents();
            Controls.Add(btnRefresh);

            btnLogout.Text = "Logout";
            btnLogout.Location = new Point(700, 85);
            btnLogout.Size = new Size(100, 30);
            btnLogout.Click += BtnLogout_Click;
            Controls.Add(btnLogout);

            btnExit.Text = "Exit";
            btnExit.Location = new Point(700, 130);
            btnExit.Size = new Size(100, 30);
            btnExit.Click += BtnExit_Click;
            Controls.Add(btnExit);

            txtSearch.Location = new Point(30, 225);
            txtSearch.Size = new Size(220, 25);
            txtSearch.PlaceholderText = "Search student name...";
            Controls.Add(txtSearch);

            btnSearch.Text = "Search";
            btnSearch.Location = new Point(260, 223);
            btnSearch.Size = new Size(80, 30);
            btnSearch.Click += BtnSearch_Click;
            Controls.Add(btnSearch);

            btnResetSearch.Text = "Reset Search";
            btnResetSearch.Location = new Point(350, 223);
            btnResetSearch.Size = new Size(100, 30);
            btnResetSearch.Click += BtnResetSearch_Click;
            Controls.Add(btnResetSearch);

            btnExport.Text = "Export CSV";
            btnExport.Location = new Point(470, 223);
            btnExport.Size = new Size(100, 30);
            btnExport.Click += BtnExport_Click;
            Controls.Add(btnExport);

            btnImport.Text = "Import CSV";
            btnImport.Location = new Point(580, 223);
            btnImport.Size = new Size(100, 30);
            btnImport.Click += BtnImport_Click;
            Controls.Add(btnImport);

            dgvStudents.Location = new Point(30, 270);
            dgvStudents.Size = new Size(870, 330);
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.MultiSelect = false;
            dgvStudents.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.CellClick += DgvStudents_CellClick;
            Controls.Add(dgvStudents);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.Size = new Size(110, 25);
            Controls.Add(label);
        }

        private void LoadStudents()
        {
            try
            {
                var students = database.GetAllStudents();

                dgvStudents.DataSource = null;
                dgvStudents.DataSource = students;

                lblStudentCount.Text =
                    "Total Students: " + students.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load students: " + ex.Message);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                txtName.Text.Trim().Length > 100)
            {
                MessageBox.Show("Enter a valid full name.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCourse.Text) ||
                txtCourse.Text.Trim().Length > 20)
            {
                MessageBox.Show("Enter a valid course.");
                return;
            }

            try
            {
                Student student = new Student(
                    txtName.Text.Trim(),
                    txtCourse.Text.Trim(),
                    (int)numYear.Value);

                if (database.AddStudent(student))
                {
                    MessageBox.Show("Student added successfully.");
                    LoadStudents();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Select a student first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                txtName.Text.Trim().Length > 100 ||
                string.IsNullOrWhiteSpace(txtCourse.Text) ||
                txtCourse.Text.Trim().Length > 20)
            {
                MessageBox.Show("Enter a valid name and course.");
                return;
            }

            try
            {
                int id = Convert.ToInt32(
                    dgvStudents.CurrentRow.Cells["StudentId"].Value);

                Student student = new Student(
                    id,
                    txtName.Text.Trim(),
                    txtCourse.Text.Trim(),
                    (int)numYear.Value);

                if (database.UpdateStudent(student))
                {
                    MessageBox.Show("Student updated successfully.");
                    LoadStudents();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Student not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Select a student first.");
                return;
            }

            int id = Convert.ToInt32(
                dgvStudents.CurrentRow.Cells["StudentId"].Value);

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                try
                {
                    if (database.DeleteStudent(id))
                    {
                        MessageBox.Show("Student deleted successfully.");
                        LoadStudents();
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearch.Text.Trim();

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    MessageBox.Show("Enter a student name to search.");
                    return;
                }

                var students = database.GetAllStudents();

                var results = students.FindAll(student =>
                    student.FullName.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0);

                dgvStudents.DataSource = null;
                dgvStudents.DataSource = results;

                lblStudentCount.Text =
                    "Search Results: " + results.Count;

                if (results.Count == 0)
                    MessageBox.Show("No student found.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }
        }

        private void BtnResetSearch_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadStudents();
        }

        private void DgvStudents_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                txtName.Text =
                    row.Cells["FullName"].Value?.ToString() ?? "";

                txtCourse.Text =
                    row.Cells["Course"].Value?.ToString() ?? "";

                numYear.Value = Convert.ToDecimal(
                    row.Cells["YearLevel"].Value);
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtCourse.Clear();
            numYear.Value = 1;
            dgvStudents.ClearSelection();
        }

        // EXPORT CSV
        private void BtnExport_Click(object? sender, EventArgs e)
        {
            try
            {
                var students = database.GetAllStudents();

                if (students.Count == 0)
                {
                    MessageBox.Show(
                        "There are no student records to export.");
                    return;
                }

                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "CSV Files (*.csv)|*.csv";
                    saveDialog.FileName = "StudentRecords.csv";
                    saveDialog.Title = "Export Student Records";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        StringBuilder csv = new StringBuilder();

                        csv.AppendLine(
                            "Student ID,Full Name,Course,Year Level");

                        foreach (Student student in students)
                        {
                            csv.AppendLine(
                                student.StudentId + "," +
                                EscapeCsv(student.FullName) + "," +
                                EscapeCsv(student.Course) + "," +
                                student.YearLevel);
                        }

                        File.WriteAllText(
                            saveDialog.FileName,
                            csv.ToString(),
                            new UTF8Encoding(true));

                        MessageBox.Show(
                            "Student records exported successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export error: " + ex.Message);
            }
        }

        private string EscapeCsv(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // IMPORT CSV
        private void BtnImport_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "CSV Files (*.csv)|*.csv";
                openDialog.Title = "Import Student Records";

                if (openDialog.ShowDialog() != DialogResult.OK)
                    return;

                int imported = 0;
                int skipped = 0;

                try
                {
                    using (TextFieldParser parser =
                        new TextFieldParser(openDialog.FileName))
                    {
                        parser.TextFieldType = FieldType.Delimited;
                        parser.SetDelimiters(",");
                        parser.HasFieldsEnclosedInQuotes = true;

                        if (!parser.EndOfData)
                            parser.ReadFields();

                        while (!parser.EndOfData)
                        {
                            string[]? data = parser.ReadFields();

                            if (data == null || data.Length != 4)
                            {
                                skipped++;
                                continue;
                            }

                            string fullName = data[1].Trim();
                            string course = data[2].Trim();

                            if (string.IsNullOrWhiteSpace(fullName) ||
                                fullName.Length > 100 ||
                                string.IsNullOrWhiteSpace(course) ||
                                course.Length > 20 ||
                                !int.TryParse(data[3], out int yearLevel) ||
                                yearLevel < 1 || yearLevel > 4)
                            {
                                skipped++;
                                continue;
                            }

                            Student student = new Student(
                                fullName,
                                course,
                                yearLevel);

                            if (database.AddStudent(student))
                                imported++;
                            else
                                skipped++;
                        }
                    }

                    LoadStudents();

                    MessageBox.Show(
                        "Import completed!\n\n" +
                        "Imported: " + imported +
                        "\nSkipped: " + skipped,
                        "Import Results",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Import error: " + ex.Message);
                }
            }
        }

        // LOGOUT
        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                Hide();

                LoginForm login = new LoginForm();

                login.FormClosed += (s, args) => Close();

                login.Show();
            }
        }

        // EXIT
        private void BtnExit_Click(object? sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to exit the application?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
                Application.Exit();
        }
    }
}
