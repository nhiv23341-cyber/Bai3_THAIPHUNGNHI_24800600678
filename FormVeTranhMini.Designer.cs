namespace Bai3_THAIPHUNGNHI_24800600678
{
    partial class FormVeTranhMini
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox pbVe;
        private System.Windows.Forms.Button btnMau, btnXoa;
        private System.Windows.Forms.Label lblHuongDan;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container(); this.pbVe = new System.Windows.Forms.PictureBox(); this.btnMau = new System.Windows.Forms.Button(); this.btnXoa = new System.Windows.Forms.Button(); this.lblHuongDan = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbVe)).BeginInit(); this.SuspendLayout();
            this.btnMau.BackColor = System.Drawing.Color.Black; this.btnMau.ForeColor = System.Drawing.Color.White; this.btnMau.Location = new System.Drawing.Point(25, 20); this.btnMau.Size = new System.Drawing.Size(120, 35); this.btnMau.Text = "Chọn màu"; this.btnMau.Click += new System.EventHandler(this.btnMau_Click);
            this.btnXoa.Location = new System.Drawing.Point(160, 20); this.btnXoa.Size = new System.Drawing.Size(120, 35); this.btnXoa.Text = "Xóa tranh"; this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.lblHuongDan.AutoSize = true; this.lblHuongDan.Location = new System.Drawing.Point(310, 30); this.lblHuongDan.Text = "Giữ chuột trái và kéo để vẽ";
            this.pbVe.BackColor = System.Drawing.Color.White; this.pbVe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.pbVe.Location = new System.Drawing.Point(25, 75); this.pbVe.Size = new System.Drawing.Size(760, 430); this.pbVe.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbVe_MouseDown); this.pbVe.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pbVe_MouseMove); this.pbVe.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbVe_MouseUp);
            this.ClientSize = new System.Drawing.Size(820, 530); this.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnMau, this.btnXoa, this.lblHuongDan, this.pbVe }); this.Name = "FormVeTranhMini"; this.Text = "Vẽ tranh mini";
            ((System.ComponentModel.ISupportInitialize)(this.pbVe)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
