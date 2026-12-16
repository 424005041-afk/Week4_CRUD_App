
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week4_CRUD_App
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername = new TextBox();
        private TextBox txtPassword = new TextBox();
        private Button btnLogin = new Button();
        private CheckBox chkShowPassword = new CheckBox();

        public LoginForm()
        {
            CreateInterface();
        }

        private void CreateInterface()
        {
            this.Text = "Student Management - Login";
            this.Size = new Size(400, 330);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // TITLE
            Label title = new Label();
            title.Text = "STUDENT MANAGEMENT LOGIN";
            title.Font = new Font("Arial", 14, FontStyle.Bold);
            title.Location = new Point(40, 30);
            title.Size = new Size(320, 30);
            Controls.Add(title);

            // USERNAME LABEL
            Label lblUsername = new Label();
            lblUsername.Text = "Username:";
            lblUsername.Location = new Point(40, 100);
            lblUsername.Size = new Size(100, 25);
            Controls.Add(lblUsername);

            // USERNAME TEXTBOX
            txtUsername.Location = new Point(140, 95);
            txtUsername.Size = new Size(200, 25);
            Controls.Add(txtUsername);

            // PASSWORD LABEL
            Label lblPassword = new Label();
            lblPassword.Text = "Password:";
            lblPassword.Location = new Point(40, 145);
            lblPassword.Size = new Size(100, 25);
            Controls.Add(lblPassword);

            // PASSWORD TEXTBOX
            txtPassword.Location = new Point(140, 140);
            txtPassword.Size = new Size(200, 25);
            txtPassword.UseSystemPasswordChar = true;
            Controls.Add(txtPassword);

            // SHOW PASSWORD CHECKBOX
            chkShowPassword.Text = "Show Password";
            chkShowPassword.Location = new Point(140, 175);
            chkShowPassword.AutoSize = true;
            chkShowPassword.CheckedChanged +=
                ChkShowPassword_CheckedChanged;
            Controls.Add(chkShowPassword);

            // LOGIN BUTTON
            btnLogin.Text = "LOGIN";
            btnLogin.Location = new Point(140, 210);
            btnLogin.Size = new Size(200, 35);
            btnLogin.Click += BtnLogin_Click;
            Controls.Add(btnLogin);
        }

        // SHOW OR HIDE PASSWORD
        private void ChkShowPassword_CheckedChanged(
            object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;
        }

        // LOGIN FUNCTION
        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // CHECK EMPTY FIELDS
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter both username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // CHECK LOGIN CREDENTIALS
            if (username == "admin" && password == "admin123")
            {
                MessageBox.Show(
                    "Login successful!",
                    "Welcome",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Hide();

                MainForm main = new MainForm();

                main.FormClosed += (s, args) =>
                {
                    this.Close();
                };

                main.Show();
            }
            else
            {
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
