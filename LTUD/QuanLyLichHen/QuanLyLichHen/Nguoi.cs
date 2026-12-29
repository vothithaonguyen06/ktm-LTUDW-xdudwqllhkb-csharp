using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLichHen
{
    internal class Nguoi
    {
        private string ma;
        private string hoTen;
        private string gioiTinh;
        private string dienThoai;

        public Nguoi()
        {
            this.ma = "";
            this.hoTen = "";
            this.gioiTinh = "Nam";
            this.dienThoai = "";
        }

        public Nguoi(string ma, string hoTen, string gioiTinh, string dienThoai)
        {
            this.ma = ma;
            this.hoTen = hoTen;
            this.gioiTinh = gioiTinh;
            this.dienThoai = dienThoai;
        }

        public Nguoi(Nguoi ng)
        {
            this.ma = ng.ma;
            this.hoTen = ng.hoTen;
            this.gioiTinh = ng.gioiTinh;
            this.dienThoai = ng.dienThoai;
        }

        public string Ma
        {
            get { return this.ma; }
            set { this.ma = value; }
        }

        public string HoTen
        {
            get { return this.hoTen; }
            set { this.hoTen = value; }
        }

        public string GioiTinh
        {
            get { return this.gioiTinh; }
            set { this.gioiTinh = value; }
        }

        public string DienThoai
        {
            get { return this.dienThoai; }
            set { this.dienThoai = value; }
        }

        public virtual string ThongTin()
        {
            return "Mã: " + ma +
                   "\nHọ tên: " + hoTen +
                   "\nGiới tính: " + gioiTinh +
                   "\nĐiện thoại: " + dienThoai;
        }
    }
}
