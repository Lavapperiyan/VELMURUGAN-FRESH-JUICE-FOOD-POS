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
    public class ReportsControl : UserControl
    {
        private DataGridView dgvReports = null!;
        private ComboBox cbFilter = null!;
        private Label lblFilter = null!, lblTotalSales = null!;
        private Button btnLoad = null!, btnExportPdf = null!;

        public ReportsControl()
        {
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.dgvReports = new DataGridView();
            this.cbFilter = new ComboBox();
            this.lblFilter = new Label();
            this.lblTotalSales = new Label();
            this.btnLoad = new Button();
            this.btnExportPdf = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).BeginInit();
            this.SuspendLayout();

            this.lblFilter.Text = "Select Report Type:";
            this.lblFilter.Location = new Point(20, 20);

            this.cbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbFilter.Items.AddRange(new object[] { "Daily", "Weekly", "Monthly", "All Time", "Item Sales (Daily)", "Item Sales (Monthly)" });
            this.cbFilter.SelectedIndex = 0;
            this.cbFilter.Location = new Point(140, 18);
            this.cbFilter.Size = new Size(150, 25);

            this.btnLoad.Text = "Load Report";
            this.btnLoad.Location = new Point(310, 15);
            this.btnLoad.Size = new Size(100, 30);
            this.btnLoad.Click += BtnLoad_Click;

            this.btnExportPdf.Text = "Export PDF";
            this.btnExportPdf.Location = new Point(420, 15);
            this.btnExportPdf.Size = new Size(100, 30);
            this.btnExportPdf.BackColor = Color.LightCoral;
            this.btnExportPdf.ForeColor = Color.White;
            this.btnExportPdf.FlatStyle = FlatStyle.Flat;
            this.btnExportPdf.Click += BtnExportPdf_Click;

            this.lblTotalSales.Text = "Total Sales: 0.00";
            this.lblTotalSales.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTotalSales.Location = new Point(500, 20);
            this.lblTotalSales.AutoSize = true;
            this.lblTotalSales.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            this.dgvReports.Location = new Point(20, 60);
            this.dgvReports.Size = new Size(740, 350);
            this.dgvReports.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReports.AllowUserToAddRows = false;
            this.dgvReports.ReadOnly = true;

            this.Size = new Size(780, 450);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.cbFilter);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnExportPdf);
            this.Controls.Add(this.lblTotalSales);
            this.Controls.Add(this.dgvReports);

            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        public void RefreshData()
        {
            BtnLoad_Click(null, EventArgs.Empty);
        }

        private void BtnLoad_Click(object? sender, EventArgs e)
        {
            string filter = cbFilter.SelectedItem?.ToString() ?? "Daily";
            string dateCondition = "";
            bool isItemReport = false;

            switch (filter)
            {
                case "Daily":
                    dateCondition = "CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)";
                    break;
                case "Weekly":
                    dateCondition = "SaleDate >= DATEADD(day, -7, GETDATE())";
                    break;
                case "Monthly":
                    dateCondition = "MONTH(SaleDate) = MONTH(GETDATE()) AND YEAR(SaleDate) = YEAR(GETDATE())";
                    break;
                case "All Time":
                    dateCondition = "1 = 1";
                    break;
                case "Item Sales (Daily)":
                    dateCondition = "CAST(s.SaleDate AS DATE) = CAST(GETDATE() AS DATE)";
                    isItemReport = true;
                    break;
                case "Item Sales (Monthly)":
                    dateCondition = "MONTH(s.SaleDate) = MONTH(GETDATE()) AND YEAR(s.SaleDate) = YEAR(GETDATE())";
                    isItemReport = true;
                    break;
            }

            string query;
            if (isItemReport)
            {
                query = $@"
                    SELECT p.Name AS ProductName, SUM(sd.Quantity) AS TotalSold, SUM(sd.SubTotal) AS TotalRevenue
                    FROM SalesDetails sd
                    INNER JOIN Sales s ON sd.SaleId = s.SaleId
                    INNER JOIN Products p ON sd.ProductId = p.ProductId
                    WHERE {dateCondition}
                    GROUP BY p.Name
                    ORDER BY TotalSold DESC";
            }
            else
            {
                query = $@"
                    SELECT s.SaleId, u.Username AS Cashier, s.TotalAmount, s.Discount, s.FinalAmount, s.SaleDate 
                    FROM Sales s
                    INNER JOIN Users u ON s.UserId = u.UserId
                    WHERE {dateCondition}
                    ORDER BY s.SaleDate DESC";
            }

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvReports.DataSource = dt;

                decimal sum = 0;
                string sumColumn = isItemReport ? "TotalRevenue" : "FinalAmount";
                foreach (DataRow row in dt.Rows)
                {
                    sum += Convert.ToDecimal(row[sumColumn]);
                }
                lblTotalSales.Text = $"Total Sales: {sum:F2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnExportPdf_Click(object? sender, EventArgs e)
        {
            if (dgvReports.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Files|*.pdf";
                sfd.FileName = cbFilter.SelectedItem?.ToString()?.Replace(" ", "_") + "_Report.pdf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    GeneratePdf(sfd.FileName, cbFilter.SelectedItem?.ToString() ?? "Report");
                }
            }
        }

        private void GeneratePdf(string filePath, string reportName)
        {
            try
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(1, QuestPDF.Infrastructure.Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(11));

                        page.Header().Element(x => ComposeHeader(x, reportName));
                        page.Content().Element(ComposeContent);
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

        private void ComposeHeader(QuestPDF.Infrastructure.IContainer container, string reportName)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("Velmurugan POS System").FontSize(24).SemiBold().FontColor(Colors.Blue.Darken2);
                    column.Item().Text($"{reportName}").FontSize(16).FontColor(Colors.Grey.Darken2);
                    column.Item().PaddingTop(5).Text($"Generated on: {DateTime.Now:dd-MMM-yyyy HH:mm}");
                });
            });
        }

        private void ComposeContent(QuestPDF.Infrastructure.IContainer container)
        {
            container.PaddingVertical(1, QuestPDF.Infrastructure.Unit.Centimetre).Column(column =>
            {
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        for (int i = 0; i < dgvReports.Columns.Count; i++)
                        {
                            columns.RelativeColumn();
                        }
                    });

                    table.Header(header =>
                    {
                        for (int i = 0; i < dgvReports.Columns.Count; i++)
                        {
                            header.Cell().Element(HeaderCellStyle).Text(dgvReports.Columns[i].HeaderText).SemiBold();
                        }
                    });

                    foreach (DataGridViewRow dgvRow in dgvReports.Rows)
                    {
                        for (int i = 0; i < dgvReports.Columns.Count; i++)
                        {
                            string cellValue = dgvRow.Cells[i].Value?.ToString() ?? "";
                            var cell = table.Cell().Element(ContentCellStyle);
                            
                            string headerText = dgvReports.Columns[i].HeaderText;
                            
                            // Align right if it's a monetary value
                            if (decimal.TryParse(cellValue, out _) && (headerText.Contains("Price") || headerText.Contains("Total") || headerText.Contains("Amount")))
                            {
                                cell.AlignRight().Text(cellValue);
                            }
                            else
                            {
                                cell.Text(cellValue);
                            }
                        }
                    }
                });

                column.Item().PaddingTop(15).AlignRight().Text(lblTotalSales.Text).FontSize(16).SemiBold();
            });
        }

        static QuestPDF.Infrastructure.IContainer HeaderCellStyle(QuestPDF.Infrastructure.IContainer container)
        {
            return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).PaddingHorizontal(5).BorderBottom(1).BorderColor(Colors.Black);
        }

        static QuestPDF.Infrastructure.IContainer ContentCellStyle(QuestPDF.Infrastructure.IContainer container)
        {
            return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5).PaddingHorizontal(5);
        }
    }
}
