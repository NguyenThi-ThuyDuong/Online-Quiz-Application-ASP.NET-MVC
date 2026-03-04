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
    public partial class frmThemTaiKhoanSinhVien : Form
    {
        public frmThemTaiKhoanSinhVien()
        {
            InitializeComponent();
            this.btnThemSinhVien.Click += BtnThemSinhVien_Click1;
            this.btnThemGiangVien.Click += BtnThemGiangVien_Click;
            this.btnDangKy.Click += BtnDangKy_Click;
            this.btnHuy.Click += BtnHuy_Click;
            this.Load += FrmThemTaiKhoanSinhVien_Load;
        }

        private void FrmThemTaiKhoanSinhVien_Load(object sender, EventArgs e)
        {
            DB_TaiKhoan db = new DB_TaiKhoan();

            // Load Lớp
            DataTable dtLop = db.loadlop();
            cboLop.DataSource = dtLop;
            cboLop.DisplayMember = "TenLop"; // tên hiển thị
            cboLop.ValueMember = "MaLop";     // giá trị thực

            DataTable dtVaiTro = db.loadVaiTro();
           cboVaiTro.DataSource = dtVaiTro;
           cboVaiTro.DisplayMember = "TenVaiTro"; // tên hiển thị
           cboVaiTro.ValueMember = "MaVaiTro";

        }

        private void BtnThemSinhVien_Click1(object sender, EventArgs e)
        {
            frmThemTaiKhoanSinhVien f = new frmThemTaiKhoanSinhVien();
            f.ShowDialog();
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
            DateTime ngaysinh = DateTime.Now;

            DB_TaiKhoan db = new DB_TaiKhoan();
            if (cboLop.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Lớp học cho Sinh viên.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maLop = cboLop.SelectedValue.ToString();
            // Mã hóa mật khẩu
            byte[] hashMatKhau = db.HashPassword(matKhau); // cần đổi HashPassword thành public hoặc tạo hàm public mới

            bool kq = db.ThemSinhVien(tenDN, hashMatKhau, hoTen, maLop, email ,ngaysinh);

            if (kq)
                MessageBox.Show("Thêm sinh viên thành công!");
            else
                MessageBox.Show("Thêm sinh viên thất bại!");
        }


        private void BtnThemGiangVien_Click(object sender, EventArgs e)
        {
            frmThemTaiKhoan f = new frmThemTaiKhoan();
            f.ShowDialog();
        }

       
       

       
    }
}
