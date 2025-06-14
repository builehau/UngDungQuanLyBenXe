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
    public partial class frmDanhSachTuyenDuong : Form
    {
        DSTuyenDuongBUS bus = new DSTuyenDuongBUS();
        private string chucvu;
        public frmDanhSachTuyenDuong(string chucvu)
        {
            InitializeComponent();
            dgvDanhSachTuyenDuong.Dock = DockStyle.Bottom;
            LoadComboBoxBienSoXe();
            LoadDataGridView();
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
        private void LoadComboBoxBienSoXe()
        {
            cboBSX.DataSource = bus.GetAllBienSoXe();
            cboBSX.SelectedIndex = -1; // Không chọn giá trị ban đầu
        }

        private void LoadDataGridView()
        {
            dgvDanhSachTuyenDuong.DataSource = bus.GetAllDSTuyenDuong();
            dgvDanhSachTuyenDuong.Columns["BienSoXe"].HeaderText = "Biển Số Xe";
            dgvDanhSachTuyenDuong.Columns["MaTuyen"].HeaderText = "Mã Tuyến";
            dgvDanhSachTuyenDuong.Columns["TenTuyen"].HeaderText = "Tên Tuyến";
            dgvDanhSachTuyenDuong.Columns["ChieuDai"].HeaderText = "Chiều Dài (km)";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {

            try
            {
                string maTuyen = txtMTD.Text.Trim();

                if (bus.IsMaTuyenExists(maTuyen))
                {
                    MessageBox.Show("Mã tuyến đã tồn tại. Vui lòng nhập mã khác.");
                    return;
                }

                DSTuyenDuong td = new DSTuyenDuong()
                {
                    BienSoXe = cboBSX.Text,
                    MaTuyen = maTuyen,
                    TenTuyen = txtTTD.Text,
                    ChieuDai = int.Parse(txtChieuDai.Text)
                };

                if (bus.InsertDSTuyenDuong(td))
                {
                    MessageBox.Show("Thêm tuyến đường thành công!");
                    LoadDataGridView();
                }
                else
                {
                    MessageBox.Show("Thêm tuyến đường thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string maTuyenMoi = txtMTD.Text.Trim();
                string bienSoXe = cboBSX.Text.Trim();

                var danhSach = bus.GetAllDSTuyenDuong();
                var tuyenCu = danhSach.FirstOrDefault(t => t.BienSoXe == bienSoXe);
                if (tuyenCu != null && tuyenCu.MaTuyen != maTuyenMoi && bus.IsMaTuyenExists(maTuyenMoi))
                {
                    MessageBox.Show("Mã tuyến mới đã tồn tại. Vui lòng chọn mã khác.");
                    return;
                }

                DSTuyenDuong td = new DSTuyenDuong()
                {
                    BienSoXe = bienSoXe,
                    MaTuyen = maTuyenMoi,
                    TenTuyen = txtTTD.Text,
                    ChieuDai = int.Parse(txtChieuDai.Text)
                };

                if (bus.UpdateDSTuyenDuong(td))
                {
                    MessageBox.Show("Cập nhật tuyến đường thành công!");
                    LoadDataGridView();
                }
                else
                {
                    MessageBox.Show("Cập nhật tuyến đường thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string bienSoXe = cboBSX.Text;
                if (bus.DeleteDSTuyenDuong(bienSoXe))
                {
                    MessageBox.Show("Xóa tuyến đường thành công!");
                    LoadDataGridView();
                }
                else
                {
                    MessageBox.Show("Xóa tuyến đường thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            var result = bus.SearchDSTuyenDuong(keyword);
            dgvDanhSachTuyenDuong.DataSource = result;
        }

        private void dgvDanhSachTuyenDuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDanhSachTuyenDuong.Rows[e.RowIndex];
                cboBSX.Text = row.Cells["BienSoXe"].Value.ToString();
                txtMTD.Text = row.Cells["MaTuyen"].Value.ToString();
                txtTTD.Text = row.Cells["TenTuyen"].Value.ToString();
                txtChieuDai.Text = row.Cells["ChieuDai"].Value.ToString();
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadDataGridView();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            var result = bus.SearchDSTuyenDuong(keyword);
            dgvDanhSachTuyenDuong.DataSource = result;
        }
    }
}
