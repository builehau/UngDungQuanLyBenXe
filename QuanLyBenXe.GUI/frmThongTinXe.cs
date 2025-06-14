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
    public partial class frmThongTinXe : Form
    {
        private string chucvu;
        ThongTinXeBUS bus = new ThongTinXeBUS();

        public frmThongTinXe(string chucvu)
        {
            InitializeComponent();
            LoadData();
            dataGridView1.Dock = DockStyle.Bottom;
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

        void LoadData()
        {
            dataGridView1.DataSource = bus.GetAll();

            cboBSX.DataSource = bus.GetBienSoXeList();
            cboBSX.SelectedIndex = -1;
        }

        private void frmThongTinXe_Load(object sender, EventArgs e)
        {

           
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var xe = new ThongTinXeDTO
            {
                BienSoXe = cboBSX.Text,
                HangSX = txtHSX.Text,
                GiaVe = decimal.Parse(txtGiaVe.Text),
                NgayMua = dtpNgayMua.Value,
                NgayCapNhat = dtpNgayCN.Value,
                SoNgaySuaChua = int.Parse(txtSNSC.Text),
                TienBaoDuong = decimal.Parse(txtTBD.Text),
                SoLanHong = int.Parse(txtSLH.Text)
            };

            if (bus.Insert(xe))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            var xe = new ThongTinXeDTO
            {
                BienSoXe = cboBSX.Text,
                HangSX = txtHSX.Text,
                GiaVe = decimal.Parse(txtGiaVe.Text),
                NgayMua = dtpNgayMua.Value,
                NgayCapNhat = dtpNgayCN.Value,
                SoNgaySuaChua = int.Parse(txtSNSC.Text),
                TienBaoDuong = decimal.Parse(txtTBD.Text),
                SoLanHong = int.Parse(txtSLH.Text)
            };

            if (bus.Update(xe))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (bus.Delete(cboBSX.Text))
            {
                MessageBox.Show("Xóa thành công!");
                LoadData();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                cboBSX.Text = dataGridView1.Rows[i].Cells["BienSoXe"].Value.ToString();
                txtHSX.Text = dataGridView1.Rows[i].Cells["HangSX"].Value.ToString();
                txtGiaVe.Text = dataGridView1.Rows[i].Cells["GiaVe"].Value.ToString();
                dtpNgayMua.Value = DateTime.Parse(dataGridView1.Rows[i].Cells["NgayMua"].Value.ToString());
                dtpNgayCN.Value = DateTime.Parse(dataGridView1.Rows[i].Cells["NgayCapNhat"].Value.ToString());
                txtSNSC.Text = dataGridView1.Rows[i].Cells["SoNgaySuaChua"].Value.ToString();
                txtTBD.Text = dataGridView1.Rows[i].Cells["TienBaoDuong"].Value.ToString();
                txtSLH.Text = dataGridView1.Rows[i].Cells["SoLanHong"].Value.ToString();
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
