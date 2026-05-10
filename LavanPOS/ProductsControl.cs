using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace LavanPOS
{
    public class ProductsControl : UserControl
    {
        private DataGridView dgvProducts = null!;
        private TextBox txtName = null!, txtBarcode = null!, txtPrice = null!, txtSearch = null!;
        private Label lblName = null!, lblBarcode = null!, lblPrice = null!, lblSearch = null!, lblImage = null!;
        private Button btnAdd = null!, btnUpdate = null!, btnDelete = null!, btnClear = null!, btnBrowseImage = null!, btnExportPdf = null!;
        private PictureBox picProduct = null!;
        private int selectedProductId = 0;
        private string currentImagePath = "";

        public ProductsControl()
        {
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            InitializeComponent();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.dgvProducts = new DataGridView();
            this.txtName = new TextBox();
            this.txtBarcode = new TextBox();
            this.txtPrice = new TextBox();
            this.txtSearch = new TextBox();
            this.lblName = new Label();
            this.lblBarcode = new Label();
            this.lblPrice = new Label();
            this.lblSearch = new Label();
            this.lblImage = new Label();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.btnBrowseImage = new Button();
            this.btnExportPdf = new Button();
            this.picProduct = new PictureBox();
            
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).BeginInit();
            this.SuspendLayout();

            Font labelFont = new Font("Segoe UI", 12F, FontStyle.Bold);
            Font inputFont = new Font("Segoe UI", 12F);

            // Labels & TextBoxes
            this.lblName.Text = "Name:";
            this.lblName.AutoSize = true;
            this.lblName.Font = labelFont;
            this.lblName.Location = new Point(30, 30);
            
            this.txtName.Location = new Point(150, 28);
            this.txtName.Size = new Size(300, 30);
            this.txtName.Font = inputFont;

            this.lblBarcode.Text = "Barcode:";
            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Font = labelFont;
            this.lblBarcode.Location = new Point(30, 80);
            
            this.txtBarcode.Location = new Point(150, 78);
            this.txtBarcode.Size = new Size(300, 30);
            this.txtBarcode.Font = inputFont;

            this.lblPrice.Text = "Price:";
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = labelFont;
            this.lblPrice.Location = new Point(30, 130);
            
            this.txtPrice.Location = new Point(150, 128);
            this.txtPrice.Size = new Size(300, 30);
            this.txtPrice.Font = inputFont;

            this.lblImage.Text = "Image:";
            this.lblImage.AutoSize = true;
            this.lblImage.Font = labelFont;
            this.lblImage.Location = new Point(30, 180);
            
            this.picProduct.Location = new Point(150, 180);
            this.picProduct.Size = new Size(150, 150);
            this.picProduct.BorderStyle = BorderStyle.FixedSingle;
            this.picProduct.SizeMode = PictureBoxSizeMode.Zoom;
            this.picProduct.BackColor = Color.White;

            this.btnBrowseImage.Text = "Browse...";
            this.btnBrowseImage.Font = new Font("Segoe UI", 10F);
            this.btnBrowseImage.Location = new Point(320, 180);
            this.btnBrowseImage.Size = new Size(130, 40);
            this.btnBrowseImage.Click += BtnBrowseImage_Click;

            // Buttons
            Font btnFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnAdd.Text = "Add";
            this.btnAdd.Font = btnFont;
            this.btnAdd.Location = new Point(30, 350);
            this.btnAdd.Size = new Size(90, 40);
            this.btnAdd.Click += BtnAdd_Click;

            this.btnUpdate.Text = "Update";
            this.btnUpdate.Font = btnFont;
            this.btnUpdate.Location = new Point(130, 350);
            this.btnUpdate.Size = new Size(90, 40);
            this.btnUpdate.Click += BtnUpdate_Click;

            this.btnDelete.Text = "Delete";
            this.btnDelete.Font = btnFont;
            this.btnDelete.Location = new Point(230, 350);
            this.btnDelete.Size = new Size(90, 40);
            this.btnDelete.Click += BtnDelete_Click;

            this.btnClear.Text = "Clear";
            this.btnClear.Font = btnFont;
            this.btnClear.Location = new Point(330, 350);
            this.btnClear.Size = new Size(90, 40);
            this.btnClear.Click += BtnClear_Click;

            this.btnExportPdf.Text = "Export PDF";
            this.btnExportPdf.Font = btnFont;
            this.btnExportPdf.Location = new Point(30, 410);
            this.btnExportPdf.Size = new Size(190, 40);
            this.btnExportPdf.BackColor = Color.LightCoral;
            this.btnExportPdf.ForeColor = Color.White;
            this.btnExportPdf.FlatStyle = FlatStyle.Flat;
            this.btnExportPdf.Click += BtnExportPdf_Click;

            // Search functionality
            this.lblSearch.Text = "Search:";
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = labelFont;
            this.lblSearch.Location = new Point(480, 30);
            
            this.txtSearch.Location = new Point(560, 28);
            this.txtSearch.Size = new Size(300, 30);
            this.txtSearch.Font = inputFont;
            this.txtSearch.TextChanged += TxtSearch_TextChanged;

            // DataGridView
            this.dgvProducts.Location = new Point(480, 80);
            this.dgvProducts.Size = new Size(500, 500);
            this.dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.CellClick += DgvProducts_CellClick;

            // Form
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblBarcode);
            this.Controls.Add(this.txtBarcode);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblImage);
            this.Controls.Add(this.picProduct);
            this.Controls.Add(this.btnBrowseImage);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExportPdf);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dgvProducts);
            this.Size = new Size(1000, 600);

            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadProducts(string search = "")
        {
            string query = "SELECT ProductId, Name, Barcode, Price, ImagePath FROM Products ";
            if (!string.IsNullOrEmpty(search))
            {
                query += "WHERE Name LIKE @Search OR Barcode LIKE @Search";
            }
            
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Search", "%" + search + "%")
            };

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query, string.IsNullOrEmpty(search) ? null : parameters);
                dgvProducts.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnBrowseImage_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(ofd.FileName);
                    string newFileName = Guid.NewGuid().ToString() + ext;
                    string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                    
                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }
                    
                    string destPath = Path.Combine(imagesFolder, newFileName);
                    File.Copy(ofd.FileName, destPath, true);
                    currentImagePath = newFileName;
                    
                    try 
                    {
                        using (var fs = new FileStream(destPath, FileMode.Open, FileAccess.Read))
                        {
                            picProduct.Image = Image.FromStream(fs);
                        }
                    } catch {}
                }
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                string query = "INSERT INTO Products (Name, Barcode, Price, Quantity, ImagePath) VALUES (@Name, @Barcode, @Price, 0, @ImagePath)";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Name", txtName.Text),
                    new SqlParameter("@Barcode", txtBarcode.Text),
                    new SqlParameter("@Price", Convert.ToDecimal(txtPrice.Text)),
                    new SqlParameter("@ImagePath", string.IsNullOrEmpty(currentImagePath) ? DBNull.Value : (object)currentImagePath)
                };

                try
                {
                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Product added successfully!");
                    ClearFields();
                    LoadProducts();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    {
                        MessageBox.Show("A product with this Barcode already exists. Please use a unique Barcode.", "Duplicate Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedProductId > 0 && ValidateInputs())
            {
                string query = @"
                    BEGIN TRANSACTION;
                    
                    UPDATE Products SET Name=@Name, Barcode=@Barcode, Price=@Price, ImagePath=@ImagePath WHERE ProductId=@Id;
                    
                    UPDATE SalesDetails 
                    SET UnitPrice = @Price, SubTotal = Quantity * @Price
                    WHERE ProductId = @Id;
                    
                    UPDATE Sales
                    SET TotalAmount = ISNULL((SELECT SUM(SubTotal) FROM SalesDetails WHERE SalesDetails.SaleId = Sales.SaleId), 0),
                        FinalAmount = ISNULL((SELECT SUM(SubTotal) FROM SalesDetails WHERE SalesDetails.SaleId = Sales.SaleId), 0) - Discount;
                        
                    COMMIT TRANSACTION;
                ";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Name", txtName.Text),
                    new SqlParameter("@Barcode", txtBarcode.Text),
                    new SqlParameter("@Price", Convert.ToDecimal(txtPrice.Text)),
                    new SqlParameter("@ImagePath", string.IsNullOrEmpty(currentImagePath) ? DBNull.Value : (object)currentImagePath),
                    new SqlParameter("@Id", selectedProductId)
                };

                try
                {
                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Product updated successfully!");
                    ClearFields();
                    LoadProducts();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    {
                        MessageBox.Show("A product with this Barcode already exists. Please use a unique Barcode.", "Duplicate Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a product to update.");
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedProductId > 0)
            {
                if (MessageBox.Show("Are you sure you want to delete this product?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        string query = @"
                            BEGIN TRANSACTION;
                            
                            -- Keep track of affected sales
                            SELECT DISTINCT SaleId INTO #AffectedSales FROM SalesDetails WHERE ProductId = @Id;
                            
                            -- Delete the sales details
                            DELETE FROM SalesDetails WHERE ProductId = @Id;
                            
                            -- Delete the product
                            DELETE FROM Products WHERE ProductId = @Id;
                            
                            -- Update the sales totals
                            UPDATE Sales
                            SET TotalAmount = ISNULL((SELECT SUM(SubTotal) FROM SalesDetails WHERE SalesDetails.SaleId = Sales.SaleId), 0)
                            WHERE SaleId IN (SELECT SaleId FROM #AffectedSales);
                            
                            UPDATE Sales
                            SET FinalAmount = TotalAmount - Discount
                            WHERE SaleId IN (SELECT SaleId FROM #AffectedSales);
                            
                            DROP TABLE #AffectedSales;
                            
                            COMMIT TRANSACTION;
                        ";
                        SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@Id", selectedProductId) };
                        DatabaseHelper.ExecuteNonQuery(query, parameters);
                        MessageBox.Show("Product deleted successfully.");
                        ClearFields();
                        LoadProducts();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 547) // Foreign Key violation
                        {
                            MessageBox.Show("Cannot delete this product because it has already been sold in a transaction. Please update it instead.", "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a product to delete.");
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadProducts(txtSearch.Text);
        }

        private void DgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                selectedProductId = Convert.ToInt32(row.Cells["ProductId"].Value);
                txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
                txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? "";
                txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";
                
                string imgPath = row.Cells["ImagePath"].Value?.ToString() ?? "";
                currentImagePath = imgPath;
                if (!string.IsNullOrEmpty(imgPath))
                {
                    string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imgPath);
                    if (File.Exists(fullPath))
                    {
                        try 
                        {
                            using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                            {
                                picProduct.Image = Image.FromStream(fs);
                            }
                        } 
                        catch { picProduct.Image = null; }
                    }
                    else { picProduct.Image = null; }
                }
                else { picProduct.Image = null; }
            }
        }

        private void ClearFields()
        {
            selectedProductId = 0;
            txtName.Clear();
            txtBarcode.Clear();
            txtPrice.Clear();
            currentImagePath = "";
            picProduct.Image = null;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("Name and Price are required.");
                return false;
            }
            if (!decimal.TryParse(txtPrice.Text, out _))
            {
                MessageBox.Show("Price must be a valid number.");
                return false;
            }
            return true;
        }

        private void BtnExportPdf_Click(object? sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Files|*.pdf";
                sfd.FileName = "Products_Stock_Report.pdf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    GeneratePdf(sfd.FileName);
                }
            }
        }

        private void GeneratePdf(string filePath)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT ProductId, Name, Barcode, Price FROM Products ORDER BY Name");

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, QuestPDF.Infrastructure.Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(12));

                        page.Header().Element(ComposeHeader);
                        page.Content().Element(x => ComposeContent(x, dt));
                        page.Footer().AlignCenter().Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                            x.Span(" of ");
                            x.TotalPages();
                        });
                    });
                })
                .GeneratePdf(filePath);

                MessageBox.Show("PDF Generated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ComposeHeader(QuestPDF.Infrastructure.IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("Velmurugan POS System").FontSize(24).SemiBold().FontColor(Colors.Blue.Darken2);
                    column.Item().Text("Products Stock Report").FontSize(16).FontColor(Colors.Grey.Darken2);
                    column.Item().PaddingTop(5).Text($"Generated on: {DateTime.Now:dd-MMM-yyyy HH:mm}");
                });
            });
        }

        private void ComposeContent(QuestPDF.Infrastructure.IContainer container, DataTable dt)
        {
            container.PaddingVertical(1, QuestPDF.Infrastructure.Unit.Centimetre).Column(column =>
            {
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(50); // ID
                        columns.RelativeColumn(3);  // Name
                        columns.RelativeColumn(2);  // Barcode
                        columns.RelativeColumn(2);  // Price
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(HeaderCellStyle).Text("ID").SemiBold();
                        header.Cell().Element(HeaderCellStyle).Text("Product Name").SemiBold();
                        header.Cell().Element(HeaderCellStyle).Text("Barcode").SemiBold();
                        header.Cell().Element(HeaderCellStyle).AlignRight().Text("Price (₹)").SemiBold();
                    });

                    foreach (DataRow row in dt.Rows)
                    {
                        table.Cell().Element(ContentCellStyle).Text(row["ProductId"].ToString());
                        table.Cell().Element(ContentCellStyle).Text(row["Name"].ToString());
                        table.Cell().Element(ContentCellStyle).Text(row["Barcode"].ToString());
                        table.Cell().Element(ContentCellStyle).AlignRight().Text($"{Convert.ToDecimal(row["Price"]):F2}");
                    }
                });
            });
        }

        static QuestPDF.Infrastructure.IContainer HeaderCellStyle(QuestPDF.Infrastructure.IContainer container)
        {
            return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
        }

        static QuestPDF.Infrastructure.IContainer ContentCellStyle(QuestPDF.Infrastructure.IContainer container)
        {
            return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
        }
    }
}
