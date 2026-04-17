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

namespace DistroXDesktop.Forms
{
    public partial class FormKategori : Form
    {
        int selectedId = 0;
        public FormKategori()
        {
            InitializeComponent();
        }

        public void LoadCategory()
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = "SELECT Id, Name FROM Categories";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvCategory.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal Mengambil data Kategori.\n" + ex.Message,
                    "Error Database",MessageBoxButtons.OK,MessageBoxIcon.Error
                );
            }
        }


        public void ClearForm()
        {
            txtName.Clear();
            txtSearch.Clear();
            selectedId = 0;
        }

        private void FormKategori_Load(object sender, EventArgs e)
        {
            dgvCategory.AllowUserToAddRows = false;
            dgvCategory.MultiSelect = false;
            dgvCategory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            LoadCategory();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Nama Kategori wajib diisi !");
                return;
            }

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = "INSERT INTO Categories (Name) VALUES (@name)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kategori berhasil ditambahkan !");
                LoadCategory();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Menambahkan Category.\n" + ex.Message, "Error Database",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void dgvCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Klik header → abaikan
            if (e.RowIndex < 0)
                return;

            // 2. Grid kosong
            if (dgvCategory.Rows.Count == 0)
                return;

            // 3. Baris kosong (new row)
            if (dgvCategory.Rows[e.RowIndex].IsNewRow)
                return;

            // 4. Cek jumlah kolom
            if (dgvCategory.Columns.Count == 0)
                return;

            // 5. Ambil data 
            var row = dgvCategory.Rows[e.RowIndex];

            if (row.Cells["Id"].Value == null ||
                row.Cells["Id"].Value == DBNull.Value)
                return;

            selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtName.Text = row.Cells["Name"].Value?.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Pilih Kategori yang akan diubah !");
                return;
            }

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = "UPDATE Categories SET Name=@name WHERE Id=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Kategori berhasil diupdate !");
                LoadCategory();
                ClearForm();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Mengubah Kategori.\n" + ex.Message, "Error Database");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Pilih Kategori yang akan dihapus!");
                return;
            }

            var confirm = MessageBox.Show(
                "Yakin ingin Menghapus kategori ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo
             );

            if (confirm == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    string sql = "DELETE FROM Categories WHERE Id=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kategori berhasil dihapus !");
                LoadCategory();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Menghapus Kategori.\n" + "Pastikan Kategori tidak sedang dipakai produk.\n\n" + ex.Message, "Error Database");
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using(SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = $"SELECT Id, Name FROM Categories WHERE Name LIKE @n";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@n", "%" + txtSearch.Text + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvCategory.DataSource = dt;
            }
        }
    }
}
