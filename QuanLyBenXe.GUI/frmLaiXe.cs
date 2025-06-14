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
    public partial class frmLaiXe : Form
    {
        private LaiXeBUS bus = new LaiXeBUS();
        private string chucVu;
        public frmLaiXe(string chucVu)
        {
            InitializeComponent();
            this.chucVu = chucVu;
            dgvLaiXe.Dock = DockStyle.Bottom;

        }
       

        private void frmLaiXe_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadData();
            PhanQuyenTheoChucVu();
        }
        private void PhanQuyenTheoChucVu()
        {
            if (chucVu.Trim().ToLower() == "staff")
            {
                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
            }
            if (chucVu.Trim().ToLower() == "driver")
            {
                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
            }
        }
        private void LoadData()
        {
            dgvLaiXe.DataSource = bus.GetAll();
        }
        private void LoadComboBox()
        {
            cboBSX.DataSource = bus.GetDanhSachBienSoXe();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            LaiXeDTO lx = new LaiXeDTO
            {
                BienSoXe = cboBSX.Text,
                MaLaiXe = txtMaTX.Text,
                HoTen = txtTenTX.Text,
                DiaChi = txtDiaChi.Text,
                CaPhuTrach = txtCaPhuTrach.Text,
                TienLuong = decimal.Parse(txtTienLuong.Text),
                DienThoai = txtSDT.Text
            };

            if (bus.IsDuplicate(lx))
            {
                MessageBox.Show("Tài xế đã tồn tại (trùng mã hoặc số điện thoại).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (bus.Insert(lx))
            {
                MessageBox.Show("Thêm thành công");
                LoadData();
            }
            else
            {
                MessageBox.Show("Thêm thất bại");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            LaiXeDTO lx = new LaiXeDTO
            {
                BienSoXe = cboBSX.Text,
                MaLaiXe = txtMaTX.Text,
                HoTen = txtTenTX.Text,
                DiaChi = txtDiaChi.Text,
                CaPhuTrach = txtCaPhuTrach.Text,
                TienLuong = decimal.Parse(txtTienLuong.Text),
                DienThoai = txtSDT.Text
            };

            if (bus.Update(lx))
            {
                MessageBox.Show("Sửa thành công");
                LoadData();
            }
            else
                MessageBox.Show("Sửa thất bại");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maLX = txtMaTX.Text;

            if (bus.Delete(maLX))
            {
                MessageBox.Show("Xóa thành công");
                LoadData();
            }
            else
                MessageBox.Show("Xóa thất bại");
        }

        private void dgvLaiXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            if (index >= 0)
            {
                txtMaTX.Text = dgvLaiXe.Rows[index].Cells["MaLaiXe"].Value.ToString();
                txtTenTX.Text = dgvLaiXe.Rows[index].Cells["HoTen"].Value.ToString();
                txtDiaChi.Text = dgvLaiXe.Rows[index].Cells["DiaChi"].Value.ToString();
                txtCaPhuTrach.Text = dgvLaiXe.Rows[index].Cells["CaPhuTrach"].Value.ToString();
                txtTienLuong.Text = dgvLaiXe.Rows[index].Cells["TienLuong"].Value.ToString();
                txtSDT.Text = dgvLaiXe.Rows[index].Cells["DienThoai"].Value.ToString();
                cboBSX.Text = dgvLaiXe.Rows[index].Cells["BienSoXe"].Value.ToString();
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            List<LaiXeDTO> ketQua = bus.TimKiemLaiXe(tuKhoa);
            dgvLaiXe.DataSource = ketQua;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            List<LaiXeDTO> ketQua = bus.TimKiemLaiXe(tuKhoa);
            dgvLaiXe.DataSource = ketQua;
        }
    }
}
