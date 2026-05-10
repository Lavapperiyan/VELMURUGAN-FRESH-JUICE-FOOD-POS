using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LavanPOS
{
    public class PosControl : UserControl
    {
        private TableLayoutPanel mainLayout = null!;
        private FlowLayoutPanel flowProducts = null!;
        private Panel panelCart = null!;
        private DataGridView dgvCart = null!;
        private Label lblTax = null!;
        private Button btnPay = null!;
        
        private DataTable cartTable = null!;
        private decimal grandTotal = 0;

        public PosControl()
        {
            InitializeComponent();
            InitCart();
            LoadProductsGrid();
        }

        private void InitializeComponent()
        {
            this.mainLayout = new TableLayoutPanel();
            this.flowProducts = new FlowLayoutPanel();
            this.panelCart = new Panel();
            this.dgvCart = new DataGridView();
            this.lblTax = new Label();
            this.btnPay = new Button();

            this.SuspendLayout();

            // mainLayout
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            this.mainLayout.Dock = DockStyle.Fill;
            this.mainLayout.Controls.Add(this.flowProducts, 0, 0);
            this.mainLayout.Controls.Add(this.panelCart, 1, 0);

            // flowProducts
            this.flowProducts.Dock = DockStyle.Fill;
            this.flowProducts.AutoScroll = true;
            this.flowProducts.Padding = new Padding(20);
            this.flowProducts.BackColor = Color.WhiteSmoke;

            // panelCart
            this.panelCart.Dock = DockStyle.Fill;
            this.panelCart.BackColor = Color.White;
            this.panelCart.Controls.Add(this.dgvCart);
            this.panelCart.Controls.Add(this.lblTax);
            this.panelCart.Controls.Add(this.btnPay);
            this.panelCart.Padding = new Padding(10);

            // dgvCart
            this.dgvCart.Dock = DockStyle.Top;
            this.dgvCart.Height = 500;
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.ReadOnly = true;
            this.dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.BackgroundColor = Color.White;
            this.dgvCart.BorderStyle = BorderStyle.None;
            this.dgvCart.CellClick += DgvCart_CellClick;

            // lblTax
            this.lblTax.Text = "Tax (Included)";
            this.lblTax.AutoSize = true;
            this.lblTax.Font = new Font("Segoe UI", 12F);
            this.lblTax.ForeColor = Color.Gray;
            this.lblTax.Location = new Point(20, 520);

            // btnPay
            this.btnPay.Text = "Pay ₹ 0.00";
            this.btnPay.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            this.btnPay.BackColor = Color.FromArgb(43, 144, 237); // Light blue like image
            this.btnPay.ForeColor = Color.White;
            this.btnPay.FlatStyle = FlatStyle.Flat;
            this.btnPay.FlatAppearance.BorderSize = 0;
            this.btnPay.Dock = DockStyle.Bottom;
            this.btnPay.Height = 100;
            this.btnPay.Cursor = Cursors.Hand;
            this.btnPay.Click += BtnPay_Click;

            this.Controls.Add(this.mainLayout);
            this.Size = new Size(1000, 700);

            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.ResumeLayout(false);
        }

        private void InitCart()
        {
            cartTable = new DataTable();
            cartTable.Columns.Add("ProductId", typeof(int));
            cartTable.Columns.Add("Product", typeof(string));
            cartTable.Columns.Add("Qty", typeof(int));
            cartTable.Columns.Add("Price", typeof(decimal));
            
            dgvCart.AutoGenerateColumns = false;
            
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductId", DataPropertyName = "ProductId", Visible = false });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Product", DataPropertyName = "Product", HeaderText = "Product" });
            
            DataGridViewButtonColumn colMinus = new DataGridViewButtonColumn { Name = "-", HeaderText = "", Text = "-", UseColumnTextForButtonValue = true, Width = 40 };
            colMinus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCart.Columns.Add(colMinus);
            
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Qty", DataPropertyName = "Qty", HeaderText = "Qty", Width = 40 });
            
            DataGridViewButtonColumn colPlus = new DataGridViewButtonColumn { Name = "+", HeaderText = "", Text = "+", UseColumnTextForButtonValue = true, Width = 40 };
            colPlus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCart.Columns.Add(colPlus);
            
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", DataPropertyName = "Price", HeaderText = "Price" });
            
            DataGridViewButtonColumn colX = new DataGridViewButtonColumn { Name = "X", HeaderText = "", Text = "X", UseColumnTextForButtonValue = true, Width = 40 };
            colX.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colX.DefaultCellStyle.ForeColor = Color.Red;
            dgvCart.Columns.Add(colX);

            dgvCart.DataSource = cartTable;
        }

        public void RefreshData()
        {
            LoadProductsGrid();
        }

        private void LoadProductsGrid()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT ProductId, Name, Price, ImagePath FROM Products");
                flowProducts.Controls.Clear();
                
                // Colors array for text tiles
                Color[] colors = { Color.OrangeRed, Color.DarkOrange, Color.LimeGreen, Color.DeepSkyBlue, Color.MediumOrchid, Color.Tomato, Color.Goldenrod };
                int colorIndex = 0;

                foreach (DataRow row in dt.Rows)
                {
                    int id = Convert.ToInt32(row["ProductId"]);
                    string name = row["Name"].ToString() ?? "";
                    decimal price = Convert.ToDecimal(row["Price"]);
                    string imagePath = row["ImagePath"].ToString() ?? "";

                    Panel pnl = new Panel();
                    pnl.Size = new Size(180, 180);
                    pnl.Margin = new Padding(10);
                    pnl.BackColor = Color.White;
                    pnl.BorderStyle = BorderStyle.FixedSingle;

                    Control visualControl;

                    bool imageLoaded = false;
                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imagePath);
                        if (System.IO.File.Exists(fullPath))
                        {
                            try
                            {
                                PictureBox pic = new PictureBox();
                                using (var fs = new System.IO.FileStream(fullPath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                                {
                                    pic.Image = Image.FromStream(fs);
                                }
                                pic.SizeMode = PictureBoxSizeMode.Zoom;
                                pic.Dock = DockStyle.Fill;
                                pic.Cursor = Cursors.Hand;
                                pic.BackColor = Color.White;
                                visualControl = pic;
                                imageLoaded = true;
                            }
                            catch { visualControl = new Label(); }
                        }
                        else
                        {
                            visualControl = new Label();
                        }
                    }
                    else
                    {
                        visualControl = new Label();
                    }

                    if (!imageLoaded)
                    {
                        Label lblIcon = (Label)visualControl;
                        lblIcon.Text = name.Length > 0 ? name.Substring(0, 1) : "P";
                        lblIcon.Font = new Font("Segoe UI", 48F, FontStyle.Bold);
                        lblIcon.ForeColor = Color.White;
                        lblIcon.BackColor = colors[colorIndex % colors.Length];
                        lblIcon.TextAlign = ContentAlignment.MiddleCenter;
                        lblIcon.Dock = DockStyle.Fill;
                        lblIcon.Cursor = Cursors.Hand;
                    }

                    Label lblName = new Label();
                    lblName.Text = name;
                    lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    lblName.Dock = DockStyle.Bottom;
                    lblName.Height = 40;
                    lblName.TextAlign = ContentAlignment.MiddleCenter;
                    lblName.Cursor = Cursors.Hand;

                    Label lblPrice = new Label();
                    lblPrice.Text = $"₹ {price:F2}";
                    lblPrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                    lblPrice.ForeColor = Color.White;
                    lblPrice.BackColor = Color.FromArgb(50, 50, 50);
                    lblPrice.Dock = DockStyle.Bottom;
                    lblPrice.Height = 30;
                    lblPrice.TextAlign = ContentAlignment.MiddleCenter;
                    lblPrice.Cursor = Cursors.Hand;

                    // Click event to add to cart
                    EventHandler clickEvent = (s, e) => AddToCart(id, name, price);
                    pnl.Click += clickEvent;
                    visualControl.Click += clickEvent;
                    lblName.Click += clickEvent;
                    lblPrice.Click += clickEvent;

                    pnl.Controls.Add(visualControl);
                    pnl.Controls.Add(lblName);
                    pnl.Controls.Add(lblPrice);
                    
                    flowProducts.Controls.Add(pnl);
                    colorIndex++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void AddToCart(int productId, string name, decimal price)
        {
            bool exists = false;
            foreach (DataRow row in cartTable.Rows)
            {
                if (Convert.ToInt32(row["ProductId"]) == productId)
                {
                    row["Qty"] = Convert.ToInt32(row["Qty"]) + 1;
                    row["Price"] = Convert.ToDecimal(row["Qty"]) * price; // Subtotal
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                cartTable.Rows.Add(productId, name, 1, price);
            }
            UpdateTotal();
        }

        private void DgvCart_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                DataRowView drv = (DataRowView)dgvCart.Rows[e.RowIndex].DataBoundItem;
                DataRow row = drv.Row;
                int productId = Convert.ToInt32(row["ProductId"]);
                decimal unitPrice = 0;
                
                // Get unit price from DB
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT Price FROM Products WHERE ProductId = " + productId);
                if (dt.Rows.Count > 0)
                {
                    unitPrice = Convert.ToDecimal(dt.Rows[0]["Price"]);
                }

                string columnName = dgvCart.Columns[e.ColumnIndex].Name;

                if (columnName == "+")
                {
                    row["Qty"] = Convert.ToInt32(row["Qty"]) + 1;
                    row["Price"] = Convert.ToDecimal(row["Qty"]) * unitPrice;
                }
                else if (columnName == "-")
                {
                    int qty = Convert.ToInt32(row["Qty"]);
                    if (qty > 1)
                    {
                        row["Qty"] = qty - 1;
                        row["Price"] = Convert.ToDecimal(row["Qty"]) * unitPrice;
                    }
                    else
                    {
                        cartTable.Rows.Remove(row);
                    }
                }
                else if (columnName == "X")
                {
                    cartTable.Rows.Remove(row);
                }
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            grandTotal = 0;
            foreach (DataRow row in cartTable.Rows)
            {
                grandTotal += Convert.ToDecimal(row["Price"]);
            }
            btnPay.Text = $"Pay ₹ {grandTotal:F2}";
        }

        private void BtnPay_Click(object? sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    string insertSale = "INSERT INTO Sales (UserId, TotalAmount, FinalAmount) OUTPUT INSERTED.SaleId VALUES (@UserId, @Total, @Final)";
                    SqlCommand cmd = new SqlCommand(insertSale, conn, trans);
                    cmd.Parameters.AddWithValue("@UserId", Session.UserId);
                    cmd.Parameters.AddWithValue("@Total", grandTotal);
                    cmd.Parameters.AddWithValue("@Final", grandTotal);
                    
                    int saleId = (int)cmd.ExecuteScalar();

                    foreach (DataRow row in cartTable.Rows)
                    {
                        int productId = Convert.ToInt32(row["ProductId"]);
                        int qty = Convert.ToInt32(row["Qty"]);
                        decimal subTotal = Convert.ToDecimal(row["Price"]);
                        decimal unitPrice = subTotal / qty;

                        string detailQuery = "INSERT INTO SalesDetails (SaleId, ProductId, Quantity, UnitPrice, SubTotal) VALUES (@SaleId, @ProductId, @Qty, @Price, @SubTotal)";
                        SqlCommand cmdDetail = new SqlCommand(detailQuery, conn, trans);
                        cmdDetail.Parameters.AddWithValue("@SaleId", saleId);
                        cmdDetail.Parameters.AddWithValue("@ProductId", productId);
                        cmdDetail.Parameters.AddWithValue("@Qty", qty);
                        cmdDetail.Parameters.AddWithValue("@Price", unitPrice);
                        cmdDetail.Parameters.AddWithValue("@SubTotal", subTotal);
                        cmdDetail.ExecuteNonQuery();
                    }

                    trans.Commit();
                    MessageBox.Show("Transaction completed successfully!");
                    cartTable.Rows.Clear();
                    UpdateTotal();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Transaction failed: " + ex.Message);
                }
            }
        }
    }
}
