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
    public partial class frmQuanLyLDeThi : Form
    {
        private DB_DeThi dbDeThi = new DB_DeThi();
        private DB_MonHoc dbMonHoc = new DB_MonHoc();

        private bool isAdding = false;
        private int currentMaDe = -1;

        private int currentMaGV = 1;
        public frmQuanLyLDeThi()
        {
            InitializeComponent();

            // Gắn event
            this.Load += FrmQuanLyLDeThi_Load;

            this.btnThem.Click += BtnThem_Click;
            this.btnSua.Click += BtnSua_Click;
            this.btnLuu.Click += BtnLuu_Click;
            this.btnXoa.Click += BtnXoa_Click;

            this.dgvDeThi.CellClick += DgvDeThi_CellClick;
            this.btnTìmKiem.Click += BtnTìmKiem_Click;

            this.btnQLTaiKhoan.Click += BtnQLTaiKhoan_Click;
            this.btnMonHoc.Click += BtnMonHoc_Click;
            this.btnDeThi.Click += BtnDeThi_Click;

            this.btnTrangChu.Click += BtnTrangChu_Click;
        }
        private void SwitchForm(Form newForm)
        {
            newForm.StartPosition = FormStartPosition.CenterScreen;

            this.Hide();
            newForm.Show();

            newForm.FormClosed += (s, e) =>
            {
                this.Show();
            };
        }

        private void BtnTrangChu_Click(object sender, EventArgs e)
        {
            this.Close();
          
        }
        




        private void BtnDeThi_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn đang ở trang Quản Lý Đề thi!");
        }


        private void BtnMonHoc_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmQuanLyMonHoc f = new frmQuanLyMonHoc();
            f.ShowDialog();  // luôn xuất hiện trên cùng
            this.Close();

        }


        private void BtnQLTaiKhoan_Click(object sender, EventArgs e)
        {

            this.Hide();
            frmQuanLyTaiKhoan f = new frmQuanLyTaiKhoan();
            f.ShowDialog();  // luôn xuất hiện trên cùng
            this.Close();


        }


        private void BtnTìmKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            DataTable dt = dbDeThi.LoadDeThi();

            if (!string.IsNullOrEmpty(keyword) &&
                keyword != "Tìm kiếm theo tên đề thi")
            {
                string safe = keyword.Replace("'", "''");
                dt.DefaultView.RowFilter = $"TenDe LIKE '%{safe}%'";
                dgvDeThi.DataSource = dt.DefaultView.ToTable();
            }
            else
            {
                dgvDeThi.DataSource = dt;
            }
        }

        private void DgvDeThi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDeThi.Rows[e.RowIndex];
            if (row.Cells["Column1"].Value == null) return;

            currentMaDe = Convert.ToInt32(row.Cells["Column1"].Value);

            txtTen.Text = row.Cells["Column2"].Value?.ToString();
            txtThoiGian.Text = row.Cells["Column3"].Value?.ToString();
            txtSoCau.Text = row.Cells["Column4"].Value?.ToString();

            if (row.Cells["Column5"].Value != null)
            {
                try
                {
                    cboMonHoc.SelectedValue = row.Cells["Column5"].Value.ToString();
                }
                catch
                {
                }
            }

            LockControls(true);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDeThi.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một đề thi để xóa!");
                return;
            }

            int maDe = Convert.ToInt32(dgvDeThi.CurrentRow.Cells["Column1"].Value);

            if (MessageBox.Show("Bạn có chắc muốn xóa đề thi này?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (dbDeThi.XoaDeThi(maDe))
                {
                    MessageBox.Show("Xóa đề thi thành công!");
                    LoadGrid();
                    ClearInputs();
                    LockControls(true);
                }
                else
                {
                    MessageBox.Show("Xóa đề thi thất bại!");
                }
            }
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput(out int thoiGian, out int soCau))
                    return;

                string tenDe = txtTen.Text.Trim();
                string maMH = cboMonHoc.SelectedValue.ToString();
                int maGV = currentMaGV;

                if (isAdding)
                {
                    if (dbDeThi.ThemDeThi(tenDe, maMH, thoiGian, soCau, maGV))
                        MessageBox.Show("Thêm đề thi thành công!");
                    else
                        MessageBox.Show("Thêm đề thi thất bại!");
                }
                else
                {
                    if (currentMaDe <= 0)
                    {
                        MessageBox.Show("Không xác định được mã đề thi để sửa!");
                        return;
                    }

                    if (dbDeThi.SuaDeThi(currentMaDe, tenDe, maMH, thoiGian, soCau, maGV, true))
                        MessageBox.Show("Cập nhật đề thi thành công!");
                    else
                        MessageBox.Show("Cập nhật đề thi thất bại!");
                }

                LoadGrid();
                LockControls(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu đề thi: " + ex.Message);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {

            if (dgvDeThi.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một đề thi để sửa!");
                return;
            }

            isAdding = false;
            LockControls(false);
            txtTen.Focus();
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            ClearInputs();
            LockControls(false);
            txtTen.Focus();
        }

        private void FrmQuanLyLDeThi_Load(object sender, EventArgs e)
        {
            dgvDeThi.AutoGenerateColumns = false;

            // Map tên cột trên lưới với cột trong DataTable DETHI
            dgvDeThi.Columns["Column1"].DataPropertyName = "MaDe";
            dgvDeThi.Columns["Column2"].DataPropertyName = "TenDe";
            dgvDeThi.Columns["Column3"].DataPropertyName = "ThoiGianPhut";
            dgvDeThi.Columns["Column4"].DataPropertyName = "TongCau";
            dgvDeThi.Columns["Column5"].DataPropertyName = "MaMH";

            // Load môn học
            cboMonHoc.DataSource = dbMonHoc.LoadMonHoc();
            cboMonHoc.DisplayMember = "TenMH";
            cboMonHoc.ValueMember = "MaMH";

            LoadGrid();
            LockControls(true);
        }

        private void LoadGrid()
        {
            dgvDeThi.DataSource = dbDeThi.LoadDeThi();
            dgvDeThi.ClearSelection();
            ClearInputs();
            currentMaDe = -1;
        }

        private void ClearInputs()
        {
            txtTen.Clear();
            txtThoiGian.Clear();
            txtSoCau.Clear();
            if (cboMonHoc.Items.Count > 0)
                cboMonHoc.SelectedIndex = 0;
        }

        private void LockControls(bool isLock)
        {
            txtTen.Enabled = !isLock;
            txtThoiGian.Enabled = !isLock;
            txtSoCau.Enabled = !isLock;
            cboMonHoc.Enabled = !isLock;

            btnThem.Enabled = isLock; // Thêm
            btnSua.Enabled = isLock;
            btnXoa.Enabled = isLock;
            btnLuu.Enabled = !isLock;
        }

        private bool ValidateInput(out int thoiGian, out int soCau)
        {
            thoiGian = 0;
            soCau = 0;

            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Tên đề thi không được để trống!");
                txtTen.Focus();
                return false;
            }

            if (!int.TryParse(txtThoiGian.Text, out thoiGian) || thoiGian <= 0)
            {
                MessageBox.Show("Thời gian phải là số nguyên dương (phút)!");
                txtThoiGian.Focus();
                return false;
            }

            if (!int.TryParse(txtSoCau.Text, out soCau) || soCau <= 0)
            {
                MessageBox.Show("Số câu phải là số nguyên dương!");
                txtSoCau.Focus();
                return false;
            }

            if (cboMonHoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn môn học!");
                cboMonHoc.Focus();
                return false;
            }

            return true;
        }

        
    }
}
