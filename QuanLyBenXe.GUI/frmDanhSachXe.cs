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
    public partial class frmDanhSachXe : Form
    {
        private DanhSachXeBUS bus = new DanhSachXeBUS();
        public frmDanhSachXe()
        {
            InitializeComponent();
            dgvDanhSachXe.Dock = DockStyle.Bottom;
        }

        private void frmDanhSachXe_Load(object sender, EventArgs e)
        {
            dgvDanhSachXe.DataSource = bus.GetAll();
            cboMB.DataSource = bus.GetMaBenList();
            cboMB.DisplayMember = "MaBen";
            cboMB.ValueMember = "MaBen";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                DanhSachXeDTO xe = new DanhSachXeDTO
                {
                    BienSoXe = txtBSX.Text,
                    MaBen = cboMB.SelectedValue.ToString(),
                    TenTuyen = txtTT.Text,
                    SoCa = int.Parse(txtSC.Text)
                };

                if (bus.Insert(xe))
                {
                    MessageBox.Show("Thêm thành công");
                    dgvDanhSachXe.DataSource = bus.GetAll();
                }
                else
                    MessageBox.Show("Thêm thất bại hoặc biển số đã tồn tại");
            }
            catch (Exception ex)
            { MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DanhSachXeDTO xe = new DanhSachXeDTO
            {
                BienSoXe = txtBSX.Text,
                MaBen = cboMB.SelectedValue.ToString(),
                TenTuyen = txtTT.Text,
                SoCa = int.Parse(txtSC.Text)
            };

            if (bus.Update(xe))
            {
                MessageBox.Show("Sửa thành công");
                dgvDanhSachXe.DataSource = bus.GetAll();
            }
            else
                MessageBox.Show("Sửa thất bại");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (bus.Delete(txtBSX.Text))
            {
                MessageBox.Show("Xóa thành công");
                dgvDanhSachXe.DataSource = bus.GetAll();
            }
            else
                MessageBox.Show("Xóa thất bại");
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvDanhSachXe.DataSource = bus.Search(txtTimKiem.Text);
        }

        private void dgvDanhSachXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSachXe.Rows[e.RowIndex];
                txtBSX.Text = row.Cells["BienSoXe"].Value.ToString();
                cboMB.SelectedValue = row.Cells["MaBen"].Value.ToString();
                txtTT.Text = row.Cells["TenTuyen"].Value.ToString();
                txtSC.Text = row.Cells["SoCa"].Value.ToString();
            }
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            DanhSachXeDTO xe = new DanhSachXeDTO
            {
                BienSoXe = txtBSX.Text,
                MaBen = cboMB.SelectedValue.ToString(),
                TenTuyen = txtTT.Text,
                SoCa = int.Parse(txtSC.Text)
            };

            if (bus.Insert(xe))
            {
                MessageBox.Show("Thêm thành công");
                dgvDanhSachXe.DataSource = bus.GetAll();
            }
            else
                MessageBox.Show("Thêm thất bại hoặc biển số đã tồn tại");
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            DanhSachXeDTO xe = new DanhSachXeDTO
            {
                BienSoXe = txtBSX.Text,
                MaBen = cboMB.SelectedValue.ToString(),
                TenTuyen = txtTT.Text,
                SoCa = int.Parse(txtSC.Text)
            };

            if (bus.Update(xe))
            {
                MessageBox.Show("Sửa thành công");
                dgvDanhSachXe.DataSource = bus.GetAll();
            }
            else
                MessageBox.Show("Sửa thất bại");
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (bus.Delete(txtBSX.Text))
            {
                MessageBox.Show("Xóa thành công");
                dgvDanhSachXe.DataSource = bus.GetAll();
            }
            else
                MessageBox.Show("Xóa thất bại");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            dgvDanhSachXe.DataSource = bus.GetAll();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            dgvDanhSachXe.DataSource = bus.Search(txtTimKiem.Text);
        }
    }
}
