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
    public partial class frmLoaiXe : Form
    {
        LoaiXeBUS bus = new LoaiXeBUS();
        private string chucvu;
        public frmLoaiXe(string chucvu)
        {
            InitializeComponent();
            dgvLoaiXe.Dock = DockStyle.Bottom;
            this.chucvu = chucvu;
            PhanQuyen();
        }
        private void PhanQuyen()
        {
            if (chucvu == "driver")
            {
                btnSua.Enabled = false; // Thêm
                btnThem.Enabled = false; // Xóa
                btnXoa.Enabled = false; // Sửa
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            LoaiXeDTO lx = new LoaiXeDTO
            {
                BienSoXe = cboBSX.Text,
                GiaVe = decimal.Parse(txtGiaVe.Text),
                XepLoai = txtXepLoai.Text,
                SoCho = int.Parse(txtSoCho.Text)
            };

            if (bus.Add(lx))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }
        }

        private void dgvLoaiXe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmLoaiXe_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBienSoXe();
        }

        private void LoadData()
        {
            dgvLoaiXe.DataSource = bus.GetAll();
        }

        private void LoadComboBienSoXe()
        {
            cboBSX.DataSource = bus.GetBienSoXeList();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {

            LoaiXeDTO lx = new LoaiXeDTO
            {
                BienSoXe = cboBSX.Text,
                GiaVe = decimal.Parse(txtGiaVe.Text),
                XepLoai = txtXepLoai.Text,
                SoCho = int.Parse(txtSoCho.Text)
            };

            if (bus.Update(lx))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string bienSo = cboBSX.Text;
            if (bus.Delete(bienSo))
            {
                MessageBox.Show("Xóa thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Xóa thất bại!");
            }
        }

        private void dgvLoaiXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            if (index >= 0)
            {
                cboBSX.Text = dgvLoaiXe.Rows[index].Cells["BienSoXe"].Value.ToString();
                txtGiaVe.Text = dgvLoaiXe.Rows[index].Cells["GiaVe"].Value.ToString();
                txtXepLoai.Text = dgvLoaiXe.Rows[index].Cells["XepLoai"].Value.ToString();
                txtSoCho.Text = dgvLoaiXe.Rows[index].Cells["SoCho"].Value.ToString();
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
