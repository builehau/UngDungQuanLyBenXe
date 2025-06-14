using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;




namespace QuanLyBenXe.GUI
{
    public partial class frmHome : Form
    {
        private string chucVu;
        public frmHome(string chucVu)
        {
            InitializeComponent();
            this.chucVu = chucVu;
            PhanQuyenMenu();
        }
        private void PhanQuyenMenu()
        {
            if (chucVu.Trim().ToLower() == "staff")
            {
                // Nhân viên không được truy cập các chức năng quản lý cao cấp
              
                mnuNhanVien.Visible = false;
                mnuTaiKhoan.Visible = false;
                mnuPhanQuyen.Visible = false;
            }
            else if (chucVu.Trim().ToLower() == "driver")
            {
                // Tài xế bị hạn chế hầu hết quyền, chỉ được xem những gì cần thiết
             
                
                mnuNhanVien.Visible = false;
                mnuTaiKhoan.Visible = false;
                mnuPhanQuyen.Visible = false;
                mnuThongTinXe.Visible = false;
                mnuBaoCao.Visible = false;
                mnuDSXe.Enabled = false;
                mnuCapNhat.Enabled = false;

            }
            // Admin thì không cần hạn chế gì cả
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            new frmNhanVien(chucVu).ShowDialog();
        }

        private void mnuBenXe_Click(object sender, EventArgs e)
        {
            new frmBenXe(chucVu).ShowDialog();
        }

        private void mnuGioChay_Click(object sender, EventArgs e)
        {
            new frmGioChay(chucVu).ShowDialog();
        }

        private void mnuCapNhat_Click(object sender, EventArgs e)
        {
            new frmCapNhat(chucVu).ShowDialog();
        }

        private void mnuDSXe_Click(object sender, EventArgs e)
        {
            new frmDanhSachXe().ShowDialog();
        }

        private void mnuTaiXe_Click(object sender, EventArgs e)
        {
            new frmLaiXe(chucVu).ShowDialog();
        }

        private void mnuDSTuyenDuong_Click(object sender, EventArgs e)
        {
            new frmDanhSachTuyenDuong(chucVu).ShowDialog();
        }

        private void mnuLoaiXe_Click(object sender, EventArgs e)
        {
           new frmLoaiXe(chucVu).ShowDialog();
        }

        private void mnuThongTinXe_Click(object sender, EventArgs e)
        {
            new frmThongTinXe(chucVu).ShowDialog();
        }

        private void mnuTTTN_Click(object sender, EventArgs e)
        {
            new frmTienThuNgay(chucVu).ShowDialog();
        }

        private void mnThongKe_Click(object sender, EventArgs e)
        {
            new frmBaoCaoThongKe().ShowDialog();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult dangxuat = MessageBox.Show(
    "Bạn có chắc chắn muốn đăng xuất",
    "Thông báo",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

            if (dangxuat == DialogResult.Yes)
            {
                this.Hide();
                frmDangNhap dangNhap = new frmDangNhap();
                dangNhap.ShowDialog();
                Close();
            }
            else if (dangxuat == DialogResult.No)
            {
                MessageBox.Show("Ok, mời bạn tiếp tục sử dụng");
            }

        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            DialogResult thoat = MessageBox.Show(
         "Bạn có chắc chắn muốn thoát",
         "Thông báo",
         MessageBoxButtons.YesNo,
         MessageBoxIcon.Question);
            if (thoat == DialogResult.Yes)
            {
                Application.Exit();
            }
            else if (thoat == DialogResult.No)
                MessageBox.Show("Ok, mời bạn tiếp tục sử dụng");
            
        }

        private void mnuTaiKhoan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hiện trang không hoạt động!\nVui lòng quay lại sau!!!","Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }

        private void mnuPhanQuyen_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hiện trang không hoạt động!\nVui lòng quay lại sau!!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void mnuBaoCao_Click(object sender, EventArgs e)
        {

        }

        private void báoCáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmBaoCao().ShowDialog();
        }
    }
}
