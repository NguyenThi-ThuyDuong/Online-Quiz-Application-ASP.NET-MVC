using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace APP_Thi_Trac_Nghiem
{
    public partial class frmQLThongTinSinhVien : Form
    {
        private int _maHV;
        private Form _parentForm;

        public frmQLThongTinSinhVien(int maHV, Form parent)
        {
            InitializeComponent();
            _maHV = maHV;
            _parentForm = parent;

            btnTrangChu.Click += BtnTrangChu_Click;
            btnSua.Click += BtnSua_Click;
            btnLuu.Click += BtnLuu_Click;
        }

        private void frmQLThongTinSinhVien_Load(object sender, EventArgs e)
        {
            LoadData();

            // căn giữa chữ
            txtHoTen.TextAlign = HorizontalAlignment.Center;
            txtVaitro.TextAlign = HorizontalAlignment.Center;
            txtMaHV.TextAlign = HorizontalAlignment.Center;
            txtMaLop.TextAlign = HorizontalAlignment.Center;
            txtEmail.TextAlign = HorizontalAlignment.Center;
            

            // Khóa textbox không cho phép sửa
            LockTextBox(txtHoTen);
            LockTextBox(txtVaitro);
            LockTextBox(txtMaHV);
            LockTextBox(txtMaLop);

            // Email + SĐT bị khóa ban đầu
            txtEmail.ReadOnly = true;
           

            btnLuu.Enabled = false;
        }


        private void LockTextBox(TextBox txt)
        {
            txt.ReadOnly = true;
            txt.GotFocus += (s, e) => txt.Parent.Focus();
        }




        private void LoadData()
        {
            var hvAdapter = new QuanLiThiTracNghiemTableAdapters.HOCVIENTableAdapter();
            var ndAdapter = new QuanLiThiTracNghiemTableAdapters.NGUOIDUNGTableAdapter();

            var hvTable = hvAdapter.GetData();
            var hvRows = hvTable.Select($"MaHV = {_maHV}");

            if (hvRows.Length == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin sinh viên!",
                                "Lỗi dữ liệu",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                this.Close();
                return;
            }

            var hvRow = hvRows[0];
            int maND = Convert.ToInt32(hvRow["MaND"]);

            var ndTable = ndAdapter.GetData();
            var ndRows = ndTable.Select($"MaND = {maND}");

            if (ndRows.Length == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin người dùng!",
                                "Lỗi dữ liệu",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                this.Close();
                return;
            }

            var ndRow = ndRows[0];

            txtMaHV.Text = _maHV.ToString();
            txtMaLop.Text = hvRow["MaLop"].ToString();

            txtEmail.Text = hvRow["Email"] == DBNull.Value ? "" : hvRow["Email"].ToString();
           

            txtHoTen.Text = ndRow["HoTen"].ToString();

            txtVaitro.Text = ndRow["MaVaiTro"].ToString() == "3" ? "Học viên" : "Khác";
        }


        private void BtnTrangChu_Click(object sender, EventArgs e)
        {
            _parentForm.Show();
            this.Close();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            txtEmail.ReadOnly = false;
            

            btnLuu.Enabled = true;
            btnSua.Enabled = false;
        }

        private bool IsValidPhone(string phone)
        {
            // chỉ chứa số & độ dài 10
            return phone.All(char.IsDigit) && phone.Length == 10;
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }


        private void BtnLuu_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            

            // Kiểm tra email
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Email không hợp lệ!\nVí dụ đúng: ten@domain.com",
                                "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            

            // Nếu hợp lệ → LƯU
            try
            {
                var hvAdapter = new QuanLiThiTracNghiemTableAdapters.HOCVIENTableAdapter();
                hvAdapter.UpdateEmailAndPhone(email, _maHV);

                MessageBox.Show("Cập nhật thông tin thành công!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtEmail.ReadOnly = true;
              

                btnSua.Enabled = true;
                btnLuu.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }


    }
}
