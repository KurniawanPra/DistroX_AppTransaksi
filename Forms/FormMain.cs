using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DistroXDesktop.Forms;

namespace DistroXDesktop.Forms
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            lblRole.Text = "Role  : "+Session.Session.Role.ToString();
            lblPrimary.Text = "Dashboard "+Session.Session.Role.ToString();
            if (Session.Session.Role == "Kasir")
            {
                menuLaporan.Enabled = false;
                menuKategori.Enabled = false;
                menuProduk.Enabled = false; 
            }
            LoadForm(new FormDashboard());
        }

        private void LoadForm(Form f)
        {
            main.Controls.Clear();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            main.Controls.Add(f);
            f.Show();
        }

        private void menuLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Dispose();
            FormLogin formLogin = new FormLogin();
            formLogin.ShowDialog();
        }

        private void menuKategori_Click(object sender, EventArgs e)
        {
            //this.Hide();

            //FormKategori frm = new FormKategori();
            //frm.ShowDialog();

            //this.Show();
            LoadForm(new FormKategori());
        }

        private void menuProduk_Click(object sender, EventArgs e)
        {
            //this.Hide();

            //FormProduk frm = new FormProduk();
            //frm.ShowDialog();

            //this.Show();
            LoadForm(new FormProduk());
        }

        private void menuTransaksi_Click(object sender, EventArgs e)
        {
            //this.Hide();

            //FormTransaction frm = new FormTransaction();
            //frm.ShowDialog();

            //this.Show();
            LoadForm(new FormTransaction());
        }

        private void menuLaporan_Click(object sender, EventArgs e)
        {
            //this.Hide();
            //FormReport frm = new FormReport();
            //frm.ShowDialog();
            //this.Show();
            LoadForm(new FormReport());
        }


        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadForm(new FormDashboard());
        }
    }
}
