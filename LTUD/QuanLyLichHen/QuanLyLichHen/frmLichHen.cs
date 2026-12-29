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
    public partial class frmLichHen : Form
    {
        ThaotacCSDL db = new ThaotacCSDL();
        string trangThai = LichHen.CHO_KHAM;
        public frmLichHen()
        {
            InitializeComponent();
        }

        void LoadComboBox()
        {
            cboBenhNhan.DisplayMember = "TenBN";
            cboBenhNhan.ValueMember = "MaBN";
            cboBenhNhan.DataSource = db.Execute("SELECT MaBN, TenBN FROM tblBenhNhan");
            cboBacSi.DisplayMember = "TenBS";
            cboBacSi.ValueMember = "MaBS";
            cboBacSi.DataSource = db.Execute("SELECT MaBS, TenBS + N' - ' + ChuyenKhoa AS TenBS FROM tblBacSi");
            cboGioKham.Items.Clear();
            foreach (string gio in LichHen.DSGioKham)
                cboGioKham.Items.Add(gio);
        }

        void LoadDuLieu()
        {
            string sql = "SELECT lh.MaLH, lh.MaBN, bn.TenBN, lh.MaBS, bs.TenBS, lh.NgayKham, lh.GioKham, lh.LyDo, lh.TrangThai " +
                         "FROM tblLichHen lh " +
                         "INNER JOIN tblBenhNhan bn ON lh.MaBN = bn.MaBN " +
                         "INNER JOIN tblBacSi bs ON lh.MaBS = bs.MaBS " +
                         "ORDER BY lh.NgayKham, lh.GioKham";
            dgvLichHen.DataSource = db.Execute(sql);
            dgvLichHen.Columns["MaBN"].Visible = false;
            dgvLichHen.Columns["MaBS"].Visible = false;
            dgvLichHen.Columns["MaLH"].HeaderText = "Mã LH";
            dgvLichHen.Columns["TenBN"].HeaderText = "Bệnh nhân";
            dgvLichHen.Columns["TenBS"].HeaderText = "Bác sĩ";
            dgvLichHen.Columns["NgayKham"].HeaderText = "Ngày khám";
            dgvLichHen.Columns["NgayKham"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvLichHen.Columns["GioKham"].HeaderText = "Giờ";
            dgvLichHen.Columns["LyDo"].HeaderText = "Lý do";
            dgvLichHen.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        void XoaTrang()
        {
            txtMaLH.Clear();
            txtLyDo.Clear();
            cboBenhNhan.SelectedIndex = -1;
            cboBacSi.SelectedIndex = -1;
            cboGioKham.SelectedIndex = -1;
            dtpNgayKham.Value = DateTime.Today;
            trangThai = LichHen.CHO_KHAM;
            lblTrangThai.Text = "Trạng thái: " + trangThai;
            txtMaLH.Enabled = true;
            txtMaLH.Focus();
        }

        LichHen LayThongTin()
        {
            if (txtMaLH.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập mã lịch hẹn!", "Thông báo");
                return null;
            }
            if (cboBenhNhan.SelectedIndex == -1 || cboBacSi.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân và bác sĩ!", "Thông báo");
                return null;
            }
            if (cboGioKham.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn giờ khám!", "Thông báo");
                return null;
            }
            LichHen lh = new LichHen();
            lh.MaLH = txtMaLH.Text.Trim();
            lh.MaBN = cboBenhNhan.SelectedValue.ToString().Trim();
            lh.MaBS = cboBacSi.SelectedValue.ToString().Trim();
            lh.NgayKham = dtpNgayKham.Value.Date;
            lh.GioKham = cboGioKham.Text;
            lh.LyDo = txtLyDo.Text.Trim();
            lh.TrangThai = trangThai;
            return lh;
        }

        bool KiemTraTrung(LichHen moi)
        {
            DataTable dt = db.Execute(string.Format(
                "SELECT * FROM tblLichHen WHERE MaBS = N'{0}'", moi.MaBS));
            foreach (DataRow row in dt.Rows)
            {
                LichHen khac = new LichHen();
                khac.MaLH = row["MaLH"].ToString().Trim();
                khac.MaBS = row["MaBS"].ToString().Trim();
                khac.NgayKham = (DateTime)row["NgayKham"];
                khac.GioKham = row["GioKham"].ToString();
                khac.TrangThai = row["TrangThai"].ToString();
                if (khac.MaLH == moi.MaLH) continue;              
                if (khac.TrangThai == LichHen.DA_HUY) continue;   
                if (moi.TrungLich(khac)) return true;
            }
            return false;
        }

        private void frmLichHen_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadDuLieu();
            XoaTrang();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            XoaTrang();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            LichHen lh = LayThongTin();
            if (lh == null) return;
            if (lh.NgayKham < DateTime.Today)
            {
                MessageBox.Show("Ngày khám không được trước ngày hôm nay!", "Thông báo");
                return;
            }
            try
            {
                DataTable dt = db.Execute(string.Format(
                    "SELECT * FROM tblLichHen WHERE MaLH = N'{0}'", lh.MaLH));
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Mã lịch hẹn đã tồn tại!", "Thông báo");
                    return;
                }
                if (KiemTraTrung(lh))
                {
                    MessageBox.Show("Bác sĩ đã có lịch hẹn vào " + lh.GioKham + " ngày " +
                        lh.NgayKham.ToString("dd/MM/yyyy") + ". Vui lòng chọn giờ khác!", "Trùng lịch");
                    return;
                }
                string sql = string.Format(
                    "INSERT INTO tblLichHen VALUES (N'{0}', N'{1}', N'{2}', '{3}', N'{4}', N'{5}', N'{6}')",
                    lh.MaLH, lh.MaBN, lh.MaBS, lh.NgayKham.ToString("yyyy-MM-dd"),
                    lh.GioKham, lh.LyDo, LichHen.CHO_KHAM);
                db.ExecuteNonQuery(sql);
                MessageBox.Show("Đặt lịch hẹn thành công!", "Thông báo");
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
            if (txtMaLH.Enabled)
            {
                MessageBox.Show("Hãy chọn lịch hẹn cần sửa trên lưới!", "Thông báo");
                return;
            }
            LichHen lh = LayThongTin();
            if (lh == null) return;
            try
            {
                if (KiemTraTrung(lh))
                {
                    MessageBox.Show("Bác sĩ đã có lịch hẹn vào giờ này. Vui lòng chọn giờ khác!", "Trùng lịch");
                    return;
                }
                string sql = string.Format(
                    "UPDATE tblLichHen SET MaBN = N'{1}', MaBS = N'{2}', NgayKham = '{3}', " +
                    "GioKham = N'{4}', LyDo = N'{5}' WHERE MaLH = N'{0}'",
                    lh.MaLH, lh.MaBN, lh.MaBS, lh.NgayKham.ToString("yyyy-MM-dd"), lh.GioKham, lh.LyDo);
                db.ExecuteNonQuery(sql);
                MessageBox.Show("Sửa lịch hẹn thành công!", "Thông báo");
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
            if (txtMaLH.Enabled)
            {
                MessageBox.Show("Hãy chọn lịch hẹn cần xóa trên lưới!", "Thông báo");
                return;
            }
            DialogResult kq = MessageBox.Show("Bạn có chắc muốn xóa lịch hẹn " + txtMaLH.Text + "?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.No) return;
            try
            {
                db.ExecuteNonQuery(string.Format(
                    "DELETE FROM tblLichHen WHERE MaLH = N'{0}'", txtMaLH.Text.Trim()));
                MessageBox.Show("Xóa thành công!", "Thông báo");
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

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvLichHen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvLichHen.Rows[e.RowIndex];
            txtMaLH.Text = r.Cells["MaLH"].Value.ToString().Trim();
            cboBenhNhan.SelectedValue = r.Cells["MaBN"].Value;
            cboBacSi.SelectedValue = r.Cells["MaBS"].Value;
            dtpNgayKham.Value = (DateTime)r.Cells["NgayKham"].Value;
            cboGioKham.SelectedIndex = LichHen.TimGio(r.Cells["GioKham"].Value.ToString());
            txtLyDo.Text = r.Cells["LyDo"].Value.ToString();
            trangThai = r.Cells["TrangThai"].Value.ToString();
            lblTrangThai.Text = "Trạng thái: " + trangThai;
            txtMaLH.Enabled = false;
        }

        private void btnTrangThai_Click(object sender, EventArgs e)
        {
            if (txtMaLH.Enabled)
            {
                MessageBox.Show("Hãy chọn lịch hẹn trên lưới trước!", "Thông báo");
                return;
            }
            Button btn = (Button)sender;
            switch (btn.Name)
            {
                case "btnChoKham":
                    trangThai = LichHen.CHO_KHAM;
                    break;
                case "btnDaKham":
                    trangThai = LichHen.DA_KHAM;
                    break;
                case "btnDaHuy":
                    trangThai = LichHen.DA_HUY;
                    break;
            }
            try
            {
                db.ExecuteNonQuery(string.Format(
                    "UPDATE tblLichHen SET TrangThai = N'{0}' WHERE MaLH = N'{1}'",
                    trangThai, txtMaLH.Text.Trim()));
                lblTrangThai.Text = "Trạng thái: " + trangThai;
                MessageBox.Show("Đã cập nhật trạng thái: " + trangThai, "Thông báo");
                LoadDuLieu();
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
    }
}
