using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bai3_THAIPHUNGNHI_24800600678
{
    public partial class FormVeTranhMini : Form
    {
        private bool dangVe;
        private Point diemCu;
        private readonly Bitmap tranh;
        public FormVeTranhMini()
        {
            InitializeComponent();
            tranh = new Bitmap(760, 430);
            pbVe.Image = tranh;
        }
        private void pbVe_MouseDown(object sender, MouseEventArgs e) { dangVe = true; diemCu = e.Location; }
        private void pbVe_MouseMove(object sender, MouseEventArgs e)
        {
            if (!dangVe) return;
            using (Graphics g = Graphics.FromImage(tranh))
            using (Pen p = new Pen(btnMau.BackColor, 4)) g.DrawLine(p, diemCu, e.Location);
            diemCu = e.Location; pbVe.Invalidate();
        }
        private void pbVe_MouseUp(object sender, MouseEventArgs e) { dangVe = false; }
        private void btnXoa_Click(object sender, EventArgs e) { using (Graphics g = Graphics.FromImage(tranh)) g.Clear(Color.White); pbVe.Invalidate(); }
        private void btnMau_Click(object sender, EventArgs e) { using (ColorDialog d = new ColorDialog()) if (d.ShowDialog() == DialogResult.OK) btnMau.BackColor = d.Color; }
    }
}
