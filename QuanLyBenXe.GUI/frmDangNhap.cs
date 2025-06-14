using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyBenXe.BUS;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.GUI
{
    public partial class frmDangNhap : Form
    {
        TaiKhoanBUS bus = new TaiKhoanBUS();

        public frmDangNhap()
        {
            InitializeComponent();
            this.AcceptButton = btnDangNhap;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            TaiKhoanDTO tk = bus.DangNhap(username, password);

            if (username.Trim() == "")
            { MessageBox.Show("Vui lòng nhập tên tài khoản", "Thông báo"); 
            }
            else if (password.Trim() == "")
            { MessageBox.Show("Vui lòng nhập mật khẩu", "Thông báo"); }
            else if (tk != null)
            {
                string chucVu = bus.LayChucVu(tk.ID_Quyen);

                MessageBox.Show("Đăng nhập thành công với quyền: " + chucVu, "Thông báo");

                frmHome home = new frmHome(chucVu);
                this.Hide();
                home.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
