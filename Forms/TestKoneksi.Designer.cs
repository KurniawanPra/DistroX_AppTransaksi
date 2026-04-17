namespace DistroXDesktop.Forms
{
    partial class TestKoneksi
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
            this.btnTester = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnTester
            // 
            this.btnTester.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnTester.Font = new System.Drawing.Font("Arial Narrow", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTester.ForeColor = System.Drawing.Color.White;
            this.btnTester.Location = new System.Drawing.Point(188, 124);
            this.btnTester.Name = "btnTester";
            this.btnTester.Size = new System.Drawing.Size(255, 106);
            this.btnTester.TabIndex = 0;
            this.btnTester.Text = "Test";
            this.btnTester.UseVisualStyleBackColor = false;
            this.btnTester.Click += new System.EventHandler(this.btnTester_Click);
            // 
            // TestKoneksi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(632, 356);
            this.Controls.Add(this.btnTester);
            this.Name = "TestKoneksi";
            this.Text = "Test Koneksi";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnTester;
    }
}