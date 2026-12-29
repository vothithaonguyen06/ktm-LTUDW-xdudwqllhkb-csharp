using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLichHen
{
    internal class BacSi : Nguoi
    {
        private string chuyenKhoa;

        public BacSi() : base()
        {
            this.chuyenKhoa = "";
        }

        public BacSi(string ma, string hoTen, string gioiTinh, string dienThoai, string chuyenKhoa)
            : base(ma, hoTen, gioiTinh, dienThoai)
        {
            this.chuyenKhoa = chuyenKhoa;
        }

        public BacSi(BacSi bs) : base(bs)
        {
            this.chuyenKhoa = bs.chuyenKhoa;
        }

        public string ChuyenKhoa
        {
            get { return this.chuyenKhoa; }
            set { this.chuyenKhoa = value; }
        }

        public override string ThongTin()
        {
            return base.ThongTin() +
                   "\nChuyên khoa: " + chuyenKhoa;
        }
    }
}
