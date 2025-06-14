using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBenXe.GUI
{
    public partial class frmBaoCao : Form
    {
        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void btnNV_Click(object sender, EventArgs e)
        {
            new BaoCaoNhanVien().ShowDialog();
        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            new BaoCaoTongThe().ShowDialog();
        }

        private void btnTT_Click(object sender, EventArgs e)
        {
            new BaoCaoTienThu().ShowDialog();
        }
    }
}
