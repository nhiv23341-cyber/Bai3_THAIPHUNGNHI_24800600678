using System;
using System.Windows.Forms;

namespace Bai3_THAIPHUNGNHI_24800600678
{
    public partial class FormChiTietSinhVien : Form
    {
        public SinhVien KetQua { get; private set; }
        public FormChiTietSinhVien() { InitializeComponent(); cboKhoa.Items.AddRange(new object[] { "Công nghệ thông tin", "Quản trị kinh doanh", "Kỹ thuật Công trình", "Kế toán", "Ngôn ngữ Anh" }); radNam.Checked = true; }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaSV.Text.Trim() == "" || txtHoTen.Text.Trim() == "") { MessageBox.Show("Vui lòng nhập Mã SV và Họ tên."); return; }
            decimal diem; decimal? d = null;
            if (txtDiem.Text.Trim() != "") { if (!decimal.TryParse(txtDiem.Text, out diem) || diem < 0 || diem > 10) { MessageBox.Show("Điểm phải từ 0 đến 10."); return; } d = diem; }
            KetQua = new SinhVien { MaSV = txtMaSV.Text.Trim(), HoTen = txtHoTen.Text.Trim(), NgaySinh = dtpNgaySinh.Value, GioiTinh = radNu.Checked ? "Nữ" : "Nam", Khoa = cboKhoa.Text, DiemTB = d };
            DialogResult = DialogResult.OK; Close();
        }
        private void btnHuy_Click(object sender, EventArgs e) { DialogResult = DialogResult.Cancel; Close(); }
    }
}
