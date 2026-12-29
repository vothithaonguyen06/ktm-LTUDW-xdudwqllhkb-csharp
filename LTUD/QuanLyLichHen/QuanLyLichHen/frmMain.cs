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
    public partial class frmMain : Form
    {
        string hoTen, vaiTro;
        string strCnn = @"Data Source=.\SQLEXPRESS; Database=QLLichHen; Integrated Security = True";
        public frmMain()
        {
            InitializeComponent();
        }

        public frmMain(string hoTen, string vaiTro)
        {
            InitializeComponent();
            this.hoTen = hoTen;
            this.vaiTro = vaiTro;
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            lblXinChao.Text = "Xin chào: " + hoTen + " (" + vaiTro +")";
        }

        private void btnKetNoi_Click(object sender, EventArgs e)
        {
            SqlConnection conn = null;
            StringBuilder sb = new StringBuilder();
            try
            {
                conn = new SqlConnection(strCnn);
                conn.Open();
                sb.Append("Kết quả kết nối CSDL: Thành công!\n");
                sb.Append("Server: " + conn.DataSource + "\n");
                sb.Append("Database: " + conn.Database + "\n");
                sb.Append("Trạng thái: " + conn.State.ToString());
            }
            catch (SqlException ex)
            {
                sb.Append("Kết quả kết nối CSDL: Thất bại!\n");
                sb.Append("Lỗi: " + ex.Message);
            }
            catch (Exception ex)
            {
                sb.Append("Kết quả kết nối CSDL: Thất bại!\n");
                sb.Append("Lỗi khác: " + ex.Message);
            }
            finally
            {
                if (conn != null) conn.Close();
            }
            lblKetQua.Text = sb.ToString();
        }

        private void btnBenhNhan_Click(object sender, EventArgs e)
        {
            frmBenhNhan f = new frmBenhNhan();
            f.ShowDialog();
        }

        private void btnBacSi_Click(object sender, EventArgs e)
        {
            frmBacSi f = new frmBacSi();
            f.ShowDialog();
        }

        private void btnLichHen_Click(object sender, EventArgs e)
        {
            frmLichHen f = new frmLichHen();
            f.ShowDialog();
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            frmBaoCao f = new frmBaoCao();
            f.ShowDialog();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
                this.Close();
        }
    }
}
