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
    public partial class frmQuanLyCauHoi : Form
    {
        private readonly DB_CauHoi db = new DB_CauHoi();
        private bool isAdding = false;
        private int currentMaCH = -1;
        private string maGV;
        private string tenGV;

        // Lưu độ khó theo MaCH để khi chọn dòng có thể set lại combobox
        private readonly Dictionary<int, int> doKhoByMaCH = new Dictionary<int, int>();
        public frmQuanLyCauHoi(string ma, string ten)
        {
            InitializeComponent();


            // Gắn event
            this.Load += FrmQuanLyCauHoi_Load;
            this.btnThem.Click += BtnThem_Click;
            this.btnSua.Click += BtnSua_Click;
            this.btnLuu.Click += BtnLuu_Click;
            this.btnXoa.Click += BtnXoa_Click;
            this.dgvCauHoi.CellClick += DgvCauHoi_CellClick;
            this.cboMon.SelectedIndexChanged += CboMon_SelectedIndexChanged;
            this.btnTìmKiem.Click += BtnTìmKiem_Click;

            this.btnTrangChu.Click += BtnTrangChu_Click;
            this.btnQLCauHoi.Click += BtnQLCauHoi_Click;
            this.btnKetQua.Click += BtnKetQua_Click;
            this.btnThongTinGiangVien.Click += BtnThongTinGiangVien_Click;
            maGV = ma;
            tenGV = ten;
        }

        private void BtnTìmKiem_Click(object sender, EventArgs e)
        {
            if (cboMon.SelectedValue == null)
                return;

            string keyword = txtTimKiem.Text.Trim();
            string maMH = cboMon.SelectedValue.ToString();

            DataTable dtKQ = db.TimKiemCauHoi(maMH, keyword);

            LoadGrid_FromDataTable(dtKQ);
        }

        private void BtnThongTinGiangVien_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"Mã giáo viên: {maGV}\nHọ tên: {tenGV}",
                "Thông tin Giáo viên"
            );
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
            this.Close(); // quay về MainGiangVien
          
        }


        private void BtnQLCauHoi_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn đang ở trang Quản Lý câu hỏi!");
        }

        private void BtnKetQua_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmXemKetQua f = new frmXemKetQua(maGV, tenGV);
            f.ShowDialog();  // luôn xuất hiện trên cùng
            this.Close();    // hiện lại sau khi đóng dialog
        }




        private void CboMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isAdding && !btnLuu.Enabled) // tránh reload khi đang thao tác
            {
                LoadGrid();
            }
        }

        private void DgvCauHoi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCauHoi.Rows[e.RowIndex];

            if (row.Cells["ID"].Value == null) return;

            currentMaCH = Convert.ToInt32(row.Cells["ID"].Value);

            txtNoiDung.Text = row.Cells["NoiDung"].Value?.ToString();
            txtA.Text = row.Cells["sA"].Value?.ToString();
            txtB.Text = row.Cells["sB"].Value?.ToString();
            txtC.Text = row.Cells["sC"].Value?.ToString();
            txtD.Text = row.Cells["sD"].Value?.ToString();

            string dapAnDung = row.Cells["DapAn"].Value?.ToString();
            rdbA.Checked = dapAnDung == "A";
            rdbB.Checked = dapAnDung == "B";
            rdoC.Checked = dapAnDung == "C";
            rdoD.Checked = dapAnDung == "D";

            // Set lại combobox môn + mã môn
            if (row.Cells["MaMon"].Value != null)
            {
                string maMH = row.Cells["MaMon"].Value.ToString();
                cboMon.SelectedValue = maMH;
                txtMaMon.Text = maMH;
            }

            // Set độ khó nếu có
            if (doKhoByMaCH.TryGetValue(currentMaCH, out int doKho))
            {
                for (int i = 0; i < cbbDoKho.Items.Count; i++)
                {
                    if (cbbDoKho.Items[i].ToString() == doKho.ToString())
                    {
                        cbbDoKho.SelectedIndex = i;
                        break;
                    }
                }
            }

            // Khi chỉ chọn xem thì vẫn giữ Controls ở trạng thái khóa
            LockControls(true);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvCauHoi.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn câu hỏi để xóa!");
                return;
            }

            int maCH = Convert.ToInt32(dgvCauHoi.CurrentRow.Cells["ID"].Value);

            if (MessageBox.Show("Bạn có chắc muốn xóa câu hỏi này?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (db.XoaCauHoi(maCH))
                {
                    MessageBox.Show("Xóa câu hỏi thành công!");
                    LoadGrid();
                    ClearInputs();
                    LockControls(true);
                }
            }
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (cboMon.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn môn học!");
                return;
            }

            string maMH = cboMon.SelectedValue.ToString();
            string noiDung = txtNoiDung.Text.Trim();
            int doKho;

            if (string.IsNullOrWhiteSpace(noiDung))
            {
                MessageBox.Show("Nội dung câu hỏi không được để trống!");
                return;
            }

            if (cbbDoKho.SelectedItem == null || !int.TryParse(cbbDoKho.SelectedItem.ToString(), out doKho))
            {
                MessageBox.Show("Vui lòng chọn độ khó hợp lệ!");
                return;
            }

            // Lấy đáp án
            string a = txtA.Text.Trim();
            string b = txtB.Text.Trim();
            string c = txtC.Text.Trim();
            string d = txtD.Text.Trim();

            if (string.IsNullOrWhiteSpace(a) ||
                string.IsNullOrWhiteSpace(b) ||
                string.IsNullOrWhiteSpace(c) ||
                string.IsNullOrWhiteSpace(d))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ 4 phương án A, B, C, D!");
                return;
            }

            string dapAnDung = "";
            if (rdbA.Checked) dapAnDung = "A";
            else if (rdbB.Checked) dapAnDung = "B";
            else if (rdoC.Checked) dapAnDung = "C";
            else if (rdoD.Checked) dapAnDung = "D";

            if (string.IsNullOrEmpty(dapAnDung))
            {
                MessageBox.Show("Vui lòng chọn đáp án đúng (A/B/C/D)!");
                return;
            }

            // Chuẩn bị list đáp án
            var listDapAn = new List<DapAn>
            {
                new DapAn { LuaChon = 'A', NoiDung = a, IsCorrect = (dapAnDung == "A") },
                new DapAn { LuaChon = 'B', NoiDung = b, IsCorrect = (dapAnDung == "B") },
                new DapAn { LuaChon = 'C', NoiDung = c, IsCorrect = (dapAnDung == "C") },
                new DapAn { LuaChon = 'D', NoiDung = d, IsCorrect = (dapAnDung == "D") }
            };

            try
            {
                if (isAdding)
                {
                    int maGV = 1; // hoặc lấy theo tài khoản hiện tại
                    int? maCHMoi = db.ThemCauHoi(noiDung, maMH, doKho, maGV, listDapAn);

                    if (maCHMoi.HasValue)
                    {
                        MessageBox.Show($"Thêm câu hỏi thành công! Mã câu hỏi: {maCHMoi.Value}");
                        currentMaCH = maCHMoi.Value; // lưu vào biến form nếu cần dùng sau
                    }
                }
                else
                {
                    if (currentMaCH <= 0)
                    {
                        MessageBox.Show("Không xác định được mã câu hỏi đang sửa!");
                        return;
                    }

                    if (db.SuaCauHoi(currentMaCH, noiDung, doKho, listDapAn))
                    {
                        MessageBox.Show("Cập nhật câu hỏi thành công!");
                    }
                }

                LockControls(true);
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu câu hỏi: " + ex.Message);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (dgvCauHoi.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một câu hỏi để sửa!");
                return;
            }

            isAdding = false;
            LockControls(false);
            txtNoiDung.Focus();
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            ClearInputs();
            LockControls(false);
            txtNoiDung.Focus();
            currentMaCH = -1;
           
            
        }

        private void FrmQuanLyCauHoi_Load(object sender, EventArgs e)
        {
            // Độ khó (tùy bạn chỉnh lại text)
            cbbDoKho.Items.Clear();
            cbbDoKho.Items.Add("1"); // Dễ
            cbbDoKho.Items.Add("2"); // Trung bình
            cbbDoKho.Items.Add("3"); // Khó

            // Load danh sách môn học
            DataTable dtMon = db.LoadMonHoc();
            cboMon.DataSource = dtMon;
            cboMon.DisplayMember = "TenMH";   // giả sử cột này tồn tại
            cboMon.ValueMember = "MaMH";

            if (cboMon.Items.Count > 0)
            {
                cboMon.SelectedIndex = 0;
            }

            // Không auto generate cột; mình tự dùng cột đã tạo trong Designer
            dgvCauHoi.AutoGenerateColumns = false;

            LockControls(true);
            LoadGrid();
        }


        private void LockControls(bool isLock)
        {
            txtNoiDung.Enabled = !isLock;
            txtA.Enabled = !isLock;
            txtB.Enabled = !isLock;
            txtC.Enabled = !isLock;
            txtD.Enabled = !isLock;

            rdbA.Enabled = !isLock;
            rdbB.Enabled = !isLock;
            rdoC.Enabled = !isLock;
            rdoD.Enabled = !isLock;

            cbbDoKho.Enabled = !isLock;
            cboMon.Enabled = isLock; // khi đang sửa/thêm, không cho đổi môn

            btnThem.Enabled = isLock; // Thêm
            btnSua.Enabled = isLock;
            btnXoa.Enabled = isLock;
            btnLuu.Enabled = !isLock;
        }

        private void ClearInputs()
        {
            txtNoiDung.Clear();
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            txtD.Clear();

            rdbA.Checked = false;
            rdbB.Checked = false;
            rdoC.Checked = false;
            rdoD.Checked = false;

            if (cbbDoKho.Items.Count > 0)
                cbbDoKho.SelectedIndex = 0;
        }

        private void LoadGrid()
        {
            dgvCauHoi.Rows.Clear();
            doKhoByMaCH.Clear();

            if (cboMon.SelectedValue == null)
                return;

            string maMH = cboMon.SelectedValue.ToString();
            txtMaMon.Text = maMH;

            DataTable dtCauHoi = db.LoadCauHoiByMonHoc(maMH);

            foreach (DataRow row in dtCauHoi.Rows)
            {
                // Giả sử cột trong bảng CAUHOI: MaCH, NoiDung, DoKho, MaMH
                int maCH = Convert.ToInt32(row["MaCH"]);
                string noiDung = row["NoiDung"].ToString();
                int doKho = Convert.ToInt32(row["DoKho"]);

                doKhoByMaCH[maCH] = doKho;

                // Lấy đáp án cho câu hỏi này
                DataTable dtDapAn = db.LoadDapAnByCauHoi(maCH);

                string sA = "", sB = "", sC = "", sD = "";
                string dapAnDung = "";

                foreach (DataRow daRow in dtDapAn.Rows)
                {
                    string luaChon = daRow["LuaChon"].ToString().ToUpper();
                    string noiDungDA = daRow["NoiDung"].ToString();
                    bool isCorrect = Convert.ToBoolean(daRow["IsCorrect"]);

                    switch (luaChon)
                    {
                        case "A":
                            sA = noiDungDA;
                            if (isCorrect) dapAnDung = "A";
                            break;
                        case "B":
                            sB = noiDungDA;
                            if (isCorrect) dapAnDung = "B";
                            break;
                        case "C":
                            sC = noiDungDA;
                            if (isCorrect) dapAnDung = "C";
                            break;
                        case "D":
                            sD = noiDungDA;
                            if (isCorrect) dapAnDung = "D";
                            break;
                    }
                }

                // Thêm dòng vào grid: ID, NoiDung, sA, sB, sC, sD, DapAn, MaMon
                dgvCauHoi.Rows.Add(maCH, noiDung, sA, sB, sC, sD, dapAnDung, maMH);
            }

            dgvCauHoi.ClearSelection();
            currentMaCH = -1;
        }
        private void LoadGrid_FromDataTable(DataTable dtCauHoi)
        {
            dgvCauHoi.Rows.Clear();
            doKhoByMaCH.Clear();

            foreach (DataRow row in dtCauHoi.Rows)
            {
                int maCH = Convert.ToInt32(row["MaCH"]);
                string noiDung = row["NoiDung"].ToString();
                int doKho = Convert.ToInt32(row["DoKho"]);
                string maMH = row["MaMH"].ToString();

                doKhoByMaCH[maCH] = doKho;

                // Load đáp án
                DataTable dtDapAn = db.LoadDapAnByCauHoi(maCH);

                string sA = "", sB = "", sC = "", sD = "";
                string dapAnDung = "";

                foreach (DataRow daRow in dtDapAn.Rows)
                {
                    string luaChon = daRow["LuaChon"].ToString().ToUpper();
                    string nd = daRow["NoiDung"].ToString();
                    bool isCorrect = Convert.ToBoolean(daRow["IsCorrect"]);

                    switch (luaChon)
                    {
                        case "A": sA = nd; if (isCorrect) dapAnDung = "A"; break;
                        case "B": sB = nd; if (isCorrect) dapAnDung = "B"; break;
                        case "C": sC = nd; if (isCorrect) dapAnDung = "C"; break;
                        case "D": sD = nd; if (isCorrect) dapAnDung = "D"; break;
                    }
                }

                dgvCauHoi.Rows.Add(maCH, noiDung, sA, sB, sC, sD, dapAnDung, maMH);
            }

            dgvCauHoi.ClearSelection();
        }

    }
}
