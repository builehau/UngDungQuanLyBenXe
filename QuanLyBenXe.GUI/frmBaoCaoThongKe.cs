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
using ClosedXML.Excel;
using QuanLyBenXe.BUS;
using QuanLyBenXe.DTO;
using Excel = Microsoft.Office.Interop.Excel;

namespace QuanLyBenXe.GUI
{
    public partial class frmBaoCaoThongKe : Form
    {
        private BaoCaoThongKeBUS baoCaoBUS = new BaoCaoThongKeBUS();
        public frmBaoCaoThongKe()
        {
            InitializeComponent();
            dgvBaoCao.Dock = DockStyle.Bottom;
            //dgvBaoCao.Dock = DockStyle.Fill;
        }

        private void frmBaoCaoThongKe_Load(object sender, EventArgs e)
        {
            List<BaoCaoThongKeDTO> danhSach = baoCaoBUS.LayTatCaBaoCao();
            dgvBaoCao.DataSource = danhSach;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            List<BaoCaoThongKeDTO> danhSachBaoCao = baoCaoBUS.LayBaoCao(tuNgay, denNgay);

            dgvBaoCao.DataSource = danhSachBaoCao;
        }
        

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvBaoCao.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Excel.Application excelApp = new Excel.Application();
            excelApp.Application.Workbooks.Add(Type.Missing);
            Excel._Worksheet worksheet = null;
            worksheet = excelApp.ActiveSheet;
            worksheet.Name = "BaoCaoThongKe";

            // Tiêu đề cột
            for (int i = 1; i < dgvBaoCao.Columns.Count + 1; i++)
            {
                worksheet.Cells[1, i] = dgvBaoCao.Columns[i - 1].HeaderText;
            }

            // Dữ liệu hàng
            for (int i = 0; i < dgvBaoCao.Rows.Count; i++)
            {
                for (int j = 0; j < dgvBaoCao.Columns.Count; j++)
                {
                    worksheet.Cells[i + 2, j + 1] = dgvBaoCao.Rows[i].Cells[j].Value?.ToString();
                }
            }

            // Hiển thị Excel
            excelApp.Visible = true;
        }
      
        private void btnLoad_Click(object sender, EventArgs e)
        {

            List<BaoCaoThongKeDTO> danhSach = baoCaoBUS.LayTatCaBaoCao();
            dgvBaoCao.DataSource = danhSach;
        }
       
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnBC_Click(object sender, EventArgs e)
        {
            new BaoCaoTongThe().ShowDialog();
        }

        private void dgvBaoCao_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}