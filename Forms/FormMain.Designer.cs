namespace DistroXDesktop.Forms
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblRole = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuLaporan = new System.Windows.Forms.Button();
            this.menuTransaksi = new System.Windows.Forms.Button();
            this.menuKategori = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.menuProduk = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblPrimary = new System.Windows.Forms.Label();
            this.main = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblRole.Location = new System.Drawing.Point(8, 381);
            this.lblRole.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(50, 19);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Role  :";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.panel1.Controls.Add(this.panelMain);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.menuLaporan);
            this.panel1.Controls.Add(this.menuTransaksi);
            this.panel1.Controls.Add(this.menuKategori);
            this.panel1.Controls.Add(this.btnDashboard);
            this.panel1.Controls.Add(this.menuProduk);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.lblRole);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(148, 449);
            this.panel1.TabIndex = 2;
            // 
            // panelMain
            // 
            this.panelMain.Location = new System.Drawing.Point(443, 161);
            this.panelMain.Margin = new System.Windows.Forms.Padding(2);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(2664, 1851);
            this.panelMain.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(15, 64);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Selamat Datang...";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DistroXDesktop.Properties.Resources.kasir;
            this.pictureBox1.Location = new System.Drawing.Point(0, 8);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(155, 54);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // menuLaporan
            // 
            this.menuLaporan.BackColor = System.Drawing.Color.Green;
            this.menuLaporan.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.menuLaporan.FlatAppearance.BorderSize = 0;
            this.menuLaporan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.menuLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuLaporan.Font = new System.Drawing.Font("Microsoft Tai Le", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuLaporan.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.menuLaporan.Location = new System.Drawing.Point(6, 261);
            this.menuLaporan.Margin = new System.Windows.Forms.Padding(0);
            this.menuLaporan.Name = "menuLaporan";
            this.menuLaporan.Size = new System.Drawing.Size(132, 31);
            this.menuLaporan.TabIndex = 3;
            this.menuLaporan.Text = "Laporan";
            this.menuLaporan.UseVisualStyleBackColor = false;
            this.menuLaporan.Click += new System.EventHandler(this.menuLaporan_Click);
            // 
            // menuTransaksi
            // 
            this.menuTransaksi.BackColor = System.Drawing.Color.Green;
            this.menuTransaksi.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.menuTransaksi.FlatAppearance.BorderSize = 0;
            this.menuTransaksi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.menuTransaksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuTransaksi.Font = new System.Drawing.Font("Microsoft Tai Le", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuTransaksi.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.menuTransaksi.Location = new System.Drawing.Point(6, 224);
            this.menuTransaksi.Margin = new System.Windows.Forms.Padding(0);
            this.menuTransaksi.Name = "menuTransaksi";
            this.menuTransaksi.Size = new System.Drawing.Size(132, 31);
            this.menuTransaksi.TabIndex = 3;
            this.menuTransaksi.Text = "Transaksi";
            this.menuTransaksi.UseVisualStyleBackColor = false;
            this.menuTransaksi.Click += new System.EventHandler(this.menuTransaksi_Click);
            // 
            // menuKategori
            // 
            this.menuKategori.BackColor = System.Drawing.Color.Green;
            this.menuKategori.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.menuKategori.FlatAppearance.BorderSize = 0;
            this.menuKategori.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.menuKategori.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuKategori.Font = new System.Drawing.Font("Microsoft Tai Le", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuKategori.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.menuKategori.Location = new System.Drawing.Point(6, 186);
            this.menuKategori.Margin = new System.Windows.Forms.Padding(0);
            this.menuKategori.Name = "menuKategori";
            this.menuKategori.Size = new System.Drawing.Size(132, 31);
            this.menuKategori.TabIndex = 3;
            this.menuKategori.Text = "Kategori";
            this.menuKategori.UseVisualStyleBackColor = false;
            this.menuKategori.Click += new System.EventHandler(this.menuKategori_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.Green;
            this.btnDashboard.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Microsoft Tai Le", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnDashboard.Location = new System.Drawing.Point(6, 109);
            this.btnDashboard.Margin = new System.Windows.Forms.Padding(0);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(132, 31);
            this.btnDashboard.TabIndex = 3;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // menuProduk
            // 
            this.menuProduk.BackColor = System.Drawing.Color.Green;
            this.menuProduk.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.menuProduk.FlatAppearance.BorderSize = 0;
            this.menuProduk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.menuProduk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuProduk.Font = new System.Drawing.Font("Microsoft Tai Le", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuProduk.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.menuProduk.Location = new System.Drawing.Point(6, 148);
            this.menuProduk.Margin = new System.Windows.Forms.Padding(0);
            this.menuProduk.Name = "menuProduk";
            this.menuProduk.Size = new System.Drawing.Size(132, 31);
            this.menuProduk.TabIndex = 3;
            this.menuProduk.Text = "Produk";
            this.menuProduk.UseVisualStyleBackColor = false;
            this.menuProduk.Click += new System.EventHandler(this.menuProduk_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Honeydew;
            this.button1.FlatAppearance.BorderSize = 2;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Tai Le", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(6, 405);
            this.button1.Margin = new System.Windows.Forms.Padding(0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(132, 31);
            this.button1.TabIndex = 3;
            this.button1.Text = "Keluar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.menuLogout_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Green;
            this.panel2.Controls.Add(this.lblPrimary);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(148, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(658, 34);
            this.panel2.TabIndex = 3;
            // 
            // lblPrimary
            // 
            this.lblPrimary.AutoSize = true;
            this.lblPrimary.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrimary.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblPrimary.Location = new System.Drawing.Point(10, 6);
            this.lblPrimary.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPrimary.Name = "lblPrimary";
            this.lblPrimary.Size = new System.Drawing.Size(84, 19);
            this.lblPrimary.TabIndex = 1;
            this.lblPrimary.Text = "Dashboard";
            // 
            // main
            // 
            this.main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.main.Location = new System.Drawing.Point(148, 34);
            this.main.Name = "main";
            this.main.Size = new System.Drawing.Size(658, 415);
            this.main.TabIndex = 4;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(806, 449);
            this.Controls.Add(this.main);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormMain";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button menuLaporan;
        private System.Windows.Forms.Button menuTransaksi;
        private System.Windows.Forms.Button menuKategori;
        private System.Windows.Forms.Button menuProduk;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblPrimary;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel main;
        private System.Windows.Forms.Button btnDashboard;
    }
}