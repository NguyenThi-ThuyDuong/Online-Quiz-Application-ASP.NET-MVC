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
    public partial class frmQuanLyMonHoc : Form
    {
        DB_MonHoc dbMonHoc = new DB_MonHoc();
        bool isAdding = false;
        public frmQuanLyMonHoc()
        {
            InitializeComponent();
            this.Load += FrmQuanLyMonHoc_Load;
            this.btnThem.Click += BtnThem_Click;
            this.btnSua.Click += BtnSua_Click;
            this.btnLuu.Click += BtnLuu_Click;
            this.btnXoa.Click += BtnXoa_Click;
            this.dgvMonHoc.CellClick += DgvMonHoc_CellClick;

            this.btnQLTaiKhoan.Click += BtnQLTaiKhoan_Click;
            this.btnMonHoc.Click += BtnMonHoc_Click;
            this.btnDeThi.Click += BtnDeThi_Click;

            this.btnTrangChu.Click += BtnTrangChu_Click;
            this.btnTìmKiem.Click += BtnTìmKiem_Click;

        }

        private void BtnTìmKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadGrid(); // không nhập gì thì load lại toàn bộ
                return;
            }

            DataTable dt = dbMonHoc.TimKiemMonHoc(keyword);
            dgvMonHoc.DataSource = dt;
        }

        private void SwitchForm(Form newForm)
        {
            newForm.StartPosition = FormStartPosition.CenterScreen;

            this.Hide();
            newForm.Show();

            newForm.FormClosed += (s, e) =>
            {
                this.Show(); // quay lại form hiện tại khi form mới đóng
            };
        }
        private void BtnTrangChu_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }




        private void BtnDeThi_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmQuanLyLDeThi f = new frmQuanLyLDeThi();
            f.ShowDialog();  // luôn xuất hiện trên cùng
            this.Close();

        }


        private void BtnMonHoc_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn đang ở trang Quản Lý Môn học!");
        }


        private void BtnQLTaiKhoan_Click(object sender, EventArgs e)
        {

            this.Hide();
            frmQuanLyTaiKhoan f = new frmQuanLyTaiKhoan();
            f.ShowDialog();  // luôn xuất hiện trên cùng
            this.Close();

        }



        private void DgvMonHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMonHoc.Rows[e.RowIndex];
                txtMa.Text = row.Cells["MaMH"].Value?.ToString();
                txtTen.Text = row.Cells["TenMH"].Value?.ToString();
                cboKhoa.SelectedValue = row.Cells["MaKhoa"].Value;
                txtSTC.Text = row.Cells["SoTinChi"].Value?.ToString();

                LockControls(true);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvMonHoc.CurrentRow == null) return;
            if (MessageBox.Show("Bạn có chắc muốn xóa môn này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string maMH_Goc = dgvMonHoc.CurrentRow.Cells["MaMH"].Value.ToString();
                dbMonHoc.DeleteMonHoc(maMH_Goc);

                LoadGrid();
            }
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maMH = txtMa.Text;
                string tenMH = txtTen.Text;
                string maKhoa = cboKhoa.SelectedValue.ToString();
                int stc = int.Parse(txtSTC.Text);

                if (string.IsNullOrWhiteSpace(maMH) || string.IsNullOrWhiteSpace(tenMH))
                {
                    MessageBox.Show("Mã môn và Tên môn không được để trống!");
                    return;
                }

                if (isAdding)
                {
                    dbMonHoc.InsertMonHoc(maMH, tenMH, maKhoa, stc);
                   
                }
                else
                {
                    string maMH_Goc = dgvMonHoc.CurrentRow.Cells["MaMH"].Value.ToString();
                    dbMonHoc.UpdateMonHoc(tenMH, maKhoa, stc, maMH_Goc);

                }
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (dgvMonHoc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một môn học để sửa!");
                return;
            }
            isAdding = false;
            LockControls(false);
            txtTen.Focus();
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;

            ClearAndLock(false);

            dgvMonHoc.ClearSelection();

           txtMa.Focus();
        }

        private void FrmQuanLyMonHoc_Load(object sender, EventArgs e)
        {
            dgvMonHoc.AutoGenerateColumns = false;
            dgvMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvMonHoc.Columns.Clear();
            dgvMonHoc.Columns.Add("MaMH", "Mã môn");
            dgvMonHoc.Columns.Add("TenMH", "Tên môn học");
            dgvMonHoc.Columns.Add("MaKhoa", "Mã khoa");
            dgvMonHoc.Columns.Add("SoTinChi", "Số tín chỉ");

            dgvMonHoc.Columns["MaMH"].DataPropertyName = "MaMH";
            dgvMonHoc.Columns["TenMH"].DataPropertyName = "TenMH";
            dgvMonHoc.Columns["MaKhoa"].DataPropertyName = "MaKhoa";
            dgvMonHoc.Columns["SoTinChi"].DataPropertyName = "SoTinChi";

            cboKhoa.DataSource = dbMonHoc.LoadKhoa();
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "MaKhoa";

            dgvMonHoc.DataSource = dbMonHoc.LoadMonHoc();
            dgvMonHoc.ClearSelection();

            LockControls(true);
        }

        void LoadGrid()
        {
            dgvMonHoc.SuspendLayout(); // ngăn DataGridView tính toán cột tạm thời
            dgvMonHoc.DataSource = dbMonHoc.LoadMonHoc();
            dgvMonHoc.ResumeLayout();  // bật lại tính toán
            dgvMonHoc.ClearSelection();
        }



        void ClearAndLock(bool isLock)
        {
            txtMa.Clear();
            txtTen.Clear();
            txtSTC.Clear();
            cboKhoa.SelectedIndex = -1;
            LockControls(isLock);
        }

        void LockControls(bool isLock)
        {
            // *** SỬA LẠI: Thêm txtMaMH ***
            txtMa.Enabled = !isLock && isAdding;
            txtTen.Enabled = !isLock;
            txtSTC.Enabled = !isLock;
            cboKhoa.Enabled = !isLock;

            btnThem.Enabled = isLock;
            btnSua.Enabled = isLock;
            btnXoa.Enabled = isLock;
            btnLuu.Enabled = !isLock;
        }
    }
}
