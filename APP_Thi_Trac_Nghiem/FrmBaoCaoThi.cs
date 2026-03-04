using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace APP_Thi_Trac_Nghiem
{
    public partial class FrmBaoCaoThi : Form
    {
        // Chuỗi kết nối của bạn
        string connStr = @"Data Source=HP;Initial Catalog=QL_TRAC_NGHIEM_CLEAN;User ID=sa;Password=12345;TrustServerCertificate=True";

        public FrmBaoCaoThi()
        {
            InitializeComponent();

            this.Load += FrmBaoCaoThi_Load;
            btnLoad.Click += BtnLoad_Click;
            btnExcel.Click += BtnExcel_Click;
            btnIn.Click += BtnIn_Click;
            btnClose.Click += (s, e) => Close();
        }

        private void FrmBaoCaoThi_Load(object sender, EventArgs e)
        {
            crystalReportViewer1.Visible = false;
            dgvKetQua.Visible = true;

            // 1. Tải danh sách đề thi vào ComboBox ngay khi mở form
            LoadCboDeThi();

            // 2. Tải dữ liệu lên lưới (Tải tất cả để xem trước)
            LoadDataToGrid();
        }

        // --- HÀM TẢI COMBOBOX ĐỀ THI ---
        private void LoadCboDeThi()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    // Lấy Mã và Tên để hiển thị
                    string sql = "SELECT MaDe, TenDe FROM DETHI";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboDeThi.DataSource = dt;
                    cboDeThi.DisplayMember = "TenDe"; // Hiển thị tên
                    cboDeThi.ValueMember = "MaDe";    // Giá trị ngầm là Mã
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đề thi: " + ex.Message);
            }
        }

        // --- HÀM LẤY DỮ LIỆU KẾT QUẢ TỪ SQL (LẤY HẾT) ---
        private DataTable LayDuLieuBaoCao()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    // Lấy thêm MaDe để tí nữa lọc
                    string sql = @"
                        SELECT 
                            hv.MaHV,
                            nd.HoTen AS TenHocVien, 
                            dt.MaDe, -- Cần cột này để lọc
                            dt.TenDe,
                            kq.NgayCham,
                            kq.SoDung,
                            kq.Diem
                        FROM KETQUA kq
                        JOIN BAITHI bt ON kq.MaBai = bt.MaBai
                        JOIN DETHI dt ON bt.MaDe = dt.MaDe
                        JOIN HOCVIEN hv ON bt.MaHV = hv.MaHV
                        JOIN NGUOIDUNG nd ON hv.MaND = nd.MaND";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy dữ liệu SQL: " + ex.Message);
            }
            return dt;
        }

        private void LoadDataToGrid()
        {
            DataTable dt = LayDuLieuBaoCao();
            if (dt.Rows.Count > 0) dgvKetQua.DataSource = dt;
        }

        // --- NÚT TẢI DỮ LIỆU (Xem tất cả trên lưới) ---
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            crystalReportViewer1.Visible = false;
            dgvKetQua.Visible = true;
            LoadDataToGrid();
        }

        // --- NÚT IN (LỌC THEO COMBOBOX) ---
        private void BtnIn_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã chọn đề chưa
            if (cboDeThi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Đề Thi cần in trong danh sách!");
                cboDeThi.Focus();
                return;
            }

            // Lấy Mã Đề từ ComboBox (ép kiểu về int an toàn)
            int maDeChon;
            if (!int.TryParse(cboDeThi.SelectedValue.ToString(), out maDeChon))
            {
                MessageBox.Show("Mã đề thi không hợp lệ!");
                return;
            }

            // 2. Lấy toàn bộ dữ liệu từ SQL
            DataTable dtSQL = LayDuLieuBaoCao();

            if (dtSQL.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu trong hệ thống!");
                return;
            }

            // 3. LỌC DỮ LIỆU theo Mã Đề đã chọn
            DataView dv = dtSQL.DefaultView;
            dv.RowFilter = "MaDe = " + maDeChon; // Lọc các dòng có MaDe trùng với combobox

            DataTable dtFiltered = dv.ToTable();

            if (dtFiltered.Rows.Count == 0)
            {
                MessageBox.Show("Đề thi này (" + cboDeThi.Text + ") chưa có sinh viên nào thi!");
                return;
            }

            // 4. Đổ dữ liệu ĐÃ LỌC vào DataSet
            dsBaoCaoThi dsReport = new dsBaoCaoThi();

            foreach (DataRow rowSQL in dtFiltered.Rows)
            {
                DataRow rowRpt = dsReport.Tables["dtKetQuaThi"].NewRow();

                // Map dữ liệu
                rowRpt["MaHV"] = rowSQL["MaHV"];
                rowRpt["HoTen"] = rowSQL["TenHocVien"];
                rowRpt["TenDe"] = rowSQL["TenDe"];

                if (rowSQL["NgayCham"] != DBNull.Value)
                    rowRpt["NgayThi"] = Convert.ToDateTime(rowSQL["NgayCham"]).ToString("dd/MM/yyyy");

                double diem = 0;
                if (rowSQL["Diem"] != DBNull.Value)
                    diem = Convert.ToDouble(rowSQL["Diem"]);
                rowRpt["Diem"] = diem;

                rowRpt["SoDung"] = rowSQL["SoDung"] != DBNull.Value ? rowSQL["SoDung"].ToString() : "0";
                rowRpt["XepLoai"] = diem >= 5.0 ? "Đạt" : "Rớt";

                dsReport.Tables["dtKetQuaThi"].Rows.Add(rowRpt);
            }

            // 5. Hiển thị Report
            // Lưu ý: Đảm bảo tên file report của bạn là rptKetQuaThi (hoặc rptKetQuaThi tùy file bạn tạo)
            rptKetQuaThi rpt = new rptKetQuaThi();
            rpt.SetDataSource(dsReport);

            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.Refresh();

            dgvKetQua.Visible = false;
            crystalReportViewer1.Visible = true;
        }

        // --- GIỮ NGUYÊN NÚT EXCEL ---
        private void BtnExcel_Click(object sender, EventArgs e)
        {
            if (dgvKetQua.Rows.Count == 0) return;
            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV File|*.csv", FileName = "BaoCaoThi.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    for (int i = 0; i < dgvKetQua.Columns.Count; i++)
                    {
                        sw.Write(dgvKetQua.Columns[i].HeaderText);
                        if (i < dgvKetQua.Columns.Count - 1) sw.Write(",");
                    }
                    sw.WriteLine();
                    foreach (DataGridViewRow row in dgvKetQua.Rows)
                    {
                        for (int i = 0; i < dgvKetQua.Columns.Count; i++)
                        {
                            sw.Write(row.Cells[i].Value?.ToString());
                            if (i < dgvKetQua.Columns.Count - 1) sw.Write(",");
                        }
                        sw.WriteLine();
                    }
                }
                MessageBox.Show("Xuất CSV thành công!");
            }
        }
    }
}