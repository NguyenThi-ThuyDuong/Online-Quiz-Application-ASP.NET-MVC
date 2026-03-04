using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APP_Thi_Trac_Nghiem
{
    public partial class frmMainAdmin : Form
    {
        public frmMainAdmin()
        {
            InitializeComponent();
            this.FormClosing += FrmMainAdmin_FormClosing;
            this.btnQLTaiKhoan.Click += BtnQLTaiKhoan_Click;
            this.btnMonHoc.Click += BtnMonHoc_Click;
            this.btnDeThi.Click += BtnDeThi_Click;

            this.btnDangXuat.Click += BtnDangXuat_Click;
            this.btnThemTaiKhoan.Click += BtnThemTaiKhoan_Click;
            this.btnLichThi.Click += BtnLichThi_Click;
        }
        private void BtnLichThi_Click(object sender, EventArgs e)
        {
            frmQuanLyLichThi f = new frmQuanLyLichThi();
            f.ShowDialog();
        }

        private void BtnThemTaiKhoan_Click(object sender, EventArgs e)
        {
            frmThemTaiKhoan f = new frmThemTaiKhoan();
            f.ShowDialog();


        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult dg = MessageBox.Show(
         "Bạn có muốn đăng xuất không?",
         "Xác nhận",
         MessageBoxButtons.YesNo,
         MessageBoxIcon.Question);

            if (dg == DialogResult.Yes)
            {
                this.Hide();
                frmDangNhap f = new frmDangNhap();
                f.ShowDialog();

            }

        }



        private void BtnDeThi_Click(object sender, EventArgs e)
        {
            frmQuanLyLDeThi f = new frmQuanLyLDeThi();
            f.ShowDialog();
        }

        private void BtnMonHoc_Click(object sender, EventArgs e)
        {
            frmQuanLyMonHoc f = new frmQuanLyMonHoc();
            f.ShowDialog();


        }

        private void BtnQLTaiKhoan_Click(object sender, EventArgs e)
        {
            frmQuanLyTaiKhoan f = new frmQuanLyTaiKhoan();
            f.ShowDialog();


        }

        private void FrmMainAdmin_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dg = MessageBox.Show(
        "Bạn có chắc muốn thoát ứng dụng?",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (dg == DialogResult.No)
                e.Cancel = true;
        }
    }
}
