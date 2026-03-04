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
    public partial class frmMainGiangVien : Form
    {

        private string _maGiaoVien;
        private string _hoTenGiaoVien;
        public frmMainGiangVien(string maND, string hoTen)
        {
            _maGiaoVien = maND;
            _hoTenGiaoVien = hoTen;
            InitializeComponent();
            this.FormClosing += FrmMainGiangVien_FormClosing;
            this.btnDangXuat.Click += BtnDangXuat_Click;
            this.btnQLCauHoi.Click += BtnQLCauHoi_Click;
            this.btnKetQua.Click += BtnKetQua_Click;
            this.btnThongTinGiangVien.Click += BtnThongTinGiangVien_Click;
            this.btnDeThi.Click += BtnDeThi_Click;
            this.btnMonHoc.Click += BtnMonHoc_Click;
            this.btnLichThi.Click += BtnLichThi_Click;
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
        private void BtnLichThi_Click(object sender, EventArgs e)
        {
            frmQuanLyLichThi f = new frmQuanLyLichThi();
            f.ShowDialog();
        }
        private void BtnThongTinGiangVien_Click(object sender, EventArgs e)
        {
            // Hiển thị thông tin giáo viên đã được lưu trữ trong biến thành viên
            MessageBox.Show(
                $"Mã giáo viên: {_maGiaoVien}\nHọ tên: {_hoTenGiaoVien}",
                "Thông tin Giáo viên",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void BtnKetQua_Click(object sender, EventArgs e)
        {
            frmXemKetQua f = new frmXemKetQua(_maGiaoVien, _hoTenGiaoVien);
            
            f.ShowDialog();
          


        }

        private void BtnQLCauHoi_Click(object sender, EventArgs e)
        {
            frmQuanLyCauHoi f = new frmQuanLyCauHoi(_maGiaoVien, _hoTenGiaoVien);
            f.ShowDialog();
            
        }


        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
               MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                frmDangNhap login = new frmDangNhap();
                login.Show();
            }
        }

        private void FrmMainGiangVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát ứng dụng?", "Thoát",
                 MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            FrmBaoCaoThi frmBaoCaoThi = new FrmBaoCaoThi();
            frmBaoCaoThi.ShowDialog();
        }
    }
}
