using DistroXDesktop.Database;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace DistroXDesktop.Forms
{
    public partial class FormReport : Form
    {
        public FormReport()
        {
            InitializeComponent();
        }
        private void FormReport_Load(object sender, EventArgs e)
        {
            this.reportViewer1.RefreshReport();
            LoadReport();
        }

        private void chartSales_Click(object sender, EventArgs e)
        {

        }

        private void LoadReport()
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT
                            p.Id,
                            p.Name,
                            p.Price,
                            p.Stock,
                            c.Name AS Category
                        FROM Products p
                        JOIN Categories c ON p.CategoryId=c.Id
                        ORDER BY c.Name";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);


                    reportViewer1.LocalReport.ReportPath =
           Application.StartupPath + @"\ReportProduk.rdlc";

                    reportViewer1.LocalReport.DataSources.Clear();

                    ReportDataSource rds = new ReportDataSource("dsProduk", dt);

                    reportViewer1.LocalReport.DataSources.Add(rds);

                    reportViewer1.RefreshReport();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat laporan\n" + ex.Message);
            }
        }
    }
}