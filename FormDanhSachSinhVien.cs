using System;
using System.Windows.Forms;

namespace Bai3_THAIPHUNGNHI_24800600678
{
    public partial class FormDanhSachSinhVien : Form
    {
        public FormDanhSachSinhVien()
        {
            InitializeComponent();
            dgvDanhSach.Rows.Add("SV001", "Nguyễn Văn An", "12/05/2003", "Nam", "Công nghệ thông tin", "8.2");
            dgvDanhSach.Rows.Add("SV002", "Trần Thị Bích", "20/08/2003", "Nữ", "Quản trị kinh doanh", "7.5");
            dgvDanhSach.Rows.Add("SV003", "Lê Văn Cường", "15/01/2004", "Nam", "Kỹ thuật Công trình", "Chưa có");
        }
        private void btnThem_Click(object sender, EventArgs e) { using (var f = new FormChiTietSinhVien()) if (f.ShowDialog() == DialogResult.OK) { var s = f.KetQua; dgvDanhSach.Rows.Add(s.MaSV, s.HoTen, s.NgaySinh.ToString("dd/MM/yyyy"), s.GioiTinh, s.Khoa, s.DiemTB?.ToString() ?? "Chưa có"); } }
        private void btnSua_Click(object sender, EventArgs e) { MessageBox.Show("Chọn chức năng sửa để mở Form chi tiết trong phiên bản bài tập."); }
        private void btnXoa_Click(object sender, EventArgs e) { if (dgvDanhSach.CurrentRow == null) { MessageBox.Show("Vui lòng chọn sinh viên."); return; } if (MessageBox.Show("Xóa sinh viên đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes) dgvDanhSach.Rows.Remove(dgvDanhSach.CurrentRow); }
    }
}
