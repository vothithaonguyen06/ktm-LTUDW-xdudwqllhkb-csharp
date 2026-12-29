using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyLichHen
{
    public partial class frmBenhNhan : Form
    {
        ThaotacCSDL db = new ThaotacCSDL();
        public frmBenhNhan()
        {
            InitializeComponent();
        }

        void LoadDuLieu()
        {
            DataTable dt = db.Execute("SELECT * FROM tblBenhNhan");
            dgvBenhNhan.DataSource = dt;
            dgvBenhNhan.Columns["MaBN"].HeaderText = "Mã BN";
            dgvBenhNhan.Columns["TenBN"].HeaderText = "Họ tên";
            dgvBenhNhan.Columns["NamSinh"].HeaderText = "Năm sinh";
            dgvBenhNhan.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvBenhNhan.Columns["Diachi"].HeaderText = "Địa chỉ";
            dgvBenhNhan.Columns["Dienthoai"].HeaderText = "Điện thoại";
        }

        void XoaTrang()
        {
            txtMaBN.Clear();
            txtTenBN.Clear();
            txtNamSinh.Clear();
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            radNam.Checked = true;
            lblNhomTuoi.Text = "Nhóm tuổi:";
            txtMaBN.Enabled = true;
            txtMaBN.Focus();
        }

        BenhNhan LayThongTin()
        {
            if (txtMaBN.Text.Trim() == "" || txtTenBN.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập Mã bệnh nhân và Họ tên!", "Thông báo");
                return null;
            }
            int namSinh;
            if (!int.TryParse(txtNamSinh.Text, out namSinh) || namSinh < 1900 || namSinh > DateTime.Now.Year)
            {
                MessageBox.Show("Năm sinh không hợp lệ!", "Thông báo");
                txtNamSinh.Focus();
                return null;
            }

            BenhNhan bn = new BenhNhan();
            bn.Ma = txtMaBN.Text.Trim();
            bn.HoTen = txtTenBN.Text.Trim();
            if (radNam.Checked)
                bn.GioiTinh = "Nam";
            else
                bn.GioiTinh = "Nữ";
            bn.NamSinh = namSinh;
            bn.DiaChi = txtDiaChi.Text.Trim();
            bn.DienThoai = txtDienThoai.Text.Trim();
            return bn;
        }
        private void frmBenhNhan_Load(object sender, EventArgs e)
        {
            LoadDuLieu();
            XoaTrang();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            XoaTrang();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            BenhNhan bn = LayThongTin();
            if (bn == null) return;
            try
            {
                DataTable dt = db.Execute(string.Format(
                    "SELECT * FROM tblBenhNhan WHERE MaBN = N'{0}'", bn.Ma));
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Mã bệnh nhân đã tồn tại!", "Thông báo");
                    return;
                }
                string sql = string.Format(
                    "INSERT INTO tblBenhNhan VALUES (N'{0}', N'{1}', {2}, N'{3}', N'{4}', N'{5}')",
                    bn.Ma, bn.HoTen, bn.NamSinh, bn.GioiTinh, bn.DiaChi, bn.DienThoai);
                db.ExecuteNonQuery(sql);
                MessageBox.Show("Thêm bệnh nhân thành công!", "Thông báo");
                LoadDuLieu();
                XoaTrang();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaBN.Enabled)
            {
                MessageBox.Show("Hãy chọn bệnh nhân cần sửa trên lưới!", "Thông báo");
                return;
            }
            BenhNhan bn = LayThongTin();
            if (bn == null) return;
            try
            {
                string sql = string.Format(
                    "UPDATE tblBenhNhan SET TenBN = N'{1}', NamSinh = {2}, GioiTinh = N'{3}', " +
                    "Diachi = N'{4}', Dienthoai = N'{5}' WHERE MaBN = N'{0}'",
                    bn.Ma, bn.HoTen, bn.NamSinh, bn.GioiTinh, bn.DiaChi, bn.DienThoai);
                db.ExecuteNonQuery(sql);
                MessageBox.Show("Sửa thông tin thành công!", "Thông báo");
                LoadDuLieu();
                XoaTrang();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaBN.Enabled)
            {
                MessageBox.Show("Hãy chọn bệnh nhân cần xóa trên lưới!", "Thông báo");
                return;
            }
            DialogResult kq = MessageBox.Show("Bạn có chắc muốn xóa bệnh nhân " + txtTenBN.Text + "?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.No) return;
            try
            {
                db.ExecuteNonQuery(string.Format(
                    "DELETE FROM tblBenhNhan WHERE MaBN = N'{0}'", txtMaBN.Text.Trim()));
                MessageBox.Show("Xóa thành công!", "Thông báo");
                LoadDuLieu();
                XoaTrang();
            }
            catch (SqlException)
            {
                MessageBox.Show("Không thể xóa vì bệnh nhân này đã có lịch hẹn!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvBenhNhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvBenhNhan.Rows[e.RowIndex];
            txtMaBN.Text = r.Cells["MaBN"].Value.ToString().Trim();
            txtTenBN.Text = r.Cells["TenBN"].Value.ToString();
            txtNamSinh.Text = r.Cells["NamSinh"].Value.ToString();
            txtDiaChi.Text = r.Cells["Diachi"].Value.ToString();
            txtDienThoai.Text = r.Cells["Dienthoai"].Value.ToString().Trim();
            if (r.Cells["GioiTinh"].Value.ToString() == "Nữ")
                radNu.Checked = true;
            else
                radNam.Checked = true;
            txtMaBN.Enabled = false;   

            BenhNhan bn = LayThongTin();
            if (bn != null)
                lblNhomTuoi.Text = "Nhóm tuổi: " + bn.NhomTuoi() + " (" + bn.Tuoi() + " tuổi)";
        }
    }
}
