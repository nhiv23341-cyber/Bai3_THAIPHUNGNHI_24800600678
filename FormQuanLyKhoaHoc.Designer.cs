namespace Bai3_THAIPHUNGNHI_24800600678
{
    partial class FormQuanLyKhoaHoc
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTieuDe, lblMa, lblTen, lblTinChi;
        private System.Windows.Forms.TextBox txtMaKhoaHoc, txtTenKhoaHoc;
        private System.Windows.Forms.NumericUpDown nudSoTinChi;
        private System.Windows.Forms.Button btnThem, btnLamMoi;
        private System.Windows.Forms.DataGridView dgvKhoaHoc;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTieuDe = new System.Windows.Forms.Label(); this.lblMa = new System.Windows.Forms.Label(); this.lblTen = new System.Windows.Forms.Label(); this.lblTinChi = new System.Windows.Forms.Label();
            this.txtMaKhoaHoc = new System.Windows.Forms.TextBox(); this.txtTenKhoaHoc = new System.Windows.Forms.TextBox(); this.nudSoTinChi = new System.Windows.Forms.NumericUpDown();
            this.btnThem = new System.Windows.Forms.Button(); this.btnLamMoi = new System.Windows.Forms.Button(); this.dgvKhoaHoc = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoTinChi)).BeginInit(); ((System.ComponentModel.ISupportInitialize)(this.dgvKhoaHoc)).BeginInit(); this.SuspendLayout();
            this.lblTieuDe.AutoSize = true; this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold); this.lblTieuDe.ForeColor = System.Drawing.Color.RoyalBlue; this.lblTieuDe.Location = new System.Drawing.Point(25, 20); this.lblTieuDe.Text = "QUẢN LÝ KHÓA HỌC";
            this.lblMa.AutoSize = true; this.lblMa.Location = new System.Drawing.Point(30, 80); this.lblMa.Text = "Mã khóa học:";
            this.txtMaKhoaHoc.Location = new System.Drawing.Point(145, 76); this.txtMaKhoaHoc.Size = new System.Drawing.Size(240, 23);
            this.lblTen.AutoSize = true; this.lblTen.Location = new System.Drawing.Point(30, 122); this.lblTen.Text = "Tên khóa học:";
            this.txtTenKhoaHoc.Location = new System.Drawing.Point(145, 118); this.txtTenKhoaHoc.Size = new System.Drawing.Size(340, 23);
            this.lblTinChi.AutoSize = true; this.lblTinChi.Location = new System.Drawing.Point(30, 164); this.lblTinChi.Text = "Số tín chỉ:";
            this.nudSoTinChi.Location = new System.Drawing.Point(145, 160); this.nudSoTinChi.Minimum = 1; this.nudSoTinChi.Maximum = 10; this.nudSoTinChi.Value = 3;
            this.btnThem.BackColor = System.Drawing.Color.SeaGreen; this.btnThem.ForeColor = System.Drawing.Color.White; this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnThem.Location = new System.Drawing.Point(530, 76); this.btnThem.Size = new System.Drawing.Size(110, 35); this.btnThem.Text = "+ Thêm"; this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnLamMoi.Location = new System.Drawing.Point(650, 76); this.btnLamMoi.Size = new System.Drawing.Size(110, 35); this.btnLamMoi.Text = "Làm mới"; this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.dgvKhoaHoc.AllowUserToAddRows = false; this.dgvKhoaHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; this.dgvKhoaHoc.BackgroundColor = System.Drawing.Color.White; this.dgvKhoaHoc.Location = new System.Drawing.Point(30, 220); this.dgvKhoaHoc.Size = new System.Drawing.Size(730, 300);
            this.dgvKhoaHoc.Columns.Add("MaKH", "Mã khóa học"); this.dgvKhoaHoc.Columns.Add("TenKH", "Tên khóa học"); this.dgvKhoaHoc.Columns.Add("TinChi", "Số tín chỉ");
            this.ClientSize = new System.Drawing.Size(800, 560); this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTieuDe, this.lblMa, this.txtMaKhoaHoc, this.lblTen, this.txtTenKhoaHoc, this.lblTinChi, this.nudSoTinChi, this.btnThem, this.btnLamMoi, this.dgvKhoaHoc });
            this.Name = "FormQuanLyKhoaHoc"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Quản lý khóa học";
            ((System.ComponentModel.ISupportInitialize)(this.nudSoTinChi)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.dgvKhoaHoc)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
