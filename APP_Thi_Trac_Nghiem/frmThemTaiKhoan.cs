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
    public partial class frmThemTaiKhoan : Form
    {
        public frmThemTaiKhoan()
        {
            InitializeComponent();
            this.btnThemSinhVien.Click += BtnThemSinhVien_Click;
            this.btnThemGiangVien.Click += BtnThemGiangVien_Click;
            this.btnDangKy.Click += BtnDangKy_Click;
            this.btnHuy.Click += BtnHuy_Click;
            this.Load += FrmThemTaiKhoan_Load;
            this.btnTrangChu.Click += BtnTrangChu_Click;
        }

        private void BtnTrangChu_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void FrmThemTaiKhoan_Load(object sender, EventArgs e)
        {
            DB_TaiKhoan db = new DB_TaiKhoan();

            // Load Lớp
            DataTable dkhoa = db.loadKhoa();
           cboKhoa.DataSource = dkhoa;
           cboKhoa.DisplayMember = "TenKhoa"; // tên hiển thị
           cboKhoa.ValueMember = "MaKhoa";     // giá trị thực

            DataTable dtVaiTro = db.loadVaiTro();

            cboVaiTro.DataSource = dtVaiTro;
            cboVaiTro.DisplayMember = "TenVaiTro";
            cboVaiTro.ValueMember = "MaVaiTro";

            // Mặc định = Giảng viên
            cboVaiTro.SelectedValue = 2;

            // Khóa quyền, không cho đổi
            cboVaiTro.Enabled = false;

        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form hiện tại
        }


        private void BtnDangKy_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDangNhap.Text;
            string matKhau = txtMatKhau.Text;
            string hoTen = txtHoTen.Text;
           

            string email = txtEmail.Text;
            if (cboKhoa.SelectedValue == null || string.IsNullOrWhiteSpace(cboKhoa.SelectedValue.ToString()))
            {
                MessageBox.Show("Vui lòng chọn Khoa hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKhoa = cboKhoa.SelectedValue.ToString();
            DB_TaiKhoan db = new DB_TaiKhoan();

            // Mã hóa mật khẩu
            byte[] hashMatKhau = db.HashPassword(matKhau); // cần đổi HashPassword thành public hoặc tạo hàm public mới

            bool kq = db.ThemGiangVien(tenDN, hashMatKhau, hoTen, maKhoa, email);

            if (kq)
                MessageBox.Show("Thêm giảng viên thành công!");
            else
                MessageBox.Show("Thêm giảng viên thất bại!");
        }
        private void SwitchForm(Form newForm)
        {
            newForm.StartPosition = FormStartPosition.CenterScreen;
            this.Hide();
            newForm.Show();

            newForm.FormClosed += (s, e) => this.Show();
        }


        private void BtnThemGiangVien_Click(object sender, EventArgs e)
        {
         
            this.Hide();
            frmThemTaiKhoan f = new frmThemTaiKhoan();
            f.ShowDialog();  // luôn xuất hiện trên cùng
            this.Close();
        }


        private void BtnThemSinhVien_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmThemTaiKhoanSinhVien f = new frmThemTaiKhoanSinhVien();
            f.ShowDialog();  // luôn xuất hiện trên cùng
            this.Close();

        }

    }
}
