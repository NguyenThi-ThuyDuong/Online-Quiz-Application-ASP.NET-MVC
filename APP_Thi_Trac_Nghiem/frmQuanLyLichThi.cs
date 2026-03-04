using System;
using System.Data;
using System.Windows.Forms;
using APP_Thi_Trac_Nghiem.QuanLiThiTracNghiemTableAdapters;

namespace APP_Thi_Trac_Nghiem
{
    public partial class frmQuanLyLichThi : Form
    {
        private DB_LichThi dbLichThi = new DB_LichThi();
        private DETHITableAdapter daDeThi = new DETHITableAdapter();
        private MONHOCTableAdapter daMonHoc = new MONHOCTableAdapter();

        private bool isAdding = false;
        private int currentMaLich = -1;

        public frmQuanLyLichThi()
        {
            InitializeComponent();
            this.Load += FrmQuanLyLichThi_Load;
        }

        private void FrmQuanLyLichThi_Load(object sender, EventArgs e)
        {
            LoadMonHoc();
            LoadDeThi();
            LoadGrid();

            LockControls(true);
        }

        // ================================
        // Load combobox Môn học
        // ================================
        private void LoadMonHoc()
        {
            DataTable dt = daMonHoc.GetData();
            DataRow all = dt.NewRow();
            all["MaMH"] = "";
            all["TenMH"] = "-- Tất cả môn học --";
            dt.Rows.InsertAt(all, 0);

            cboMonHoc.DataSource = dt;
            cboMonHoc.ValueMember = "MaMH";
            cboMonHoc.DisplayMember = "TenMH";

            cboMonHoc.SelectedIndexChanged += CboMonHoc_SelectedIndexChanged;
        }

        // ================================
        // Load combobox Đề thi
        // ================================
        private void LoadDeThi(string maMH = "")
        {
            DataTable dt;

            if (string.IsNullOrEmpty(maMH))
                dt = daDeThi.GetData(); // tất cả đề
            else
                dt = daDeThi.GetDataByMaMH(maMH); // chỉ đề theo môn (cần có SP/TableAdapter)

            cboDeThi.DataSource = dt;
            cboDeThi.ValueMember = "MaDe";
            cboDeThi.DisplayMember = "TenDe";
        }


        // ================================
        // Load DataGridView
        // ================================
        private void LoadGrid(string maMH = null)
        {
            DataTable dt;

            if (string.IsNullOrEmpty(maMH))
                dt = dbLichThi.LoadLichThi();
            else
                dt = dbLichThi.LoadLichThiByMonHoc(maMH);

            dgvLichThi.DataSource = dt;
            dgvLichThi.ClearSelection();

            currentMaLich = -1;
            ClearInputs();
        }

        private void CboMonHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maMH = cboMonHoc.SelectedValue?.ToString();

            LoadGrid(maMH);     // lọc grid
            LoadDeThi(maMH);    // lọc đề thi
        }


        // ================================
        // Chọn dòng trong Grid
        // ================================
        private void dgvLichThi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvLichThi.Rows[e.RowIndex];
            if (row.Cells["MaLichThi"].Value == null) return;

            currentMaLich = Convert.ToInt32(row.Cells["MaLichThi"].Value);

            cboDeThi.SelectedValue = row.Cells["MaDe"].Value;
            dtpNgayThi.Value = Convert.ToDateTime(row.Cells["NgayThi"].Value);

            TimeSpan gioBD = (TimeSpan)row.Cells["GioBatDau"].Value;

            dtpGioBatDau.Value = new DateTime(
                dtpNgayThi.Value.Year,
                dtpNgayThi.Value.Month,
                dtpNgayThi.Value.Day,
                gioBD.Hours, gioBD.Minutes, gioBD.Seconds
            );


            txtDiaDiem.Text = row.Cells["DiaDiem"].Value?.ToString();
            txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            chkActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);

            LockControls(true);
        }

        // ================================
        // Nút Thêm
        // ================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            currentMaLich = -1;

            ClearInputs();
            LockControls(false);
        }

        // ================================
        // Nút Sửa
        // ================================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (currentMaLich < 0)
            {
                MessageBox.Show("Vui lòng chọn lịch thi để sửa!");
                return;
            }

            isAdding = false;
            LockControls(false);
        }

        // ================================
        // Nút Lưu
        // ================================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                int maDe = Convert.ToInt32(cboDeThi.SelectedValue);
                DateTime ngay = dtpNgayThi.Value.Date;

                DateTime gioBD = new DateTime(
                    ngay.Year, ngay.Month, ngay.Day,
                    dtpGioBatDau.Value.Hour,
                    dtpGioBatDau.Value.Minute, 0);


                string diaDiem = txtDiaDiem.Text.Trim();
                string ghiChu = txtGhiChu.Text.Trim();

                bool result;
                if (isAdding)
                {
                    result = dbLichThi.ThemLichThi(maDe, ngay, gioBD, diaDiem, ghiChu);
                    if (result) MessageBox.Show("Thêm lịch thi thành công!");
                }
                else
                {
                    result = dbLichThi.SuaLichThi(
                        currentMaLich, maDe, ngay, gioBD,
                        chkActive.Checked, diaDiem, ghiChu);

                    if (result) MessageBox.Show("Cập nhật lịch thi thành công!");
                }

                if (result)
                {
                    LoadGrid();
                    LockControls(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu lịch thi: " + ex.Message);
            }
        }

        // ================================
        // Nút Xóa
        // ================================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (currentMaLich < 0)
            {
                MessageBox.Show("Vui lòng chọn lịch thi để xóa!");
                return;
            }

            if (MessageBox.Show("Xóa lịch thi này?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (dbLichThi.XoaLichThi(currentMaLich))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadGrid();
                }
            }
        }

        // ================================
        // Helper
        // ================================
        private void ClearInputs()
        {
            txtDiaDiem.Clear();
            txtGhiChu.Clear();

            if (cboDeThi.Items.Count > 0)
                cboDeThi.SelectedIndex = 0;

            dtpNgayThi.Value = DateTime.Now;
            dtpGioBatDau.Value = DateTime.Now;

            chkActive.Checked = true;
        }

        private void LockControls(bool readOnly)
        {
            cboDeThi.Enabled = !readOnly;
            dtpNgayThi.Enabled = !readOnly;
            dtpGioBatDau.Enabled = !readOnly;
            txtDiaDiem.Enabled = !readOnly;
            txtGhiChu.Enabled = !readOnly;
            chkActive.Enabled = !readOnly;

            btnThem.Enabled = readOnly;
            btnSua.Enabled = readOnly;
            btnXoa.Enabled = readOnly;
            btnLuu.Enabled = !readOnly;
        }
    }
}
