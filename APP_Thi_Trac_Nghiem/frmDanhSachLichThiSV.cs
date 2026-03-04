using System;
using System.Data;
using System.Windows.Forms;
using APP_Thi_Trac_Nghiem.QuanLiThiTracNghiemTableAdapters;

namespace APP_Thi_Trac_Nghiem
{
    public partial class frmDanhSachLichThiSV : Form
    {
        private string _maSV;
        private string _hoTen;
        private DB_XemLichThiSV dbLichThi = new DB_XemLichThiSV();
        private MONHOCTableAdapter daMonHoc = new MONHOCTableAdapter();

        public frmDanhSachLichThiSV(string maSV, string hoTen)
        {
            InitializeComponent();
            _maSV = maSV;
            _hoTen = hoTen;

            this.Load += FrmDanhSachLichThiSV_Load;
            cboMonHoc.SelectedIndexChanged += CboMonHoc_SelectedIndexChanged;
            btnThoat.Click += BtnThoat_Click;
        }

        private void FrmDanhSachLichThiSV_Load(object sender, EventArgs e)
        {
            dgvLichThi.AutoGenerateColumns = false;

            // Load môn học
            DataTable dtMon = daMonHoc.GetData();
            DataRow row = dtMon.NewRow();
            row["MaMH"] = "";
            row["TenMH"] = "-- Tất cả môn học --";
            dtMon.Rows.InsertAt(row, 0);

            cboMonHoc.DataSource = dtMon;
            cboMonHoc.DisplayMember = "TenMH";
            cboMonHoc.ValueMember = "MaMH";

            LoadLichThi();
        }

        private void LoadLichThi()
        {
            string maMH = cboMonHoc.SelectedValue?.ToString();

            DataTable dt = string.IsNullOrEmpty(maMH)
                ? dbLichThi.LoadLichThi()
                : dbLichThi.LoadLichThiByMonHoc(maMH);

            dgvLichThi.DataSource = dt;
            lblSoLuong.Text = $"Số lịch thi: {dt.Rows.Count}";
        }

        private void CboMonHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLichThi();
        }

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
