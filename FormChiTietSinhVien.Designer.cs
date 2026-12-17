namespace Bai3_THAIPHUNGNHI_24800600678
{
    partial class FormChiTietSinhVien
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblMa, lblTen, lblNgay, lblGioi, lblKhoa, lblDiem;
        private System.Windows.Forms.TextBox txtMaSV, txtHoTen, txtDiem;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.RadioButton radNam, radNu;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Button btnLuu, btnHuy;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container(); this.lblMa = new System.Windows.Forms.Label(); this.lblTen = new System.Windows.Forms.Label(); this.lblNgay = new System.Windows.Forms.Label(); this.lblGioi = new System.Windows.Forms.Label(); this.lblKhoa = new System.Windows.Forms.Label(); this.lblDiem = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox(); this.txtHoTen = new System.Windows.Forms.TextBox(); this.txtDiem = new System.Windows.Forms.TextBox(); this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker(); this.radNam = new System.Windows.Forms.RadioButton(); this.radNu = new System.Windows.Forms.RadioButton(); this.cboKhoa = new System.Windows.Forms.ComboBox(); this.btnLuu = new System.Windows.Forms.Button(); this.btnHuy = new System.Windows.Forms.Button(); this.SuspendLayout();
            this.lblMa.Location = new System.Drawing.Point(25, 30); this.lblMa.Size = new System.Drawing.Size(90, 23); this.lblMa.Text = "Mã SV:";
            this.txtMaSV.Location = new System.Drawing.Point(125, 27); this.txtMaSV.Size = new System.Drawing.Size(250, 23);
            this.lblTen.Location = new System.Drawing.Point(25, 70); this.lblTen.Size = new System.Drawing.Size(90, 23); this.lblTen.Text = "Họ và tên:";
            this.txtHoTen.Location = new System.Drawing.Point(125, 67); this.txtHoTen.Size = new System.Drawing.Size(250, 23);
            this.lblNgay.Location = new System.Drawing.Point(25, 110); this.lblNgay.Size = new System.Drawing.Size(90, 23); this.lblNgay.Text = "Ngày sinh:";
            this.dtpNgaySinh.Location = new System.Drawing.Point(125, 107); this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.lblGioi.Location = new System.Drawing.Point(25, 150); this.lblGioi.Size = new System.Drawing.Size(90, 23); this.lblGioi.Text = "Giới tính:";
            this.radNam.Location = new System.Drawing.Point(125, 148); this.radNam.Text = "Nam"; this.radNam.AutoSize = true;
            this.radNu.Location = new System.Drawing.Point(195, 148); this.radNu.Text = "Nữ"; this.radNu.AutoSize = true;
            this.lblKhoa.Location = new System.Drawing.Point(25, 190); this.lblKhoa.Size = new System.Drawing.Size(90, 23); this.lblKhoa.Text = "Khoa:";
            this.cboKhoa.Location = new System.Drawing.Point(125, 187); this.cboKhoa.Size = new System.Drawing.Size(250, 23); this.cboKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lblDiem.Location = new System.Drawing.Point(25, 230); this.lblDiem.Size = new System.Drawing.Size(90, 23); this.lblDiem.Text = "Điểm TB:";
            this.txtDiem.Location = new System.Drawing.Point(125, 227); this.txtDiem.Size = new System.Drawing.Size(100, 23);
            this.btnLuu.BackColor = System.Drawing.Color.SeaGreen; this.btnLuu.ForeColor = System.Drawing.Color.White; this.btnLuu.Location = new System.Drawing.Point(125, 280); this.btnLuu.Size = new System.Drawing.Size(100, 35); this.btnLuu.Text = "Lưu"; this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.btnHuy.Location = new System.Drawing.Point(240, 280); this.btnHuy.Size = new System.Drawing.Size(100, 35); this.btnHuy.Text = "Hủy"; this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            this.ClientSize = new System.Drawing.Size(420, 350); this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblMa, this.txtMaSV, this.lblTen, this.txtHoTen, this.lblNgay, this.dtpNgaySinh, this.lblGioi, this.radNam, this.radNu, this.lblKhoa, this.cboKhoa, this.lblDiem, this.txtDiem, this.btnLuu, this.btnHuy });
            this.Name = "FormChiTietSinhVien"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; this.Text = "Chi tiết sinh viên"; this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
