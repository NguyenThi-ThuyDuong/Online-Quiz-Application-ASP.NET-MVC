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
            this.btnTrangChu.Click += BtnTrangChu_Click;
        }

        private void BtnTrangChu_Click(object sender, EventArgs e)
        {
            this.Close();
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
            cboVaiTro.DisplayMember = "TenVaiTro";
            cboVaiTro.ValueMember = "MaVaiTro";

            // Mặc định = Giảng viên
            cboVaiTro.SelectedValue = 3;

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
            DateTime ngaysinh = DateTime.Now;

            DB_TaiKhoan db = new DB_TaiKhoan();
            if (cboLop.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Lớp học cho Sinh viên.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maLop = cboLop.SelectedValue.ToString();
            // Mã hóa mật khẩu
            byte[] hashMatKhau = db.HashPassword(matKhau); 

            bool kq = db.ThemSinhVien(tenDN, hashMatKhau, hoTen, maLop, email ,ngaysinh);

            if (kq)
                MessageBox.Show("Thêm sinh viên thành công!");
            else
                MessageBox.Show("Thêm sinh viên thất bại!");
        }


        private void BtnThemGiangVien_Click(object sender, EventArgs e)
        {

            this.Hide();
            frmThemTaiKhoan f = new frmThemTaiKhoan();
            f.ShowDialog();  // luôn xuất hiện trên cùng
            this.Close();
        }


        private void BtnThemSinhVien_Click1(object sender, EventArgs e)
        {
            this.Hide();
            frmThemTaiKhoanSinhVien f = new frmThemTaiKhoanSinhVien();
            f.ShowDialog();  // luôn xuất hiện trên cùng
            this.Close();

        }





    }
}
