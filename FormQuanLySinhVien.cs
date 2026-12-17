using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Bai3_THAIPHUNGNHI_24800600678
{
    public partial class FormQuanLySinhVien : Form
    {
        public FormQuanLySinhVien()
        {
            InitializeComponent();
            cboKhoa.Items.AddRange(new object[] { "Công nghệ thông tin", "Quản trị kinh doanh", "Kỹ thuật Công trình", "Kế toán", "Ngôn ngữ Anh" });
            TaoDuLieuMau();
        }

        private void TaoDuLieuMau()
        {
            dgvSinhVien.Rows.Add("SV001", "Nguyễn Văn An", "12/05/2003", "Nam", "Công nghệ thông tin", "8.2");
            dgvSinhVien.Rows.Add("SV002", "Trần Thị Bích", "20/08/2003", "Nữ", "Quản trị kinh doanh", "7.5");
            dgvSinhVien.Rows.Add("SV003", "Lê Văn Cường", "15/01/2004", "Nam", "Kỹ thuật Công trình", "Chưa có");
            CapNhatTongSo();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMaSV.Text.Trim() == "" || txtHoTen.Text.Trim() == "")
            { MessageBox.Show("Vui lòng nhập Mã SV và Họ tên."); return; }
            dgvSinhVien.Rows.Add(txtMaSV.Text.Trim(), txtHoTen.Text.Trim(), dtpNgaySinh.Value.ToString("dd/MM/yyyy"),
                radNam.Checked ? "Nam" : "Nữ", cboKhoa.Text, nudDiem.Value == 0 ? "Chưa có" : nudDiem.Value.ToString("0.0"));
            LamMoi(); CapNhatTongSo();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null || dgvSinhVien.CurrentRow.IsNewRow) return;
            var r = dgvSinhVien.CurrentRow;
            r.SetValues(txtMaSV.Text, txtHoTen.Text, dtpNgaySinh.Value.ToString("dd/MM/yyyy"),
                radNam.Checked ? "Nam" : "Nữ", cboKhoa.Text, nudDiem.Value == 0 ? "Chưa có" : nudDiem.Value.ToString("0.0"));
            CapNhatTongSo();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null || dgvSinhVien.CurrentRow.IsNewRow)
            { MessageBox.Show("Vui lòng chọn sinh viên cần xóa."); return; }
            if (MessageBox.Show("Bạn có chắc muốn xóa sinh viên đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            { dgvSinhVien.Rows.Remove(dgvSinhVien.CurrentRow); CapNhatTongSo(); }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvSinhVien.Rows[e.RowIndex];
            txtMaSV.Text = Convert.ToString(r.Cells[0].Value);
            txtHoTen.Text = Convert.ToString(r.Cells[1].Value);
            DateTime d; if (DateTime.TryParse(Convert.ToString(r.Cells[2].Value), out d)) dtpNgaySinh.Value = d;
            radNam.Checked = Convert.ToString(r.Cells[3].Value) == "Nam";
            radNu.Checked = !radNam.Checked;
            cboKhoa.Text = Convert.ToString(r.Cells[4].Value);
            decimal diem; if (decimal.TryParse(Convert.ToString(r.Cells[5].Value), out diem))
                nudDiem.Value = Math.Min(nudDiem.Maximum, Math.Max(nudDiem.Minimum, diem));
            else nudDiem.Value = 0;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow r in dgvSinhVien.Rows)
                if (!r.IsNewRow)
                    r.Visible = (Convert.ToString(r.Cells[0].Value) + " " + Convert.ToString(r.Cells[1].Value))
                        .IndexOf(txtTimKiem.Text, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => LamMoi();
        private void LamMoi()
        {
            txtMaSV.Clear(); txtHoTen.Clear(); dtpNgaySinh.Value = DateTime.Today;
            radNam.Checked = true; cboKhoa.SelectedIndex = -1; nudDiem.Value = 0;
        }
        private void CapNhatTongSo() => lblTongSo.Text = "Tổng số sinh viên: " + dgvSinhVien.Rows.Count;
    }
}
