using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace QuanLyLichHen
{
    public partial class frmBaoCao : Form
    {
        ThaotacCSDL db = new ThaotacCSDL();
        ReportViewer rpvLichHen = new ReportViewer();

        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            rpvLichHen.Dock = DockStyle.Fill;
            pnlBaoCao.Controls.Add(rpvLichHen);
            cboTrangThai.Items.Add("Tất cả");
            cboTrangThai.Items.Add(LichHen.CHO_KHAM);
            cboTrangThai.Items.Add(LichHen.DA_KHAM);
            cboTrangThai.Items.Add(LichHen.DA_HUY);
            cboTrangThai.SelectedIndex = 0;
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDenNgay.Value = dtpTuNgay.Value.AddMonths(1).AddDays(-1);
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày phải nhỏ hơn hoặc bằng Đến ngày!", "Thông báo");
                return;
            }
            string sql = string.Format(
                "SELECT lh.MaLH, bn.TenBN, bs.TenBS, lh.NgayKham, lh.GioKham, lh.LyDo, lh.TrangThai " +
                "FROM tblLichHen lh " +
                "INNER JOIN tblBenhNhan bn ON lh.MaBN = bn.MaBN " +
                "INNER JOIN tblBacSi bs ON lh.MaBS = bs.MaBS " +
                "WHERE lh.NgayKham BETWEEN '{0}' AND '{1}'",
                dtpTuNgay.Value.ToString("yyyy-MM-dd"), dtpDenNgay.Value.ToString("yyyy-MM-dd"));
            if (cboTrangThai.Text != "Tất cả")
                sql += string.Format(" AND lh.TrangThai = N'{0}'", cboTrangThai.Text);
            sql += " ORDER BY lh.NgayKham, lh.GioKham";
            try
            {
                DataTable dt = db.Execute(sql);
                if (dt.Rows.Count == 0)
                    MessageBox.Show("Không có lịch hẹn nào phù hợp!", "Thông báo");
                rpvLichHen.LocalReport.ReportEmbeddedResource = "QuanLyLichHen.rptLichHen.rdlc";
                rpvLichHen.LocalReport.DataSources.Clear();
                rpvLichHen.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", dt));
                rpvLichHen.RefreshReport();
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
    }
}
