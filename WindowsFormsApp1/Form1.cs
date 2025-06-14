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
using WindowsFormsApp1.DataSet1TableAdapters;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            BaoCaoThongKeTableAdapter tk = new BaoCaoThongKeTableAdapter();
            DataTable thongke = tk.GetData();
            ReportDocument baocaothongke = new ReportDocument();
            baocaothongke.Load("D:\\BTL_LT.NET\\UngDungQuanLyBenXe\\WindowsFormsApp1\\CrystalReport2.rpt");
            baocaothongke.SetDataSource(thongke);
            crystalReportViewer1.ReportSource = baocaothongke;
        }
    }
}
