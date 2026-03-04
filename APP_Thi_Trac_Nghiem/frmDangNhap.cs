using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APP_Thi_Trac_Nghiem
{
    public partial class frmDangNhap : Form
    {
        private string _maHocSinh;
        private string _hoTenHocSinh;
        public frmDangNhap()
        {
            InitializeComponent();
            this.btnLogin.Click += BtnLogin_Click;
            this.btnThoat.Click += BtnThoat_Click;
            this.txtUsername.MouseClick += TxtUsername_MouseClick;
            this.txtPassword.MouseClick += TxtPassword_MouseClick;
            this.chkShow.CheckedChanged += ChkShow_CheckedChanged;
           
            ResetForm();
           
        }

        

        private void ChkShow_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShow.Checked)
            {
                txtPassword.PasswordChar = (char)0;
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }
        private byte[] HashPassword(string password)
        {
            using (SHA512 sha = SHA512.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }
        private void TxtPassword_MouseClick(object sender, MouseEventArgs e)
        {
            txtPassword.SelectAll();
        }

        private void TxtUsername_MouseClick(object sender, MouseEventArgs e)
        {
            txtUsername.SelectAll();
        }

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            DialogResult dg = MessageBox.Show("Bạn có muốn thoát ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dg == DialogResult.Yes)
                Application.Exit();
        }
        //các hàm xử lí
        private string TenVaiTro(string maVaiTro)
        {
            switch (maVaiTro)
            {
                case "1": return "Quản trị viên";
                case "2": return "Giáo viên";
                case "3": return "Học sinh";
                default: return "Không xác định";
            }
        }
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!",
                                 "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Mã hóa mật khẩu
                byte[] passwordHash = HashPassword(password);

                // Khởi tạo Adapter truy vấn CSDL
                var adapter = new QuanLiThiTracNghiemTableAdapters.NGUOIDUNGTableAdapter();
                var dt = adapter.GetDataByDN(username, passwordHash);

                // Kiểm tra kết quả truy vấn
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!",
                                     "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtUsername.Focus();
                    return;
                }

                // Lấy thông tin người dùng từ DataTable
                var nd = dt[0];
                string maND = nd.MaND.ToString();
                string hoTen = nd.HoTen;
                string vaiTroMa = nd.MaVaiTro.ToString();

                MessageBox.Show($"Đăng nhập thành công!\nXin chào {hoTen} (Vai trò: {TenVaiTro(vaiTroMa)})",
                                 "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // sử dụng trực tiếp biến cục bộ đã lấy được (maND, hoTen)

                this.Hide();

                Form nextForm;

                switch (vaiTroMa)
                {
                    case "1": // Admin
                        // Truyền Mã người dùng và Họ tên cho form Admin
                        nextForm = new frmMainAdmin();
                        break;
                    case "2": // Giáo viên
                        // Truyền Mã người dùng và Họ tên cho form Giáo viên
                        nextForm = new frmMainGiangVien(maND, hoTen);
                        break;

                    case "3": // Học sinh
                        {
                            // LẤY MaHV TỪ MaND
                            var hvAdapter = new QuanLiThiTracNghiemTableAdapters.HOCVIENTableAdapter();
                            var hvTable = hvAdapter.GetData();

                            var hvRow = hvTable.FirstOrDefault(h => h.MaND.ToString() == maND);

                            if (hvRow == null)
                            {
                                MessageBox.Show("Không tìm thấy thông tin học viên!",
                                                 "Lỗi dữ liệu",
                                                 MessageBoxButtons.OK,
                                                 MessageBoxIcon.Error);
                                this.Show();
                                return;
                            }

                            // ===== LƯU SESSION =====
                            UserSession.MaND = maND;                 // giữ nguyên
                            UserSession.MaHV = hvRow.MaHV.ToString(); // LƯU THÊM
                            UserSession.HoTen = hoTen;
                            UserSession.VaiTro = "3";

                            nextForm = new frmSinhVien(maND, hoTen);
                            break;
                        }


                    default:
                        MessageBox.Show("Vai trò người dùng không hợp lệ!",
                                         "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // Show lại form đăng nhập nếu có lỗi
                        this.Show();
                        return;
                }

                nextForm.ShowDialog();
                

                
            }
            catch (Exception ex)
            {
                // Xử lý lỗi hệ thống
                MessageBox.Show("Đã xảy ra lỗi trong quá trình đăng nhập:\n" + ex.Message,
                                 "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void ResetForm()
        {
            txtUsername.Text = "";
          txtPassword.Text = "";
            txtUsername.Focus();
        }


    }
}
