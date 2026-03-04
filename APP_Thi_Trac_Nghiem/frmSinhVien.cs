using System;
using System.Windows.Forms;

namespace APP_Thi_Trac_Nghiem
{
    public partial class frmSinhVien : Form
    {
        private string _maHocSinh;
        private string _hoTenHocSinh;
        private bool _isLoggingOut = false;


        public frmSinhVien(string maHocSinh, string hoTenHocSinh)
        {
            _maHocSinh = maHocSinh;
            _hoTenHocSinh = hoTenHocSinh;

            InitializeComponent();

            this.FormClosing += FrmSinhVien_FormClosing;

            btnVaoThi.Click += BtnVaoThi_Click;
            btnDangXuat.Click += BtnDangXuat_Click;
            btnThongTinSinhVien.Click += BtnThongTinSinhVien_Click;
            btnLichSuThi.Click += BtnLichSuThi_Click;
            btnLichThi.Click += BtnLichThi_Click;       // ✔ Thêm nút xem lịch thi
        }

        private void BtnLichThi_Click(object sender, EventArgs e)
        {
            frmDanhSachLichThiSV f = new frmDanhSachLichThiSV(_maHocSinh, _hoTenHocSinh);
            f.ShowDialog();
        }
        private bool _isNavigating = false;

        private void BtnThongTinSinhVien_Click(object sender, EventArgs e)
        {
            _isNavigating = true;
            int maHV = int.Parse(UserSession.MaHV);
            var frm = new frmQLThongTinSinhVien(maHV, this);
            frm.Show();

            
            this.Hide();
          
        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _isLoggingOut = true;   // báo hiệu là đang đăng xuất
                this.Close();           // đóng form đúng cách
                new frmDangNhap().Show();
            }
        }

        private void BtnVaoThi_Click(object sender, EventArgs e)
        {
            UserSession.MaND = _maHocSinh;
            UserSession.HoTen = _hoTenHocSinh;

            frmNhapThongTinThi f = new frmNhapThongTinThi(_maHocSinh, _hoTenHocSinh);
            f.ShowDialog();
        }

        private void BtnLichSuThi_Click(object sender, EventArgs e)
        {
            frmLichSuThi frm = new frmLichSuThi(_maHocSinh, _hoTenHocSinh);
            frm.ShowDialog();
        }

        private void FrmSinhVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_isLoggingOut) // Chỉ hỏi khi thoát app, KHÔNG hỏi khi đăng xuất
            {
                if (!_isNavigating)
                {
                    DialogResult result = MessageBox.Show("Thoát ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo);
                    if (result == DialogResult.No)
                        e.Cancel = true;
                }
            }
        }

    }
}
