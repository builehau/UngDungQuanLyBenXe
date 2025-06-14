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
    public partial class frmGioChay : Form
    {
        private string chucvu;
        GioChayBUS bus = new GioChayBUS();
        public frmGioChay(string chucvu)
        {
            InitializeComponent();
            dgvGioChay.Dock = DockStyle.Bottom;
            LoadData();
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

        private void LoadData()
        {
            dgvGioChay.DataSource = bus.GetAll();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            GioChayDTO gc = new GioChayDTO
            {
                BienSoXe = txtBienSoXe.Text,
                TGKhoiHanh = DateTime.Parse(txtTGKH.Text),
                TGKetThuc = DateTime.Parse(txtTGKT.Text),
                TGCapNhat = DateTime.Parse(txtTGCN.Text)
            };

            if (bus.Insert(gc))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvGioChay.CurrentRow != null)
            {
                GioChayDTO gc = new GioChayDTO
                {
                    ID = Convert.ToInt32(dgvGioChay.CurrentRow.Cells["ID"].Value),
                    BienSoXe = txtBienSoXe.Text,
                    TGKhoiHanh = DateTime.Parse(txtTGKH.Text),
                    TGKetThuc = DateTime.Parse(txtTGKT.Text),
                    TGCapNhat = DateTime.Parse(txtTGCN.Text)
                };

                if (bus.Update(gc))
                {
                    MessageBox.Show("Sửa thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Sửa thất bại!");
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

            if (dgvGioChay.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvGioChay.CurrentRow.Cells["ID"].Value);
                if (bus.Delete(id))
                {
                    MessageBox.Show("Xoá thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Xoá thất bại!");
                }
            }
        }

        private void dgvGioChay_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvGioChay.Rows[e.RowIndex];
                txtBienSoXe.Text = row.Cells["BienSoXe"].Value.ToString();
                txtTGKH.Text = Convert.ToDateTime(row.Cells["TGKhoiHanh"].Value).ToString("yyyy-MM-dd HH:mm");
                txtTGKT.Text = Convert.ToDateTime(row.Cells["TGKetThuc"].Value).ToString("yyyy-MM-dd HH:mm");
                txtTGCN.Text = Convert.ToDateTime(row.Cells["TGCapNhat"].Value).ToString("yyyy-MM-dd HH:mm");
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
