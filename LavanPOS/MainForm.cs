using System;
using System.Drawing;
using System.Windows.Forms;

namespace LavanPOS
{
    public class MainForm : Form
    {
        private Panel panelSidebar = null!;
        private Panel panelMain = null!;
        
        private Button btnPos = null!;
        private Button btnProducts = null!;
        private Button btnReports = null!;
        private Button btnLogout = null!;
        
        private Label lblLogo = null!;
        
        private PosControl posControl = null!;
        private ProductsControl productsControl = null!;
        private ReportsControl reportsControl = null!;

        public MainForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            
            // Initialize User Controls
            posControl = new PosControl { Dock = DockStyle.Fill };
            productsControl = new ProductsControl { Dock = DockStyle.Fill };
            reportsControl = new ReportsControl { Dock = DockStyle.Fill };

            // Default View
            SwitchView(posControl);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new Panel();
            this.panelMain = new Panel();
            this.btnPos = new Button();
            this.btnProducts = new Button();
            this.btnReports = new Button();
            this.btnLogout = new Button();
            this.lblLogo = new Label();

            this.SuspendLayout();

            // panelSidebar
            this.panelSidebar.Dock = DockStyle.Left;
            this.panelSidebar.Width = 250;
            this.panelSidebar.BackColor = Color.FromArgb(45, 52, 54); // Dark Gray
            this.panelSidebar.Controls.Add(this.lblLogo);
            this.panelSidebar.Controls.Add(this.btnPos);
            this.panelSidebar.Controls.Add(this.btnProducts);
            this.panelSidebar.Controls.Add(this.btnReports);
            this.panelSidebar.Controls.Add(this.btnLogout);

            // lblLogo
            this.lblLogo.Text = "VELMURUGAN\nPOS";
            this.lblLogo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblLogo.ForeColor = Color.Orange;
            this.lblLogo.Dock = DockStyle.Top;
            this.lblLogo.Height = 100;
            this.lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // btnPos
            this.btnPos.Text = "  🛒 POS Billing";
            this.btnPos.Font = new Font("Segoe UI", 14F);
            this.btnPos.ForeColor = Color.White;
            this.btnPos.FlatStyle = FlatStyle.Flat;
            this.btnPos.FlatAppearance.BorderSize = 0;
            this.btnPos.Dock = DockStyle.Top;
            this.btnPos.Height = 60;
            this.btnPos.TextAlign = ContentAlignment.MiddleLeft;
            this.btnPos.Padding = new Padding(20, 0, 0, 0);
            this.btnPos.Cursor = Cursors.Hand;
            this.btnPos.Click += BtnPos_Click;

            // btnProducts
            this.btnProducts.Text = "  📦 Products";
            this.btnProducts.Font = new Font("Segoe UI", 14F);
            this.btnProducts.ForeColor = Color.White;
            this.btnProducts.FlatStyle = FlatStyle.Flat;
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.Dock = DockStyle.Top;
            this.btnProducts.Height = 60;
            this.btnProducts.TextAlign = ContentAlignment.MiddleLeft;
            this.btnProducts.Padding = new Padding(20, 0, 0, 0);
            this.btnProducts.Cursor = Cursors.Hand;
            this.btnProducts.Click += BtnProducts_Click;

            // btnReports
            this.btnReports.Text = "  📊 Reports";
            this.btnReports.Font = new Font("Segoe UI", 14F);
            this.btnReports.ForeColor = Color.White;
            this.btnReports.FlatStyle = FlatStyle.Flat;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.Dock = DockStyle.Top;
            this.btnReports.Height = 60;
            this.btnReports.TextAlign = ContentAlignment.MiddleLeft;
            this.btnReports.Padding = new Padding(20, 0, 0, 0);
            this.btnReports.Cursor = Cursors.Hand;
            this.btnReports.Click += BtnReports_Click;

            // btnLogout
            this.btnLogout.Text = "  🚪 Logout";
            this.btnLogout.Font = new Font("Segoe UI", 14F);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Dock = DockStyle.Bottom;
            this.btnLogout.Height = 60;
            this.btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            this.btnLogout.Padding = new Padding(20, 0, 0, 0);
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.Click += BtnLogout_Click;

            // panelMain
            this.panelMain.Dock = DockStyle.Fill;
            this.panelMain.BackColor = Color.WhiteSmoke;

            // MainForm
            this.ClientSize = new Size(1200, 700);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.Text = "Velmurugan POS System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }

        private void SwitchView(UserControl control)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(control);
        }

        private void BtnPos_Click(object? sender, EventArgs e)
        {
            posControl.RefreshData();
            SwitchView(posControl);
        }

        private void BtnProducts_Click(object? sender, EventArgs e)
        {
            SwitchView(productsControl);
        }

        private void BtnReports_Click(object? sender, EventArgs e)
        {
            reportsControl.RefreshData();
            SwitchView(reportsControl);
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
