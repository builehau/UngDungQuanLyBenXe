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
    public partial class frmNhanVien : Form
    {
        NhanVienBUS nvBUS = new NhanVienBUS();
        PhanQuyenBUS pqBUS = new PhanQuyenBUS();
        private string chucvu;
        public frmNhanVien(string chucvu)
        {
            InitializeComponent();
            LoadPhanQuyenToComboBox();
            LoadNhanVienToGrid();
            dgvNhanVien.Dock = DockStyle.Bottom;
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
        private void LoadPhanQuyenToComboBox()
        {
            List<PhanQuyenDTO> listPQ = pqBUS.GetAllPhanQuyen();
            cboMaQ.DataSource = listPQ;
            cboMaQ.DisplayMember = "ChucVu"; // Hiển thị chức vụ
            cboMaQ.ValueMember = "ID";       // Giá trị là ID (khóa chính)
        }

        private void LoadNhanVienToGrid()
        {
            dgvNhanVien.DataSource = nvBUS.GetAllNhanVien();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            NhanVienDTO nv = new NhanVienDTO
            {
                MaNV = txtMaNV.Text.Trim(),
                TenNV = txtTenNV.Text.Trim(),
                Sdt = txtSDT.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                MaQuyen = Convert.ToInt32(cboMaQ.SelectedValue)
            };

            if (nvBUS.KiemTraTrung(nv))
            {
                MessageBox.Show("Mã NV, số điện thoại hoặc email đã tồn tại. Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nvBUS.ThemNhanVien(nv))
            {
                MessageBox.Show("Thêm nhân viên thành công.");
                LoadNhanVienToGrid();
            }
            else
            {
                MessageBox.Show("Thêm nhân viên thất bại.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow != null)
            {
                NhanVienDTO nv = new NhanVienDTO
                {
                    ID = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["ID"].Value),
                    MaNV = txtMaNV.Text.Trim(),
                    TenNV = txtTenNV.Text.Trim(),
                    Sdt = txtSDT.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    MaQuyen = Convert.ToInt32(cboMaQ.SelectedValue)
                };

                if (nvBUS.SuaNhanVien(nv))
                {
                    MessageBox.Show("Cập nhật nhân viên thành công.");
                    LoadNhanVienToGrid();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại.");
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["ID"].Value);
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    if (nvBUS.XoaNhanVien(id))
                    {
                        MessageBox.Show("Xóa thành công.");
                        LoadNhanVienToGrid();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại.");
                    }
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            if (!string.IsNullOrEmpty(keyword))
            {
                dgvNhanVien.DataSource = nvBUS.TimKiemNhanVien(keyword);
            }
            else
            {
                LoadNhanVienToGrid();
            }
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // đảm bảo không click vào header
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                txtMaNV.Text = row.Cells["MaNV"].Value?.ToString();
                txtTenNV.Text = row.Cells["TenNV"].Value?.ToString();
                txtSDT.Text = row.Cells["Sdt"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                cboMaQ.SelectedValue = row.Cells["MaQuyen"].Value;
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadNhanVienToGrid();
        }

        private void btnBC_Click(object sender, EventArgs e)
        {
            new BaoCaoNhanVien().ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            if (!string.IsNullOrEmpty(keyword))
            {
                dgvNhanVien.DataSource = nvBUS.TimKiemNhanVien(keyword);
            }
            else
            {
                LoadNhanVienToGrid();
            }
        }
    }
}
