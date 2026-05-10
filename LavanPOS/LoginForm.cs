using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LavanPOS
{
    public class LoginForm : Form
    {
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private Button btnExit = null!;
        private Label lblTitle = null!;
        private Label lblUsername = null!;
        private Label lblPassword = null!;
        private Panel panelMain = null!;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnExit = new Button();
            this.lblTitle = new Label();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.panelMain = new Panel();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            
            // panelMain
            this.panelMain.BackColor = Color.White;
            this.panelMain.Controls.Add(this.lblPassword);
            this.panelMain.Controls.Add(this.lblUsername);
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.btnExit);
            this.panelMain.Controls.Add(this.btnLogin);
            this.panelMain.Controls.Add(this.txtPassword);
            this.panelMain.Controls.Add(this.txtUsername);
            this.panelMain.Location = new Point(50, 40);
            this.panelMain.Size = new Size(300, 300);
            this.panelMain.Dock = DockStyle.Fill;
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(50, 30);
            this.lblTitle.Text = "Velmurugan POS Login";
            
            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new Point(40, 100);
            this.lblUsername.Text = "Username:";
            
            // txtUsername
            this.txtUsername.Location = new Point(40, 120);
            this.txtUsername.Size = new Size(220, 25);
            
            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new Point(40, 160);
            this.lblPassword.Text = "Password:";
            
            // txtPassword
            this.txtPassword.Location = new Point(40, 180);
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new Size(220, 25);
            
            // btnLogin
            this.btnLogin.Location = new Point(40, 230);
            this.btnLogin.Size = new Size(100, 35);
            this.btnLogin.Text = "Login";
            this.btnLogin.BackColor = Color.LightSteelBlue;
            this.btnLogin.Click += new EventHandler(this.BtnLogin_Click);
            
            // btnExit
            this.btnExit.Location = new Point(160, 230);
            this.btnExit.Size = new Size(100, 35);
            this.btnExit.Text = "Exit";
            this.btnExit.BackColor = Color.LightCoral;
            this.btnExit.Click += new EventHandler(this.BtnExit_Click);
            
            // LoginForm
            this.ClientSize = new Size(400, 380);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Login - Velmurugan POS";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Validate against database
                string query = "SELECT UserId, Username, Role FROM Users WHERE Username = @Username AND Password = @Password";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Username", username),
                    new SqlParameter("@Password", password)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    Session.UserId = Convert.ToInt32(dt.Rows[0]["UserId"]);
                    Session.Username = dt.Rows[0]["Username"].ToString();
                    Session.Role = dt.Rows[0]["Role"].ToString();

                    MainForm mainForm = new MainForm();
                    this.Hide();
                    mainForm.ShowDialog();
                    // User logged out or closed MainForm
                    Session.UserId = 0;
                    Session.Username = null;
                    Session.Role = null;
                    this.Show();
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                System.IO.File.WriteAllText("error_log.txt", ex.ToString());
                MessageBox.Show("Database error. Have you executed the SQL script and updated the Data Source?\nException: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
