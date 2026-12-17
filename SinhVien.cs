using System;

namespace Bai3_THAIPHUNGNHI_24800600678
{
    public class SinhVien
    {
        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; } = DateTime.Today;
        public string GioiTinh { get; set; } = "Nam";
        public string Khoa { get; set; } = "";
        public decimal? DiemTB { get; set; }
    }
}
