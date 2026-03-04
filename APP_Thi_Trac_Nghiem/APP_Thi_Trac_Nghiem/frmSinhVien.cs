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
    public partial class frmSinhVien : Form
    {
        private string _maHocSinh;
        private string _hoTenHocSinh;
        public frmSinhVien(string maHocSinh, string hoTenHocSinh)
        {
            _maHocSinh = maHocSinh;
            _hoTenHocSinh = hoTenHocSinh;

            InitializeComponent();
            this.FormClosing += FrmSinhVien_FormClosing;
            this.btnVaoThi.Click += BtnVaoThi_Click;
            this.btnDangXuat.Click += BtnDangXuat_Click;
            this.btnThongTinSinhVien.Click += BtnThongTinSinhVien_Click;
         

        }

      

        private void BtnThongTinSinhVien_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"Mã số sinh viên: {_maHocSinh}\nHọ tên: {_hoTenHocSinh}",
                "Thông tin Sinh viên",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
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

        private void BtnVaoThi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this._maHocSinh) || string.IsNullOrEmpty(this._hoTenHocSinh))
            {
                MessageBox.Show("Thông tin người dùng chưa được tải. Vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // Truyền _maHocSinh (tương đương MaND) và _hoTenHocSinh vào constructor
            frmNhapThongTinThi thiForm = new frmNhapThongTinThi(this._maHocSinh, this._hoTenHocSinh);

            // 3. Hiển thị form
            thiForm.Show();
        }

        private void FrmSinhVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát ứng dụng?", "Thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
