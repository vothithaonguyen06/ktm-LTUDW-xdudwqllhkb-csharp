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
    public partial class frmDangNhap : Form
    {
        ThaotacCSDL db = new ThaotacCSDL();
        int soLanSai = 0;
        string strCnn = @"Data Source=.\SQLEXPRESS; Database=QLLichHen; Integrated Security = True";
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (txtTenDN.Text.Trim() == "" || txtMatKhau.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo");
                txtTenDN.Focus();
                return;
            }
            SqlConnection conn = new SqlConnection(strCnn);
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT HoTen, VaiTro FROM tblTaiKhoan " +
                                  "WHERE TenDN = @TenDN AND MatKhau = @MatKhau";
                cmd.Parameters.Add(new SqlParameter("@TenDN", SqlDbType.NVarChar, 20));
                cmd.Parameters.Add(new SqlParameter("@MatKhau", SqlDbType.NVarChar, 20));
                cmd.Parameters["@TenDN"].Value = txtTenDN.Text.Trim();
                cmd.Parameters["@MatKhau"].Value = txtMatKhau.Text;
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string hoTen = reader["HoTen"].ToString();
                    string vaiTro = reader["VaiTro"].ToString();
                    reader.Close();
                    conn.Close();

                    MessageBox.Show("Đăng nhập thành công! Xin chào " + hoTen + " (" + vaiTro + ")",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    soLanSai = 0;
                    this.Hide();
                    frmMain f = new frmMain(hoTen, vaiTro);
                    f.ShowDialog();
                    txtMatKhau.Clear();
                    this.Show();
                    txtMatKhau.Focus();
                }
                else
                {
                    reader.Close();
                    soLanSai++;
                    if (soLanSai >= 3)
                    {
                        MessageBox.Show("Bạn đã nhập sai 3 lần. Chương trình sẽ thoát!", "Thông báo");
                        Application.Exit();
                    }
                    else
                    {
                        MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu! Bạn còn " + (3 - soLanSai) + " lần thử.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMatKhau.Clear();
                        txtMatKhau.Focus();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo");
            }
            finally
            {
                conn.Close();
            }
        }

        private void chkHienMK_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienMK.Checked == true)
                txtMatKhau.PasswordChar = '\0';   
            else
                txtMatKhau.PasswordChar = '*';    
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }
    }
}
