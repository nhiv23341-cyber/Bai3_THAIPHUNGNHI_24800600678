namespace Bai3_THAIPHUNGNHI_24800600678
{
    partial class FormChinh
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStripChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuSinhVien;
        private System.Windows.Forms.ToolStripMenuItem mnuKhoaHoc;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhSach;
        private System.Windows.Forms.ToolStripMenuItem mnuVeTranh;
        private System.Windows.Forms.ToolStripMenuItem mnuCuaSo;
        private System.Windows.Forms.ToolStripMenuItem mnuXepCascade;
        private System.Windows.Forms.ToolStripMenuItem mnuXepNgang;
        private System.Windows.Forms.ToolStripMenuItem mnuXepDoc;
        private System.Windows.Forms.ToolStripMenuItem mnuDongTatCa;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblTrangThai;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStripChinh = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSinhVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKhoaHoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVeTranh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCuaSo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuXepCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuXepNgang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuXepDoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDongTatCa = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblTrangThai = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStripChinh.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // menuStripChinh
            this.menuStripChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuHeThong, this.mnuCuaSo });
            this.menuStripChinh.Location = new System.Drawing.Point(0, 0);
            this.menuStripChinh.Name = "menuStripChinh";
            this.menuStripChinh.Size = new System.Drawing.Size(1100, 24);
            this.menuStripChinh.TabIndex = 0;
            // mnuHeThong
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuSinhVien, this.mnuKhoaHoc, this.mnuDanhSach, this.mnuVeTranh, new System.Windows.Forms.ToolStripSeparator(), this.mnuThoat });
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Text = "Chức năng";
            this.mnuSinhVien.Name = "mnuSinhVien"; this.mnuSinhVien.Text = "Quản lý sinh viên"; this.mnuSinhVien.Click += new System.EventHandler(this.mnuSinhVien_Click);
            this.mnuKhoaHoc.Name = "mnuKhoaHoc"; this.mnuKhoaHoc.Text = "Quản lý khóa học"; this.mnuKhoaHoc.Click += new System.EventHandler(this.mnuKhoaHoc_Click);
            this.mnuDanhSach.Name = "mnuDanhSach"; this.mnuDanhSach.Text = "Danh sách sinh viên"; this.mnuDanhSach.Click += new System.EventHandler(this.mnuDanhSach_Click);
            this.mnuVeTranh.Name = "mnuVeTranh"; this.mnuVeTranh.Text = "Vẽ tranh mini"; this.mnuVeTranh.Click += new System.EventHandler(this.mnuVeTranh_Click);
            this.mnuThoat.Name = "mnuThoat"; this.mnuThoat.Text = "Thoát"; this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // mnuCuaSo
            this.mnuCuaSo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuXepCascade, this.mnuXepNgang, this.mnuXepDoc, this.mnuDongTatCa });
            this.mnuCuaSo.Name = "mnuCuaSo"; this.mnuCuaSo.Text = "Cửa sổ";
            this.mnuXepCascade.Name = "mnuXepCascade"; this.mnuXepCascade.Text = "Xếp chồng (Cascade)"; this.mnuXepCascade.Click += new System.EventHandler(this.mnuXepCascade_Click);
            this.mnuXepNgang.Name = "mnuXepNgang"; this.mnuXepNgang.Text = "Xếp ngang"; this.mnuXepNgang.Click += new System.EventHandler(this.mnuXepNgang_Click);
            this.mnuXepDoc.Name = "mnuXepDoc"; this.mnuXepDoc.Text = "Xếp dọc"; this.mnuXepDoc.Click += new System.EventHandler(this.mnuXepDoc_Click);
            this.mnuDongTatCa.Name = "mnuDongTatCa"; this.mnuDongTatCa.Text = "Đóng tất cả cửa sổ"; this.mnuDongTatCa.Click += new System.EventHandler(this.mnuDongTatCa_Click);
            // statusStrip
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblTrangThai });
            this.statusStrip.Location = new System.Drawing.Point(0, 728);
            this.statusStrip.Name = "statusStrip"; this.statusStrip.Size = new System.Drawing.Size(1100, 22);
            this.lblTrangThai.Text = "Sẵn sàng - Bài tập 3: Lập trình Windows Form với giao diện MDI";
            // FormChinh
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 750);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStripChinh);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStripChinh;
            this.Name = "FormChinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HỆ THỐNG QUẢN LÝ - BÀI TẬP 3 (MDI)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStripChinh.ResumeLayout(false); this.menuStripChinh.PerformLayout();
            this.statusStrip.ResumeLayout(false); this.statusStrip.PerformLayout();
            this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
