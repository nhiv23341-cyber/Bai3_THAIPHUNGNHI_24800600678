using System;
using System.Linq;
using System.Windows.Forms;

namespace Bai3_THAIPHUNGNHI_24800600678
{
    public partial class FormChinh : Form
    {
        public FormChinh()
        {
            InitializeComponent();
            MdiChildActivate += FormChinh_MdiChildActivate;
            FormClosing += FormChinh_FormClosing;
        }

        private void MoForm<T>() where T : Form, new()
        {
            foreach (Form f in MdiChildren)
                if (f is T) { f.Activate(); return; }

            Form child = new T { MdiParent = this };
            child.Show();
        }

        private void mnuSinhVien_Click(object sender, EventArgs e) => MoForm<FormQuanLySinhVien>();
        private void mnuKhoaHoc_Click(object sender, EventArgs e) => MoForm<FormQuanLyKhoaHoc>();
        private void mnuDanhSach_Click(object sender, EventArgs e) => MoForm<FormDanhSachSinhVien>();
        private void mnuVeTranh_Click(object sender, EventArgs e) => MoForm<FormVeTranhMini>();
        private void mnuThoat_Click(object sender, EventArgs e) => Close();

        private bool KiemTraCoCuaSoDangMo()
        {
            if (MdiChildren.Length > 0) return true;
            MessageBox.Show("Chưa có cửa sổ nào để sắp xếp.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private void mnuXepCascade_Click(object sender, EventArgs e)
        {
            if (KiemTraCoCuaSoDangMo()) LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuXepNgang_Click(object sender, EventArgs e)
        {
            if (KiemTraCoCuaSoDangMo()) LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuXepDoc_Click(object sender, EventArgs e)
        {
            if (KiemTraCoCuaSoDangMo()) LayoutMdi(MdiLayout.TileVertical);
        }

        private void mnuDongTatCa_Click(object sender, EventArgs e)
        {
            if (MdiChildren.Length == 0)
            {
                MessageBox.Show("Không có cửa sổ nào đang mở.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn đóng tất cả {MdiChildren.Length} cửa sổ đang mở?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (Form f in MdiChildren.ToList()) f.Close();
            }
        }

        private void FormChinh_MdiChildActivate(object sender, EventArgs e)
        {
            Text = ActiveMdiChild == null
                ? "HỆ THỐNG QUẢN LÝ - BÀI TẬP 3 (MDI)"
                : "HỆ THỐNG QUẢN LÝ - Đang xem: " + ActiveMdiChild.Text;
        }

        private void FormChinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MdiChildren.Length == 0) return;
            var kq = MessageBox.Show("Bạn có muốn thoát chương trình và đóng các cửa sổ đang mở?",
                "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.No) e.Cancel = true;
        }
    }
}
