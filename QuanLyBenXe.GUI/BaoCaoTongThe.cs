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

namespace QuanLyBenXe.GUI
{
    public partial class BaoCaoTongThe : Form
    {
        public BaoCaoTongThe()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            BaoCaoThongKeTableAdapter bc = new BaoCaoThongKeTableAdapter();
            DataTable thongke = bc.GetData();
            ReportDocument baocaothongke = new ReportDocument();
            baocaothongke.Load("D:\\BTL_LT.NET\\UngDungQuanLyBenXe\\QuanLyBenXe.GUI\\BaoCao.rpt");
            baocaothongke.SetDataSource(thongke);
            crystalReportViewerTK.ReportSource = baocaothongke;

        }
    }
}
