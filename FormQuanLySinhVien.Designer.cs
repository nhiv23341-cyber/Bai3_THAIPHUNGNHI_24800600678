namespace Bai3_THAIPHUNGNHI_24800600678
{
    partial class FormQuanLySinhVien
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTieuDe, lblMaSV, lblHoTen, lblNgaySinh, lblGioiTinh, lblKhoa, lblDiem, lblTongSo, lblTimKiem;
        private System.Windows.Forms.TextBox txtMaSV, txtHoTen, txtTimKiem;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.RadioButton radNam, radNu;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.NumericUpDown nudDiem;
        private System.Windows.Forms.Button btnThem, btnSua, btnXoa, btnLamMoi;
        private System.Windows.Forms.DataGridView dgvSinhVien;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTieuDe = new System.Windows.Forms.Label(); this.lblMaSV = new System.Windows.Forms.Label(); this.lblHoTen = new System.Windows.Forms.Label();
            this.lblNgaySinh = new System.Windows.Forms.Label(); this.lblGioiTinh = new System.Windows.Forms.Label(); this.lblKhoa = new System.Windows.Forms.Label();
            this.lblDiem = new System.Windows.Forms.Label(); this.lblTongSo = new System.Windows.Forms.Label(); this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox(); this.txtHoTen = new System.Windows.Forms.TextBox(); this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker(); this.radNam = new System.Windows.Forms.RadioButton(); this.radNu = new System.Windows.Forms.RadioButton();
            this.cboKhoa = new System.Windows.Forms.ComboBox(); this.nudDiem = new System.Windows.Forms.NumericUpDown();
            this.btnThem = new System.Windows.Forms.Button(); this.btnSua = new System.Windows.Forms.Button(); this.btnXoa = new System.Windows.Forms.Button(); this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiem)).BeginInit(); ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
            this.SuspendLayout();
            this.lblTieuDe.AutoSize = true; this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold); this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(25, 90, 160); this.lblTieuDe.Location = new System.Drawing.Point(22, 18); this.lblTieuDe.Text = "QUẢN LÝ SINH VIÊN";
            this.lblMaSV.AutoSize = true; this.lblMaSV.Location = new System.Drawing.Point(28, 72); this.lblMaSV.Text = "Mã sinh viên:";
            this.txtMaSV.Location = new System.Drawing.Point(125, 68); this.txtMaSV.Size = new System.Drawing.Size(190, 23);
            this.lblHoTen.AutoSize = true; this.lblHoTen.Location = new System.Drawing.Point(350, 72); this.lblHoTen.Text = "Họ và tên:";
            this.txtHoTen.Location = new System.Drawing.Point(425, 68); this.txtHoTen.Size = new System.Drawing.Size(230, 23);
            this.lblNgaySinh.AutoSize = true; this.lblNgaySinh.Location = new System.Drawing.Point(28, 112); this.lblNgaySinh.Text = "Ngày sinh:";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short; this.dtpNgaySinh.Location = new System.Drawing.Point(125, 108); this.dtpNgaySinh.Size = new System.Drawing.Size(190, 23);
            this.lblGioiTinh.AutoSize = true; this.lblGioiTinh.Location = new System.Drawing.Point(350, 112); this.lblGioiTinh.Text = "Giới tính:";
            this.radNam.AutoSize = true; this.radNam.Location = new System.Drawing.Point(425, 110); this.radNam.Text = "Nam"; this.radNam.Checked = true;
            this.radNu.AutoSize = true; this.radNu.Location = new System.Drawing.Point(490, 110); this.radNu.Text = "Nữ";
            this.lblKhoa.AutoSize = true; this.lblKhoa.Location = new System.Drawing.Point(28, 152); this.lblKhoa.Text = "Khoa:";
            this.cboKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboKhoa.Location = new System.Drawing.Point(125, 148); this.cboKhoa.Size = new System.Drawing.Size(190, 23);
            this.lblDiem.AutoSize = true; this.lblDiem.Location = new System.Drawing.Point(350, 152); this.lblDiem.Text = "Điểm TB:";
            this.nudDiem.DecimalPlaces = 1; this.nudDiem.Increment = 0.1M; this.nudDiem.Location = new System.Drawing.Point(425, 148); this.nudDiem.Maximum = 10; this.nudDiem.Size = new System.Drawing.Size(100, 23);
            this.btnThem.BackColor = System.Drawing.Color.SeaGreen; this.btnThem.ForeColor = System.Drawing.Color.White; this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnThem.Location = new System.Drawing.Point(700, 67); this.btnThem.Size = new System.Drawing.Size(105, 34); this.btnThem.Text = "+ Thêm mới"; this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnSua.BackColor = System.Drawing.Color.RoyalBlue; this.btnSua.ForeColor = System.Drawing.Color.White; this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnSua.Location = new System.Drawing.Point(815, 67); this.btnSua.Size = new System.Drawing.Size(90, 34); this.btnSua.Text = "Sửa"; this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.BackColor = System.Drawing.Color.Crimson; this.btnXoa.ForeColor = System.Drawing.Color.White; this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnXoa.Location = new System.Drawing.Point(915, 67); this.btnXoa.Size = new System.Drawing.Size(90, 34); this.btnXoa.Text = "Xóa"; this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnLamMoi.Location = new System.Drawing.Point(700, 112); this.btnLamMoi.Size = new System.Drawing.Size(105, 34); this.btnLamMoi.Text = "Làm mới"; this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.lblTimKiem.AutoSize = true; this.lblTimKiem.Location = new System.Drawing.Point(28, 205); this.lblTimKiem.Text = "Tìm kiếm:";
            this.txtTimKiem.Location = new System.Drawing.Point(125, 201); this.txtTimKiem.Size = new System.Drawing.Size(300, 23); this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            this.dgvSinhVien.AllowUserToAddRows = false; this.dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; this.dgvSinhVien.BackgroundColor = System.Drawing.Color.White; this.dgvSinhVien.ColumnHeadersHeight = 34; this.dgvSinhVien.Location = new System.Drawing.Point(28, 245); this.dgvSinhVien.Size = new System.Drawing.Size(980, 330); this.dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgvSinhVien.MultiSelect = false; this.dgvSinhVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSinhVien_CellClick);
            this.dgvSinhVien.Columns.Add("MaSV", "Mã SV"); this.dgvSinhVien.Columns.Add("HoTen", "Họ và tên"); this.dgvSinhVien.Columns.Add("NgaySinh", "Ngày sinh"); this.dgvSinhVien.Columns.Add("GioiTinh", "Giới tính"); this.dgvSinhVien.Columns.Add("Khoa", "Khoa"); this.dgvSinhVien.Columns.Add("DiemTB", "Điểm TB");
            this.lblTongSo.AutoSize = true; this.lblTongSo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.lblTongSo.ForeColor = System.Drawing.Color.RoyalBlue; this.lblTongSo.Location = new System.Drawing.Point(28, 590); this.lblTongSo.Text = "Tổng số sinh viên: 0";
            this.ClientSize = new System.Drawing.Size(1040, 635); this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTieuDe, this.lblMaSV, this.txtMaSV, this.lblHoTen, this.txtHoTen, this.lblNgaySinh, this.dtpNgaySinh, this.lblGioiTinh, this.radNam, this.radNu, this.lblKhoa, this.cboKhoa, this.lblDiem, this.nudDiem, this.btnThem, this.btnSua, this.btnXoa, this.btnLamMoi, this.lblTimKiem, this.txtTimKiem, this.dgvSinhVien, this.lblTongSo });
            this.Name = "FormQuanLySinhVien"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Quản lý sinh viên";
            ((System.ComponentModel.ISupportInitialize)(this.nudDiem)).EndInit(); ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
