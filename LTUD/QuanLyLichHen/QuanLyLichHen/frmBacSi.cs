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
    public partial class frmBacSi : Form
    {
        ThaotacCSDL db = new ThaotacCSDL();

        public frmBacSi()
        {
            InitializeComponent();
        }

        void LoadDuLieu()
        {
            DataTable dt = db.Execute("SELECT * FROM tblBacSi");
            dgvBacSi.DataSource = dt;
            dgvBacSi.Columns["MaBS"].HeaderText = "Mã BS";
            dgvBacSi.Columns["TenBS"].HeaderText = "Họ tên";
            dgvBacSi.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvBacSi.Columns["ChuyenKhoa"].HeaderText = "Chuyên khoa";
            dgvBacSi.Columns["Dienthoai"].HeaderText = "Điện thoại";
        }

        void XoaTrang()
        {
            txtMaBS.Clear();
            txtTenBS.Clear();
            txtDienThoai.Clear();
            radNam.Checked = true;
            cboChuyenKhoa.SelectedIndex = -1;
            txtMaBS.Enabled = true;
            txtMaBS.Focus();
        }

        BacSi LayThongTin()
        {
            if (txtMaBS.Text.Trim() == "" || txtTenBS.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập Mã bác sĩ và Họ tên!", "Thông báo");
                return null;
            }
            if (cboChuyenKhoa.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn chuyên khoa!", "Thông báo");
                cboChuyenKhoa.Focus();
                return null;
            }
            BacSi bs = new BacSi();
            bs.Ma = txtMaBS.Text.Trim();
            bs.HoTen = txtTenBS.Text.Trim();
            if (radNam.Checked)
                bs.GioiTinh = "Nam";
            else
                bs.GioiTinh = "Nữ";
            bs.ChuyenKhoa = cboChuyenKhoa.Text;
            bs.DienThoai = txtDienThoai.Text.Trim();
            return bs;
        }

        private void frmBacSi_Load(object sender, EventArgs e)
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
            BacSi bs = LayThongTin();
            if (bs == null) return;
            try
            {
                DataTable dt = db.Execute(string.Format(
                    "SELECT * FROM tblBacSi WHERE MaBS = N'{0}'", bs.Ma));
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Mã bác sĩ đã tồn tại!", "Thông báo");
                    return;
                }
                string sql = string.Format(
                    "INSERT INTO tblBacSi VALUES (N'{0}', N'{1}', N'{2}', N'{3}', N'{4}')",
                    bs.Ma, bs.HoTen, bs.GioiTinh, bs.ChuyenKhoa, bs.DienThoai);
                db.ExecuteNonQuery(sql);
                MessageBox.Show("Thêm bác sĩ thành công!\n" + bs.ThongTin(), "Thông báo");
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
            if (txtMaBS.Enabled)
            {
                MessageBox.Show("Hãy chọn bác sĩ cần sửa trên lưới!", "Thông báo");
                return;
            }
            BacSi bs = LayThongTin();
            if (bs == null) return;
            try
            {
                string sql = string.Format(
                    "UPDATE tblBacSi SET TenBS = N'{1}', GioiTinh = N'{2}', ChuyenKhoa = N'{3}', " +
                    "Dienthoai = N'{4}' WHERE MaBS = N'{0}'",
                    bs.Ma, bs.HoTen, bs.GioiTinh, bs.ChuyenKhoa, bs.DienThoai);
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
            if (txtMaBS.Enabled)
            {
                MessageBox.Show("Hãy chọn bác sĩ cần xóa trên lưới!", "Thông báo");
                return;
            }
            DialogResult kq = MessageBox.Show("Bạn có chắc muốn xóa bác sĩ " + txtTenBS.Text + "?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.No) return;
            try
            {
                db.ExecuteNonQuery(string.Format(
                    "DELETE FROM tblBacSi WHERE MaBS = N'{0}'", txtMaBS.Text.Trim()));
                MessageBox.Show("Xóa thành công!", "Thông báo");
                LoadDuLieu();
                XoaTrang();
            }
            catch (SqlException)
            {
                MessageBox.Show("Không thể xóa vì bác sĩ này đã có lịch hẹn!", "Thông báo");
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

        private void dgvBacSi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvBacSi.Rows[e.RowIndex];
            txtMaBS.Text = r.Cells["MaBS"].Value.ToString().Trim();
            txtTenBS.Text = r.Cells["TenBS"].Value.ToString();
            txtDienThoai.Text = r.Cells["Dienthoai"].Value.ToString().Trim();
            if (r.Cells["GioiTinh"].Value.ToString() == "Nữ")
                radNu.Checked = true;
            else
                radNam.Checked = true;
            cboChuyenKhoa.SelectedIndex = cboChuyenKhoa.Items.IndexOf(r.Cells["ChuyenKhoa"].Value.ToString());
            txtMaBS.Enabled = false;
        }
    }
}
