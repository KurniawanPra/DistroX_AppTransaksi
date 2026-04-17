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
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
        }
        private void LoadChart(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Belum ada data transaksi");
                return;
            }

            chartLaporan.Series.Clear();

            Series s = new Series("Penjualan");
            s.ChartType = SeriesChartType.Pie;
            s.IsValueShownAsLabel = true;

            foreach (DataRow row in dt.Rows)
            {
                if (row.IsNull("Category") || row.IsNull("TotalSales"))
                    continue;

                string kategori = row["Category"].ToString();
                decimal total = Convert.ToDecimal(row["TotalSales"]);

                s.Points.AddXY(kategori, total);
            }

            chartLaporan.Series.Add(s);
        }

        private void LoadReport()
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT 
                            C.Name AS Category,
                            SUM(D.Subtotal) AS TotalSales
                        FROM TransactionDetails D
                        INNER JOIN Products P ON D.ProductId = P.Id
                        INNER JOIN Categories C ON P.CategoryId = C.Id
                        GROUP BY C.Name
                        ORDER BY C.Name";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvReport.DataSource = dt;

                    LoadChart(dt);
                 }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat laporan\n" + ex.Message);
            }
        }

        private int GetTotal(string tableName)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();

                string q = $"SELECT COUNT(*) FROM {tableName}";
                SqlCommand cmd = new SqlCommand(q, conn);

                return (int)cmd.ExecuteScalar();
            }
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            LoadReport();
            ttlProduk.Text = GetTotal("Products").ToString();
            ttlKategori.Text = GetTotal("Categories").ToString();
            ttlTransaksi.Text = GetTotal("Transactions").ToString();
        }
    }
}
