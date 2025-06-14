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
    public partial class frmCapNhat : Form
    {
        private CapNhatBUS bus = new CapNhatBUS();
        private string chucVu;
        public frmCapNhat(string chucVu)
        {
            InitializeComponent();
            dgvCapNhat.Dock = DockStyle.Bottom;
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

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maBen = cboMaBen.Text.Trim();

            if (string.IsNullOrEmpty(maBen))
            {
                MessageBox.Show("Vui lòng chọn Mã Bến!");
                return;
            }

            // Kiểm tra trùng MaBen
            if (bus.CheckExists(maBen))
            {
                MessageBox.Show("Thông tin cập nhật cho Mã Bến này đã tồn tại!");
                return;
            }

            try
            {
                CapNhatDTO c = new CapNhatDTO
                {
                    MaBen = maBen,
                    TongXe = int.Parse(txtTongXe.Text),
                    SoXeThanhLy = int.Parse(txtSoXeThanhLy.Text),
                    SoXeHoatDong = int.Parse(txtSoXeHoatDong.Text),
                    SoXeDangSuaChua = int.Parse(txtSoXeDSC.Text)
                };

                if (bus.Insert(c))
                {
                    MessageBox.Show("Thêm thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void frmCapNhat_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadMaBenToComboBox();
        }
        private void LoadData()
        {
            dgvCapNhat.DataSource = bus.GetAll();
        }

        private void LoadMaBenToComboBox()
        {
            cboMaBen.DataSource = bus.GetAllMaBen();
            cboMaBen.DisplayMember = "MaBen";
            cboMaBen.ValueMember = "MaBen";
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maBen = cboMaBen.Text.Trim();

            if (!bus.CheckExists(maBen))
            {
                MessageBox.Show("Không tìm thấy thông tin để xóa!");
                return;
            }

            DialogResult r = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r == DialogResult.Yes)
            {
                if (bus.Delete(maBen))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maBen = cboMaBen.Text.Trim();

            if (!bus.CheckExists(maBen))
            {
                MessageBox.Show("Không tìm thấy thông tin để cập nhật!");
                return;
            }

            try
            {
                CapNhatDTO c = new CapNhatDTO
                {
                    MaBen = maBen,
                    TongXe = int.Parse(txtTongXe.Text),
                    SoXeThanhLy = int.Parse(txtSoXeThanhLy.Text),
                    SoXeHoatDong = int.Parse(txtSoXeHoatDong.Text),
                    SoXeDangSuaChua = int.Parse(txtSoXeDSC.Text)
                };

                if (bus.Update(c))
                {
                    MessageBox.Show("Cập nhật thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvCapNhat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                cboMaBen.Text = dgvCapNhat.Rows[i].Cells["MaBen"].Value.ToString();
                txtTongXe.Text = dgvCapNhat.Rows[i].Cells["TongXe"].Value.ToString();
                txtSoXeThanhLy.Text = dgvCapNhat.Rows[i].Cells["SoXeThanhLy"].Value.ToString();
                txtSoXeHoatDong.Text = dgvCapNhat.Rows[i].Cells["SoXeHoatDong"].Value.ToString();
                txtSoXeDSC.Text = dgvCapNhat.Rows[i].Cells["SoXeDangSuaChua"].Value.ToString();
            }
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
