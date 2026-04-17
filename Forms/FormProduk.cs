using DistroXDesktop.Database;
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
using System.Xml.Linq;

namespace DistroXDesktop.Forms
{
    public partial class FormProduk : Form
    {
        int selectedId = 0;
        public FormProduk()
        {
            InitializeComponent();
        }

        private void LoadCategory()
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string sql = "SELECT Id, Name FROM Categories ORDER BY Name";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbKategori.DataSource = dt;
                cmbKategori.DisplayMember = "Name";
                cmbKategori.ValueMember = "Id";
                cmbKategori.SelectedIndex = -1;
            }
        }

        private void LoadProduct()
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT 
                            P.Id,
                            P.Name,
                            P.Price,
                            P.Stock,
                            P.CategoryId,
                            C.Name AS Category
                        FROM Products P
                        INNER JOIN Categories C ON P.CategoryId = C.Id
                        ORDER BY P.Name";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvProduk.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat produk\n" + ex.Message);
            }
        }

        private bool IsValidInput()
        {
            if (txtNama.Text.Trim() == "")
            {
                MessageBox.Show("Nama produk wajib diisi");
                return false;
            }
            if (numHarga.Value <= 0)
            {
                MessageBox.Show("Harga harus lebih dari 0");
                return false;
            }
            if (numStok.Value < 0)
            {
                MessageBox.Show("Stok tidak boleh negatif");
                return false;
            }
            if (cmbKategori.SelectedIndex < 0)
            {
                MessageBox.Show("Pilih kategori");
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            txtNama.Clear();
            numHarga.Value = 0;
            numStok.Value = 0;
            cmbKategori.SelectedIndex = -1;
            selectedId = 0;
        }

        private void FormProduk_Load(object sender, EventArgs e)
        {
            dgvProduk.AllowUserToAddRows = false;
            dgvProduk.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProduk.MultiSelect = false;
            LoadCategory();
            LoadProduct();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvProduk_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvProduk.Rows[e.RowIndex].IsNewRow) return;

            var row = dgvProduk.Rows[e.RowIndex];

            if (row.Cells["Id"].Value == DBNull.Value) return;

            selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtNama.Text = row.Cells["Name"].Value.ToString();
            numHarga.Value = Convert.ToDecimal(row.Cells["Price"].Value);
            numStok.Value = Convert.ToInt32(row.Cells["Stock"].Value);
            cmbKategori.SelectedValue = Convert.ToInt32(row.Cells["CategoryId"].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsValidInput()) return;

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        INSERT INTO Products (Name, Price, Stock, CategoryId)
                        VALUES (@name, @price, @stock, @categoryId)";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", txtNama.Text);
                    cmd.Parameters.AddWithValue("@price", numHarga.Value);
                    cmd.Parameters.AddWithValue("@stock", numStok.Value);
                    cmd.Parameters.AddWithValue("@categoryId", cmbKategori.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Produk berhasil ditambahkan");
                LoadProduct();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambah produk\n" + ex.Message);
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Pilih produk yang akan diubah");
                return;
            }
            if (!IsValidInput()) return;

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        UPDATE Products
                        SET Name=@name, Price=@price, Stock=@stock, CategoryId=@categoryId
                        WHERE Id=@id";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@price", numHarga.Value);
                    cmd.Parameters.AddWithValue("@stock", numStok.Value);
                    cmd.Parameters.AddWithValue("@categoryId", cmbKategori.SelectedValue);
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Produk berhasil diupdate");
                LoadProduct();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengupdate produk\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Pilih produk yang akan dihapus");
                return;
            }

            var confirm = MessageBox.Show(
                "Yakin ingin menghapus produk ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo
            );

            if (confirm == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = "DELETE FROM Products WHERE Id=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Produk berhasil dihapus");
                LoadProduct();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menghapus produk.\n" +
                    "Pastikan produk tidak pernah digunakan transaksi.\n\n" +
                    ex.Message
                );
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                LoadProduct();
            }
            string q = @"SELECT p.Id, p.Name, p.Price, p.Stock, p.CategoryId, c.Name AS Category FROM Products p JOIN Categories c ON p.CategoryId = c.Id  WHERE p.Name LIKE @search ORDER BY p.Name";
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(q,conn);
                da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProduk.DataSource = dt;
            }
        }
    }
}
