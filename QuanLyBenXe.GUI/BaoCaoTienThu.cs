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
using CrystalDecisions.Windows.Forms;
using QuanLyBenXe.GUI.BCTienTableAdapters;
using QuanLyBenXe.GUI.DataSet1TableAdapters;

namespace QuanLyBenXe.GUI
{
    public partial class BaoCaoTienThu : Form
    {
        public BaoCaoTienThu()
        {
            InitializeComponent();
        }

        private void crystalReportViewerTien_Load(object sender, EventArgs e)
        {
            TienThuNgayTableAdapter bc = new TienThuNgayTableAdapter();
            DataTable tien = bc.GetData();
            ReportDocument baocaotien = new ReportDocument();
            baocaotien.Load("D:\\BTL_LT.NET\\UngDungQuanLyBenXe\\QuanLyBenXe.GUI\\BaoCaoTienThuNgay.rpt");
            baocaotien.SetDataSource(tien);
           crystalReportViewerTien.ReportSource = baocaotien;
        }
    }
}
