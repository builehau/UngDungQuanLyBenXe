using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyBenXe.BUS;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.GUI
{
    public partial class frmTienThuNgay : Form
    {
        TienThuNgayBUS bus = new TienThuNgayBUS();

        private string chucVu;
        public frmTienThuNgay(string chucvu)
        {
            InitializeComponent();
            this.chucVu = chucvu;
            PhanQuyen();
            dgvTienThuDuocTrongNgay.Dock = DockStyle.Right;
            
        }

        private void PhanQuyen()
        {
            if (chucVu == "staff")
            {
                button1.Enabled = false; // Thêm
                button2.Enabled = false; // Xóa
                button3.Enabled = false; // Sửa
            }
        }

        private void frmTienThuNgay_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadData();
        }
        private void LoadData()
        {
            dgvTienThuDuocTrongNgay.DataSource = bus.GetAll();
        }

        private void LoadComboBox()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT BienSoXe FROM DanhSachXe", new SqlConnection("Data Source=builehau;Initial Catalog=AppQuanLyBenXe_DB;Integrated Security=True;"));
            DataTable dt = new DataTable();
            da.Fill(dt);
            cboBSX.DataSource = dt;
            cboBSX.DisplayMember = "BienSoXe";
            cboBSX.ValueMember = "BienSoXe";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var dto = new TienThuNgayDTO
            {
                BienSoXe = cboBSX.Text,
                NgayHoatDong = dtpNHD.Value,
                TongThu = decimal.Parse(txtTongThu.Text),
                DuToan = decimal.Parse(txtDuToan.Text),
                Thue = decimal.Parse(txtThue.Text)
            };

            if (bus.Insert(dto))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var dto = new TienThuNgayDTO
            {
                BienSoXe = cboBSX.Text,
                NgayHoatDong = dtpNHD.Value,
                TongThu = decimal.Parse(txtTongThu.Text),
                DuToan = decimal.Parse(txtDuToan.Text),
                Thue = decimal.Parse(txtThue.Text)
            };

            if (bus.Update(dto))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (bus.Delete(cboBSX.Text, dtpNHD.Value))
            {
                MessageBox.Show("Xóa thành công!");
                LoadData();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dgvTienThuDuocTrongNgay.DataSource = bus.Search(txtTimKiem.Text);
        }

        private void dgvTienThuDuocTrongNgay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTienThuDuocTrongNgay.Rows[e.RowIndex];

                cboBSX.Text = row.Cells["BienSoXe"].Value?.ToString();
                dtpNHD.Value = Convert.ToDateTime(row.Cells["NgayHoatDong"].Value);
                txtTongThu.Text = row.Cells["TongThu"].Value?.ToString();
                txtDuToan.Text = row.Cells["DuToan"].Value?.ToString();
                txtThue.Text = row.Cells["Thue"].Value?.ToString();
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnBC_Click(object sender, EventArgs e)
        {
            new BaoCaoTienThu().ShowDialog();
        }
    }
}
