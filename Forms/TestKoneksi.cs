using DistroXDesktop.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DistroXDesktop.Forms
{
    public partial class TestKoneksi : Form
    {
        public TestKoneksi()
        {
            InitializeComponent();
        }

        private void btnTester_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                try
                {
                    
                } catch ( Exception ex)
                {
                    MessageBox.Show("Koneksi Gagal: " + ex.Message, "Error", MessageBoxButtons.OK , MessageBoxIcon.Error );
                    return;
                }
            }
        }
    }
}
