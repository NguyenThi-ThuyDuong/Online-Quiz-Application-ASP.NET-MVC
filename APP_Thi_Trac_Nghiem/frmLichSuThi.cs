using System;
using System.Data;
using System.Windows.Forms;
using APP_Thi_Trac_Nghiem.QuanLiThiTracNghiemTableAdapters;

namespace APP_Thi_Trac_Nghiem
{
    public partial class frmLichSuThi : Form
    {
        private string _maND;
        private string _hoTen;
        private KETQUATableAdapter daKetQua = new KETQUATableAdapter();
        private MONHOCTableAdapter daMonHoc = new MONHOCTableAdapter();

        public frmLichSuThi(string maND, string hoTen)
        {
            InitializeComponent();
            _maND = maND;
            _hoTen = hoTen;

            this.Load += FrmLichSuThi_Load;
            this.btnLoc.Click += BtnLoc_Click;
            this.btnXemChiTiet.Click += BtnXemChiTiet_Click;
            this.btnTrangChu.Click += BtnTrangChu_Click;
            this.btnThongTinSV.Click += BtnThongTinSV_Click;
        }

        private void FrmLichSuThi_Load(object sender, EventArgs e)
        {
            // Load môn học vào combobox
            DataTable dtMon = daMonHoc.GetData();
            DataRow rowAll = dtMon.NewRow();
            rowAll["MaMH"] = "";
            rowAll["TenMH"] = "-- Tất cả môn học --";
            dtMon.Rows.InsertAt(rowAll, 0);

            cboMonHoc.DataSource = dtMon;
            cboMonHoc.DisplayMember = "TenMH";
            cboMonHoc.ValueMember = "MaMH";

            LoadLichSuThi();
        }

        private void LoadLichSuThi(string maMH = null)
        {
            try
            {
                // Lấy lịch sử thi của sinh viên
                var adapterLichSu = new QuanLiThiTracNghiemTableAdapters.KETQUATableAdapter();
                DataTable dtLichSu = adapterLichSu.GetLichSuThiByMaND(int.Parse(_maND));

                // Lọc theo môn học nếu có
                if (!string.IsNullOrEmpty(maMH))
                {
                    dtLichSu.DefaultView.RowFilter = $"MaMH = '{maMH}'";
                    dgvLichSuThi.DataSource = dtLichSu.DefaultView.ToTable();
                }
                else
                {
                    dgvLichSuThi.DataSource = dtLichSu;
                }

                dgvLichSuThi.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử thi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLoc_Click(object sender, EventArgs e)
        {
            string maMH = cboMonHoc.SelectedValue?.ToString();
            LoadLichSuThi(maMH);
        }

        private void BtnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvLichSuThi.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một bài thi để xem chi tiết!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maKQ = Convert.ToInt32(dgvLichSuThi.CurrentRow.Cells["MaKQ"].Value);

            // Hiển thị chi tiết kết quả
            string thongTin = $"Chi tiết bài thi:\n\n" +
                $"Đề thi: {dgvLichSuThi.CurrentRow.Cells["TenDe"].Value}\n" +
                $"Môn học: {dgvLichSuThi.CurrentRow.Cells["TenMH"].Value}\n" +
                $"Tổng câu: {dgvLichSuThi.CurrentRow.Cells["TongCau"].Value}\n" +
                $"Số đúng: {dgvLichSuThi.CurrentRow.Cells["SoDung"].Value}\n" +
                $"Điểm: {dgvLichSuThi.CurrentRow.Cells["Diem"].Value}\n" +
                $"Ngày thi: {dgvLichSuThi.CurrentRow.Cells["NgayThi"].Value}";


            MessageBox.Show(thongTin, "Chi tiết bài thi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnTrangChu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void BtnThongTinSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Mã sinh viên: {_maND}\nHọ tên: {_hoTen}",
                "Thông tin sinh viên", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnLichSuThi_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn đang ở trang Lịch sử thi!");
        }
    }
}