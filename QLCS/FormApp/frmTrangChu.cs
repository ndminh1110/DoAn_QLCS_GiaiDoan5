using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLCS.FormApp
{
    public partial class frmTrangChu : Form
    {
        public frmTrangChu()
        {
            InitializeComponent();
        }

        private void mnuCS_Click(object sender, EventArgs e)
        {
            frmCaSi f = new frmCaSi();
            f.Show();
        }

        private void mnuBH_Click(object sender, EventArgs e)
        {
            frmBaiHat f = new frmBaiHat();
            f.Show();
        }

        private void mnuAlbum_Click(object sender, EventArgs e)
        {
            frmAlbum f = new frmAlbum();
            f.Show();
        }

        private void mnuShow_Click(object sender, EventArgs e)
        {
            frmShow f = new frmShow();
            f.Show();
        }

        private void mnuDT_Click(object sender, EventArgs e)
        {

        }

        private void mnuDN_Click(object sender, EventArgs e)
        {
            frmDangNhap f = new frmDangNhap();
            f.Show();
        }

        private void mnuDX_Click(object sender, EventArgs e)
        {
            frmDuyetStaff f = new frmDuyetStaff();
            f.Show();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void duyệtStaffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDuyetStaff f = new frmDuyetStaff();
            f.Show();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {

        }
    }
}
