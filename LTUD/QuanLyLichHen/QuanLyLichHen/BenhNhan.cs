using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLichHen
{
    internal class BenhNhan : Nguoi
    {
        private int namSinh;
        private string diaChi;

        public BenhNhan() : base()
        {
            this.namSinh = DateTime.Now.Year;
            this.diaChi = "";
        }

        public BenhNhan(string ma, string hoTen, string gioiTinh, string dienThoai, int namSinh, string diaChi)
            : base(ma, hoTen, gioiTinh, dienThoai)
        {
            this.namSinh = namSinh;
            this.diaChi = diaChi;
        }

        public BenhNhan(BenhNhan bn) : base(bn)
        {
            this.namSinh = bn.namSinh;
            this.diaChi = bn.diaChi;
        }

        public int NamSinh
        {
            get { return this.namSinh; }
            set { this.namSinh = value; }
        }

        public string DiaChi
        {
            get { return this.diaChi; }
            set { this.diaChi = value; }
        }

        public int Tuoi()
        {
            return DateTime.Now.Year - namSinh;
        }

        public string NhomTuoi()
        {
            int tuoi = Tuoi();
            if (tuoi < 6)
                return "Trẻ em";
            else if (tuoi < 18)
                return "Thiếu niên";
            else if (tuoi < 60)
                return "Người lớn";
            else
                return "Người cao tuổi";
        }
        public override string ThongTin()
        {
            return base.ThongTin() +
                   "\nNăm sinh: " + namSinh + " (" + Tuoi() + " tuổi - " + NhomTuoi() + ")" +
                   "\nĐịa chỉ: " + diaChi;
        }
    }
}
