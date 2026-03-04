using APP_Thi_Trac_Nghiem.QuanLiThiTracNghiemTableAdapters;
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
    public partial class frmQuanLyTaiKhoan : Form
    {
        DB_TaiKhoan db = new DB_TaiKhoan();
        private NGUOIDUNGTableAdapter daTaiKhoan;
        private QuanLiThiTracNghiem.NGUOIDUNGDataTable dtTaiKhoan;



        public frmQuanLyTaiKhoan()
        {
            InitializeComponent();
          
            //xử lí txt TimKiem
            this.txtTimKiem.TextChanged += TxtTimKiem_TextChanged;
            //xử lí chức năng trong datagirdview
            this.Load += FrmQuanLyTaiKhoan_Load;
            this.btnSua.Click += BtnSua_Click;
            this.btnLuu.Click += BtnLuu_Click;
            this.btnXoa.Click += BtnXoa_Click;
            //chuyển form chức năng
            this.btnQLTaiKhoan.Click += BtnQLTaiKhoan_Click;
            this.btnMonHoc.Click += BtnMonHoc_Click;
            this.btnDeThi.Click += BtnDeThi_Click;
           
            this.btnTrangChu.Click += BtnTrangChu_Click;
            dgvTaiKhoan.DataError += DgvTaiKhoan_DataError;
        }

        private void SwitchForm(Form newForm)
        {
            newForm.StartPosition = FormStartPosition.CenterScreen;

            this.Hide();                // Ẩn mượt form hiện tại
            newForm.Show();             // Show form mới không block giao diện

            newForm.FormClosed += (s, e) =>
            {
                this.Show();            // Khi form mới đóng → hiện lại form cũ
            };
        }


        private void BtnTrangChu_Click(object sender, EventArgs e)
        {
            this.Close();
           
        }

        private void BtnMonHoc_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmQuanLyMonHoc f = new frmQuanLyMonHoc();
            f.ShowDialog();  // luôn xuất hiện trên cùng
            this.Close();

        }

        private void BtnDeThi_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmQuanLyLDeThi f = new frmQuanLyLDeThi();
            f.ShowDialog();  // luôn xuất hiện trên cùng
            this.Close();

        }

        private void BtnQLTaiKhoan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn đang ở trang Quản Lý Tài Khoản!");
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTaiKhoan.CurrentRow == null) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa tài khoản này?", "Xác nhận",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    int maND = Convert.ToInt32(dgvTaiKhoan.CurrentRow.Cells["MaND"].Value);
                    int kq = db.XoaTaiKhoan(maND);
                    if (kq > 0)
                    {
                        MessageBox.Show("Xóa thành công!");
                        LoadDanhSachTaiKhoan();
                    }
                    else
                        MessageBox.Show("Xóa thất bại!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void DgvTaiKhoan_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Lỗi dữ liệu tại dòng " + e.RowIndex +
                    ", cột " + dgvTaiKhoan.Columns[e.ColumnIndex].HeaderText +
                    "\nChi tiết: " + e.Exception.Message);
            e.ThrowException = false;
        }


        private void BtnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kết thúc chỉnh sửa ô hiện tại
                dgvTaiKhoan.EndEdit();
                dgvTaiKhoan.CommitEdit(DataGridViewDataErrorContexts.Commit);

                // 2. Tắt AutoSize tạm thời để tránh lỗi
                dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                // 3. Lấy DataTable đang bind và cập nhật tất cả dòng
                int rowsAffected = db.CapNhatTaiKhoan(dtTaiKhoan);
                MessageBox.Show($"Cập nhật thành công! ({rowsAffected} dòng)");

                // 4. Reload lại dữ liệu để làm mới DataGridView
                LoadDanhSachTaiKhoan();
                dgvTaiKhoan.ReadOnly = true;

                // 5. Bật lại AutoSizeColumnsMode sau khi reload
                this.BeginInvoke(new Action(() =>
                {
                    dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu: " + ex.Message);
            }
        }








        private void BtnSua_Click(object sender, EventArgs e)
        {
            dgvTaiKhoan.ReadOnly = false;
            dgvTaiKhoan.AllowUserToAddRows = false;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.CellSelect;

            if (dgvTaiKhoan.Columns.Contains("MaND"))
                dgvTaiKhoan.Columns["MaND"].ReadOnly = true;

            if (dgvTaiKhoan.Columns.Contains("TenDangNhap"))
                dgvTaiKhoan.Columns["TenDangNhap"].ReadOnly = true;

            if (dgvTaiKhoan.Columns.Contains("MatKhau"))
                dgvTaiKhoan.Columns["MatKhau"].ReadOnly = true;

            MessageBox.Show("Bạn có thể sửa trực tiếp trên bảng. Sau khi sửa xong hãy nhấn LƯU.");
        }



        private void FrmQuanLyTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadDanhSachTaiKhoan();
           
        }

        private void TxtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string text = txtTimKiem.Text.Trim();

            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            if (string.IsNullOrEmpty(text))
                dgvTaiKhoan.DataSource = db.loadTaiKhoan();
            else
                dgvTaiKhoan.DataSource = db.GetDataBySearch(text);

            this.BeginInvoke(new Action(() =>
            {
                dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }));
        }


        public void LoadDanhSachTaiKhoan()
        {
            daTaiKhoan = new NGUOIDUNGTableAdapter();
            dtTaiKhoan = daTaiKhoan.GetData();

            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvTaiKhoan.AllowUserToAddRows = false; // Tắt dòng mới
            dgvTaiKhoan.ReadOnly = true;           // mặc định ReadOnly
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvTaiKhoan.DataSource = null;
            dgvTaiKhoan.DataSource = dtTaiKhoan;
            dgvTaiKhoan.AutoGenerateColumns = false;

            if (dgvTaiKhoan.Columns.Contains("MatKhau"))
                dgvTaiKhoan.Columns["MatKhau"].Visible = false;

            this.BeginInvoke(new Action(() =>
            {
                dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }));
        }





    }
}
