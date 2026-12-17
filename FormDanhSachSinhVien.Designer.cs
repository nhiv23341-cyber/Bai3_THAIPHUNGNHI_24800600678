namespace Bai3_THAIPHUNGNHI_24800600678
{
    partial class FormDanhSachSinhVien
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnThem, btnSua, btnXoa;
        private System.Windows.Forms.DataGridView dgvDanhSach;
        private System.Windows.Forms.Label lblTong;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container(); this.btnThem = new System.Windows.Forms.Button(); this.btnSua = new System.Windows.Forms.Button(); this.btnXoa = new System.Windows.Forms.Button(); this.dgvDanhSach = new System.Windows.Forms.DataGridView(); this.lblTong = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).BeginInit(); this.SuspendLayout();
            this.btnThem.BackColor = System.Drawing.Color.SeaGreen; this.btnThem.ForeColor = System.Drawing.Color.White; this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnThem.Location = new System.Drawing.Point(25, 25); this.btnThem.Size = new System.Drawing.Size(125, 40); this.btnThem.Text = "+ Thêm mới"; this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnSua.BackColor = System.Drawing.Color.RoyalBlue; this.btnSua.ForeColor = System.Drawing.Color.White; this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnSua.Location = new System.Drawing.Point(165, 25); this.btnSua.Size = new System.Drawing.Size(110, 40); this.btnSua.Text = "Sửa"; this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.BackColor = System.Drawing.Color.Crimson; this.btnXoa.ForeColor = System.Drawing.Color.White; this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnXoa.Location = new System.Drawing.Point(290, 25); this.btnXoa.Size = new System.Drawing.Size(110, 40); this.btnXoa.Text = "Xóa"; this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.dgvDanhSach.AllowUserToAddRows = false; this.dgvDanhSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; this.dgvDanhSach.BackgroundColor = System.Drawing.Color.White; this.dgvDanhSach.Location = new System.Drawing.Point(25, 90); this.dgvDanhSach.Size = new System.Drawing.Size(900, 390);
            this.dgvDanhSach.Columns.Add("MaSV", "Mã SV"); this.dgvDanhSach.Columns.Add("HoTen", "Họ và tên"); this.dgvDanhSach.Columns.Add("NgaySinh", "Ngày sinh"); this.dgvDanhSach.Columns.Add("GioiTinh", "Giới tính"); this.dgvDanhSach.Columns.Add("Khoa", "Khoa"); this.dgvDanhSach.Columns.Add("DiemTB", "Điểm TB");
            this.lblTong.AutoSize = true; this.lblTong.ForeColor = System.Drawing.Color.RoyalBlue; this.lblTong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.lblTong.Location = new System.Drawing.Point(25, 500); this.lblTong.Text = "Danh sách sinh viên";
            this.ClientSize = new System.Drawing.Size(960, 540); this.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnThem, this.btnSua, this.btnXoa, this.dgvDanhSach, this.lblTong }); this.Name = "FormDanhSachSinhVien"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Danh sách sinh viên";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
