using System;
using System.Windows.Forms;

namespace Bai3_THAIPHUNGNHI_24800600678
{
    public partial class FormQuanLyKhoaHoc : Form
    {
        public FormQuanLyKhoaHoc()
        {
            InitializeComponent();
            dgvKhoaHoc.Rows.Add("KH01", "Lập trình C#", "3");
            dgvKhoaHoc.Rows.Add("KH02", "Cơ sở dữ liệu", "3");
            dgvKhoaHoc.Rows.Add("KH03", "Mạng máy tính", "2");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMaKhoaHoc.Text.Trim() == "" || txtTenKhoaHoc.Text.Trim() == "")
            { MessageBox.Show("Vui lòng nhập mã và tên khóa học."); return; }
            dgvKhoaHoc.Rows.Add(txtMaKhoaHoc.Text.Trim(), txtTenKhoaHoc.Text.Trim(), nudSoTinChi.Value);
            btnLamMoi_Click(sender, e);
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        { txtMaKhoaHoc.Clear(); txtTenKhoaHoc.Clear(); nudSoTinChi.Value = 1; }
    }
}
