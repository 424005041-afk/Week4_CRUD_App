
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week4_CRUD_App
{
    public partial class MainForm : Form
    {
        private StudentDatabase database = new StudentDatabase();

        private TextBox txtName = new TextBox();
        private TextBox txtCourse = new TextBox();
        private NumericUpDown numYear = new NumericUpDown();
        private DataGridView dgvStudents = new DataGridView();

        private Button btnAdd = new Button();
        private Button btnUpdate = new Button();
        private Button btnDelete = new Button();
        private Button btnClear = new Button();
        private Button btnRefresh = new Button();

        public MainForm()
        {
            CreateInterface();
            LoadStudents();
        }

        private void CreateInterface()
        {
            Text = "Student Records Management System";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label();
            title.Text = "STUDENT RECORDS MANAGEMENT";
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.Location = new Point(25, 20);
            title.Size = new Size(600, 35);
            Controls.Add(title);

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
            btnAdd.Click += BtnAdd_Click;
            Controls.Add(btnAdd);

            btnUpdate.Text = "Update";
            btnUpdate.Location = new Point(500, 85);
            btnUpdate.Click += BtnUpdate_Click;
            Controls.Add(btnUpdate);

            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(420, 130);
            btnDelete.Click += BtnDelete_Click;
            Controls.Add(btnDelete);

            btnClear.Text = "Clear";
            btnClear.Location = new Point(500, 130);
            btnClear.Click += BtnClear_Click;
            Controls.Add(btnClear);

            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(580, 85);
            btnRefresh.Click += (s, e) => LoadStudents();
            Controls.Add(btnRefresh);

            dgvStudents.Location = new Point(30, 240);
            dgvStudents.Size = new Size(820, 280);
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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
                dgvStudents.DataSource = database.GetAllStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load students: " + ex.Message);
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
                    (int)numYear.Value
                );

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
                    dgvStudents.CurrentRow.Cells["StudentId"].Value
                );

                Student student = new Student(
                    id,
                    txtName.Text.Trim(),
                    txtCourse.Text.Trim(),
                    (int)numYear.Value
                );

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
                dgvStudents.CurrentRow.Cells["StudentId"].Value
            );

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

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

        private void DgvStudents_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                txtName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                txtCourse.Text = row.Cells["Course"].Value?.ToString() ?? "";

                numYear.Value = Convert.ToDecimal(
                    row.Cells["YearLevel"].Value
                );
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
    }
}
