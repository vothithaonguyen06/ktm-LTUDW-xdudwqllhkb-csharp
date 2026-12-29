using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLichHen
{
    internal class LichHen
    {
        public const string CHO_KHAM = "Chờ khám";
        public const string DA_KHAM = "Đã khám";
        public const string DA_HUY = "Đã hủy";
        public static string[] DSGioKham = {
            "07:30", "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00",
            "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30"
        };

        private string maLH;
        private string maBN;
        private string maBS;
        private DateTime ngayKham;
        private string gioKham;
        private string lyDo;
        private string trangThai;

        public LichHen()
        {
            this.maLH = "";
            this.maBN = "";
            this.maBS = "";
            this.ngayKham = DateTime.Today;
            this.gioKham = DSGioKham[0];
            this.lyDo = "";
            this.trangThai = CHO_KHAM;
        }

        public LichHen(string maLH, string maBN, string maBS, DateTime ngayKham,
                       string gioKham, string lyDo, string trangThai)
        {
            this.maLH = maLH;
            this.maBN = maBN;
            this.maBS = maBS;
            this.ngayKham = ngayKham;
            this.gioKham = gioKham;
            this.lyDo = lyDo;
            this.trangThai = trangThai;
        }

        public string MaLH
        {
            get { return this.maLH; }
            set { this.maLH = value; }
        }

        public string MaBN
        {
            get { return this.maBN; }
            set { this.maBN = value; }
        }

        public string MaBS
        {
            get { return this.maBS; }
            set { this.maBS = value; }
        }

        public DateTime NgayKham
        {
            get { return this.ngayKham; }
            set { this.ngayKham = value; }
        }

        public string GioKham
        {
            get { return this.gioKham; }
            set { this.gioKham = value; }
        }

        public string LyDo
        {
            get { return this.lyDo; }
            set { this.lyDo = value; }
        }

        public string TrangThai
        {
            get { return this.trangThai; }
            set { this.trangThai = value; }
        }

        public static int TimGio(string gio)
        {
            int kq = -1;
            for (int i = 0; i < DSGioKham.Length; i++)
                if (DSGioKham[i] == gio)
                    kq = i;
            return kq;
        }

        public bool TrungLich(LichHen khac)
        {
            if (this.maLH == khac.maLH) return false;
            if (this.trangThai == DA_HUY || khac.trangThai == DA_HUY) return false;
            return this.maBS == khac.maBS
                && this.ngayKham.Date == khac.ngayKham.Date
                && this.gioKham == khac.gioKham;
        }
    }
}
