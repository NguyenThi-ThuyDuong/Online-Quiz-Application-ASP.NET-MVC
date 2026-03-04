using System;
using System.Data;
using System.Windows.Forms;

namespace APP_Thi_Trac_Nghiem
{
    public partial class frmNhapThongTinThi : Form
    {
        private string _maSV;
        private string _hoTen;

        private DB_LichThi dbLichThi = new DB_LichThi();
        private DB_XemLichThiSV dbLoad = new DB_XemLichThiSV();

        private DataTable dtLichThi;

        public frmNhapThongTinThi(string maSV, string hoTen)
        {
            InitializeComponent();
            _maSV = maSV;
            _hoTen = hoTen;

            this.Load += FrmNhapThongTinThi_Load;
            btnBatDau.Click += BtnBatDau_Click;
            cboLichThi.SelectedIndexChanged += CboLichThi_SelectedIndexChanged;
            btnHuy.Click += (s, e) => this.Close();
        }

        private void FrmNhapThongTinThi_Load(object sender, EventArgs e)
        {
            lblHoTen.Text = $"Thí sinh: {_hoTen} ({_maSV})";
            LoadLichThiHomNay();
        }


        // ============================================================
        // ⭐ LOAD LỊCH THI – CHUẨN (dùng stored procedure mới của bạn)
        // ============================================================
        private void LoadLichThiHomNay()
        {
            // Lấy từ Stored Procedure đã sửa (đảm bảo có MaDe, MaLich, IsActive)
            dtLichThi = dbLoad.LoadLichThi();

            DateTime now = DateTime.Now;

            // Tạo bảng sau khi lọc
            DataTable dt = dtLichThi.Clone();

            foreach (DataRow r in dtLichThi.Rows)
            {
                // ❗ lọc Active
                if (r.Table.Columns.Contains("IsActive"))
                {
                    if (!Convert.ToBoolean(r["IsActive"]))
                        continue;
                }

                DateTime ngayThi = Convert.ToDateTime(r["NgayThi"]);
                TimeSpan gioBD = TimeSpan.Parse(r["GioBatDau"].ToString());

                // ❗ chỉ cho xem lịch thi đúng ngày và đúng giờ
                if (ngayThi.Date == now.Date && now.TimeOfDay >= gioBD)
                {
                    dt.ImportRow(r);
                }
            }

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Hiện tại bạn không có lịch thi nào trong thời gian này.", "Thông báo");
                btnBatDau.Enabled = false;
                return;
            }

            // ✔ Hiển thị dạng đẹp trong combobox
            foreach (DataRow r in dt.Rows)
            {
                DateTime ngayThi = Convert.ToDateTime(r["NgayThi"]);
                TimeSpan gioBD = TimeSpan.Parse(r["GioBatDau"].ToString());

                r["TenMH"] = $"{ngayThi:dd/MM} | {gioBD:hh\\:mm} | {r["TenMH"]} | {r["TenDe"]}";
            }

            cboLichThi.DataSource = dt;
            cboLichThi.DisplayMember = "TenMH";
            cboLichThi.ValueMember = "MaLich";
        }


        // ============================================================
        // ⭐ KHI CHỌN LỊCH THI – luôn lấy được MaDe, MaLich
        // ============================================================
        private void CboLichThi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLichThi.SelectedIndex < 0) return;

            DataRowView r = (DataRowView)cboLichThi.SelectedItem;

            // Luôn tồn tại vì SP đã trả MaDe + MaLich
            txtMaDe.Text = r["MaDe"].ToString();
            txtMaLich.Text = r["MaLich"].ToString();
        }


        // ============================================================
        // ⭐ BẮT ĐẦU THI – mở form thi đúng đề, đúng môn
        // ============================================================
        private void BtnBatDau_Click(object sender, EventArgs e)
        {
            if (cboLichThi.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn lịch thi!", "Thông báo");
                return;
            }

            DataRowView r = (DataRowView)cboLichThi.SelectedItem;

            int maDe = Convert.ToInt32(r["MaDe"]);
            string maMon = dbLichThi.LayMaMonTheoDe(maDe);

            frmLamBai frm = new frmLamBai(
                _maSV,
                _hoTen,
                maMon,
                maDe
            );

            this.Hide();
            frm.ShowDialog();
            this.Show();
        }
    }
}
