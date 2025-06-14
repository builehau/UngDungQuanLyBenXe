using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using QuanLyBenXe.GUI.BaoCaoThongKeTableAdapters;
using QuanLyBenXe.GUI.DataSet1TableAdapters;

namespace QuanLyBenXe.GUI
{
    public partial class BaoCaoNhanVien : Form
    {
        public BaoCaoNhanVien()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
           NhanVienTableAdapter bc = new NhanVienTableAdapter();
            DataTable nhanvien = bc.GetData();
            ReportDocument baocaonhavien = new ReportDocument();
            baocaonhavien.Load("D:\\BTL_LT.NET\\UngDungQuanLyBenXe\\QuanLyBenXe.GUI\\BaoCaoNV.rpt");
            baocaonhavien.SetDataSource(nhanvien);
            crystalReportViewerNV.ReportSource = baocaonhavien;
        }
    }
}
