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
    public partial class frmBenXe : Form
    {
        private BenXeBUS bus = new BenXeBUS();
        private string chucVu;
        public frmBenXe(string chucVu)
        {
            InitializeComponent();
            dgvBenXe.Dock = DockStyle.Bottom;
            LoadData();
            this.chucVu = chucVu;
            PhanQuyen();
        }
        private void PhanQuyen()
        {
            if (chucVu == "driver")
            {
                btnSua.Enabled = false; // Thêm
                btnThem.Enabled = false; // Xóa
                btnXoa.Enabled = false; // Sửa
            }
        }
        private void LoadData()
        {
            dgvBenXe.DataSource = bus.GetAll();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var bx = new BenXeDTO
            {
                MaBen = txtMaBen.Text,
                TenBen = txtTenBen.Text,
                QuanLyLoai = txtLoai.Text,
                MaVung = txtMaVung.Text,
                DiaChi = txtDiaChi.Text,
                DienThoai = txtHotline.Text
            };

            if (bus.Trung(bx))
            {
                MessageBox.Show("Thông tin đã tồn tại, không thể thêm!");
                return;
            }

            if (bus.Add(bx))
                MessageBox.Show("Thêm thành công!");
            else
                MessageBox.Show("Thêm thất bại!");

            LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            BenXeDTO bx = new BenXeDTO
            {
                MaBen = txtMaBen.Text,
                TenBen = txtTenBen.Text,
                QuanLyLoai = txtLoai.Text,
                MaVung = txtMaVung.Text,
                DiaChi = txtDiaChi.Text,
                DienThoai = txtHotline.Text
            };
            if (bus.Update(bx)) LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (bus.Delete(txtMaBen.Text)) LoadData();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvBenXe.DataSource = bus.Search(txtTimKiem.Text);
        }

        private void dgvBenXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBenXe.Rows[e.RowIndex];

                txtMaBen.Text = row.Cells["MaBen"].Value?.ToString();
                txtTenBen.Text = row.Cells["TenBen"].Value?.ToString();
                txtLoai.Text = row.Cells["QuanLyLoai"].Value?.ToString();
                txtMaVung.Text = row.Cells["MaVung"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
                txtHotline.Text = row.Cells["DienThoai"].Value?.ToString();
            }
        }

        private void dgvBenXe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtHotline_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDiaChi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaVung_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLoai_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTenBen_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtMaBen_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            var bx = new BenXeDTO
            {
                MaBen = txtMaBen.Text,
                TenBen = txtTenBen.Text,
                QuanLyLoai = txtLoai.Text,
                MaVung = txtMaVung.Text,
                DiaChi = txtDiaChi.Text,
                DienThoai = txtHotline.Text
            };

            if (bus.Trung(bx))
            {
                MessageBox.Show("Thông tin đã tồn tại, không thể thêm!");
                return;
            }

            if (bus.Add(bx))
                MessageBox.Show("Thêm thành công!");
            else
                MessageBox.Show("Thêm thất bại!");

            LoadData();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

            BenXeDTO bx = new BenXeDTO
            {
                MaBen = txtMaBen.Text,
                TenBen = txtTenBen.Text,
                QuanLyLoai = txtLoai.Text,
                MaVung = txtMaVung.Text,
                DiaChi = txtDiaChi.Text,
                DienThoai = txtHotline.Text
            };
            if (bus.Update(bx)) LoadData();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (bus.Delete(txtMaBen.Text)) LoadData();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            dgvBenXe.DataSource = bus.Search(txtTimKiem.Text);
        }
    }
}
