using DistroXDesktop.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DistroXDesktop.Forms
{
    public partial class FormTransaction : Form
    {
        DataTable cartTable = new DataTable();
        public FormTransaction()
        {
            InitializeComponent();
        }
        private void FormTransaction_Load(object sender, EventArgs e)
        {
            dgvProduct.AllowUserToAddRows = false;
            dgvCart.AllowUserToAddRows = false;

            LoadProduct();
            InitCartTable();
        }

        private void LoadProduct()
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string sql = @"
                    SELECT Id, Name, Price, Stock
                    FROM Products
                    WHERE Stock > 0
                    ORDER BY Name";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProduct.DataSource = dt;
            }
        }

        private decimal CalculateTotal()
        {
            decimal totalAmount = 0;
            foreach (DataRow dr in cartTable.Rows)
            {
                totalAmount += (decimal)dr["Subtotal"];
            }
            return totalAmount;
        }

        private int insertTransaction(SqlConnection conn, SqlTransaction trx, decimal totalAmount)
        {
            string sqlTrx = @"
                        INSERT INTO Transactions (TransactionDate, TotalAmount)
                        OUTPUT INSERTED.Id
                        VALUES (GETDATE(), @total)";

            SqlCommand cmd = new SqlCommand(sqlTrx, conn, trx);
            cmd.Parameters.AddWithValue("@total", totalAmount);
            return (int)cmd.ExecuteScalar();
        }

        private void insertDetailTransaction(SqlConnection conn, SqlTransaction trx, int transactionId)
        {
            foreach (DataRow row in cartTable.Rows)
            {
                string sqlDetail = @"
                            INSERT INTO TransactionDetails
                            (TransactionId, ProductId, Quantity, Subtotal)
                            VALUES (@trxId, @productId, @qty, @subtotal)";

                SqlCommand cmdDetail = new SqlCommand(sqlDetail, conn, trx);
                cmdDetail.Parameters.AddWithValue("@trxId", transactionId);
                cmdDetail.Parameters.AddWithValue("@productId", row["ProductId"]);
                cmdDetail.Parameters.AddWithValue("@qty", row["Qty"]);
                cmdDetail.Parameters.AddWithValue("@subtotal", row["Subtotal"]);
                cmdDetail.ExecuteNonQuery();
                UpdateStok(conn, trx, (int)row["ProductId"], (int)row["Qty"]);
            }

        }
        private void InitCartTable()
        {
            cartTable.Columns.Add("ProductId", typeof(int));
            cartTable.Columns.Add("Name", typeof(string));
            cartTable.Columns.Add("Price", typeof(decimal));
            cartTable.Columns.Add("Qty", typeof(int));
            cartTable.Columns.Add("Subtotal", typeof(decimal));

            dgvCart.DataSource = cartTable;
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow == null) return;
            DataGridViewRow rowCurrent = dgvProduct.CurrentRow;

            int productId = Convert.ToInt32(rowCurrent.Cells["Id"].Value);
            string name = rowCurrent.Cells["Name"].Value.ToString();
            decimal price = Convert.ToDecimal(rowCurrent.Cells["Price"].Value);
            int stock = Convert.ToInt32(rowCurrent.Cells["Stock"].Value);
            int qty = Convert.ToInt32(numQty.Value);

            if (qty <= 0)
            {
                MessageBox.Show("Jumlah harus lebih dari 0");
                return;
            }

            if (qty > stock)
            {
                MessageBox.Show("Stok tidak mencukupi");
                return;
            }

            // Cek sudah ada di keranjang
            foreach (DataRow row in cartTable.Rows)
            {
                if ((int)row["ProductId"] == productId)
                {
                    if ((int)row["Qty"] + qty > stock)
                    {
                        MessageBox.Show("Total qty melebihi stok");
                        return;
                    }

                    row["Qty"] = (int)row["Qty"] + qty;
                    row["Subtotal"] = (int)row["Qty"] * price;
                    UpdateTotal();
                    return;
                }
            }

            // Tambah baru
            cartTable.Rows.Add(productId, name, price, qty, price * qty);
            UpdateTotal();
        }

        private void UpdateStok(SqlConnection conn, SqlTransaction trx, int ProductId, int Qty)
        {

            string sqlUpdateStock = @"
                            UPDATE Products
                            SET Stock = Stock - @qty
                            WHERE Id = @productId";

            SqlCommand cmdStock = new SqlCommand(sqlUpdateStock, conn, trx);
            cmdStock.Parameters.AddWithValue("@qty", Qty);
            cmdStock.Parameters.AddWithValue("@productId", ProductId);
            cmdStock.ExecuteNonQuery();
        }
        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in cartTable.Rows)
            {
                total += (decimal)row["Subtotal"];
            }

            lblTotal.Text = "Total: Rp " + total.ToString("N0");
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null) return;

            int index = dgvCart.CurrentRow.Index;
            DataRow row = cartTable.Rows[index];

            int currentQty = (int)row["Qty"];
            int removeQty = (int)numQty.Value;
            decimal price = (decimal)row["Price"];

            if (removeQty <= 0)
            {
                MessageBox.Show("Jumlah harus lebih dari 0");
                return;
            }

            if (currentQty > removeQty)
            {
                int newQty = currentQty - removeQty;
                row["Qty"] = newQty;
                row["Subtotal"] = newQty * price;
            }
            else
            {
                cartTable.Rows.RemoveAt(index);
            }

            UpdateTotal();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong");
                return;
            }

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction trx = conn.BeginTransaction();

                try
                {
                    // Hitung total
                    decimal totalAmount = CalculateTotal();

                    //insert Transaction
                    int transactionId = insertTransaction(conn, trx, totalAmount);

                    // Insert detail + update stok
                    insertDetailTransaction(conn, trx, transactionId);

                    trx.Commit();
                    MessageBox.Show("Transaksi berhasil disimpan");

                    cartTable.Clear();
                    UpdateTotal();
                    LoadProduct();
                }
                catch (Exception ex)
                {
                    trx.Rollback();
                    MessageBox.Show("Transaksi gagal\n" + ex.Message);
                }
            }
        }

    }
}
