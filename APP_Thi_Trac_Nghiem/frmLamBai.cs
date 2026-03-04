using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace APP_Thi_Trac_Nghiem
{
    public partial class frmLamBai : Form
    {

        private string _maND;
        private string _hoTen;
        private string _maMon;
        private int _index = 0;
        private int _diem = 0;
        private QuanLiThiTracNghiem.CAUHOIDataTable dsCauHoi;
        private Dictionary<int, string> cauTraLoi = new Dictionary<int, string>();
        private Timer timer;
        private int thoiGianConLai = 1800; // 30 phút = 1800 giây
        private Button[] btnCauHoi;
        private DB_LamBai dbLamBai;

        private int _maDe; // thêm biến lưu mã đề

        public frmLamBai(string maND, string hoTen, string maMon, int maDe)
        {
            InitializeComponent();
            _maND = maND;
            _hoTen = hoTen;
            _maMon = maMon;
            _maDe = maDe; // lưu mã đề
            dbLamBai = new DB_LamBai();

            this.Load += FrmLamBai_Load;

            btnDau.Click += BtnDau_Click;
            btnTruoc.Click += BtnTruoc_Click;
            btnSau.Click += BtnSau_Click;
            btnCuoi.Click += BtnCuoi_Click;
            btnNopBai.Click += BtnNopBai_Click;
        }


        private void FrmLamBai_Load(object sender, EventArgs e)
        {
            try
            {
                // ⛔ KIỂM TRA ĐÃ LÀM CHƯA
                if (dbLamBai.DaLamBai(_maND, _maDe))
                {
                    MessageBox.Show(
                        " Bạn đã làm đề thi này rồi!\nMỗi sinh viên chỉ được làm 1 lần.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    this.Close();
                    return;
                }

                thoiGianConLai = dbLamBai.LayThoiGianTheoDe(_maDe) * 60;

                lblTenTS.Text = _hoTen;
                lblMaMon.Text = _maMon;

                dsCauHoi = dbLamBai.LayCauHoiTheoDe(_maDe);

                if (dsCauHoi.Rows.Count > 0)
                {
                    lblSoCauHoi.Text = dsCauHoi.Rows.Count.ToString();
                    TaoGridCauHoi();
                    _index = 0;
                    HienThiCauHoi(_index);
                    KhoiDongTimer();
                }
                else
                {
                    MessageBox.Show("Không có câu hỏi nào cho đề này!");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }



        #region Grid câu hỏi
        private void TaoGridCauHoi()
        {
            int soCau = dsCauHoi.Rows.Count;
            btnCauHoi = new Button[soCau];

            int buttonSize = 45;
            int spacing = 5;
            int columns = 5;   // SỬA TẠI ĐÂY: mỗi hàng 5 câu

            for (int i = 0; i < soCau; i++)
            {
                Button btn = new Button();
                btn.Size = new Size(buttonSize, buttonSize);
                btn.Text = (i + 1).ToString();
                btn.Tag = i;
                btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.Gray;
                btn.Cursor = Cursors.Hand;

                int row = i / columns;
                int col = i % columns;
                btn.Location = new Point(col * (buttonSize + spacing), row * (buttonSize + spacing));

                btn.Click += BtnCauHoi_Click;
                pnlGridCauHoi.Controls.Add(btn);
                btnCauHoi[i] = btn;
            }
        }


        private void BtnCauHoi_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int cauSo = (int)btn.Tag;

            LuuCauTraLoi();
            _index = cauSo;
            HienThiCauHoi(_index);
        }

        private void CapNhatMauGrid()
        {
            for (int i = 0; i < btnCauHoi.Length; i++)
            {
                if (i == _index)
                {
                    btnCauHoi[i].BackColor = Color.Orange;
                }
                else if (cauTraLoi.ContainsKey(i))
                {
                    btnCauHoi[i].BackColor = Color.LightBlue;
                }
                else
                {
                    btnCauHoi[i].BackColor = Color.White;
                }
            }
        }
        #endregion

        #region Hiển thị câu hỏi
        private void HienThiCauHoi(int index)
        {
            var row = dsCauHoi[index];

            lblSoCau.Text = $"Câu {index + 1}";
            lblNoiDung.Text = row.NoiDung;

            // Lấy đáp án từ DB
            var dapans = dbLamBai.LayDapAn(row.MaCH);

            rdoA.Text = "A. " + (dapans.FirstOrDefault(da => da.LuaChon == "A")?.NoiDung ?? "");
            rdoB.Text = "B. " + (dapans.FirstOrDefault(da => da.LuaChon == "B")?.NoiDung ?? "");
            rdoC.Text = "C. " + (dapans.FirstOrDefault(da => da.LuaChon == "C")?.NoiDung ?? "");
            rdoD.Text = "D. " + (dapans.FirstOrDefault(da => da.LuaChon == "D")?.NoiDung ?? "");

            // Load câu trả lời đã chọn
            rdoA.Checked = rdoB.Checked = rdoC.Checked = rdoD.Checked = false;
            if (cauTraLoi.ContainsKey(index))
            {
                string traLoi = cauTraLoi[index];
                if (traLoi == "A") rdoA.Checked = true;
                else if (traLoi == "B") rdoB.Checked = true;
                else if (traLoi == "C") rdoC.Checked = true;
                else if (traLoi == "D") rdoD.Checked = true;
            }

            CapNhatMauGrid();
            btnCauHoi[index].BackColor = Color.Orange;
        }

        private void LuuCauTraLoi()
        {
            string dapAn = "";
            if (rdoA.Checked) dapAn = "A";
            else if (rdoB.Checked) dapAn = "B";
            else if (rdoC.Checked) dapAn = "C";
            else if (rdoD.Checked) dapAn = "D";

            if (!string.IsNullOrEmpty(dapAn))
            {
                cauTraLoi[_index] = dapAn;
            }
            else
            {
                cauTraLoi.Remove(_index);
            }
        }
        #endregion

        #region Timer
        private void KhoiDongTimer()
        {
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            thoiGianConLai--;

            int phut = thoiGianConLai / 60;
            int giay = thoiGianConLai % 60;
            lblTimer.Text = $"{phut:D2}:{giay:D2}:{0:D2}";

            if (thoiGianConLai < 300)
            {
                lblTimer.ForeColor = Color.Red;
            }

            if (thoiGianConLai <= 0)
            {
                timer.Stop();
                MessageBox.Show("Hết giờ làm bài!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NopBai();
            }
        }
        #endregion

        #region Navigation buttons
        private void BtnDau_Click(object sender, EventArgs e)
        {
            LuuCauTraLoi();
            _index = 0;
            HienThiCauHoi(_index);
        }

        private void BtnTruoc_Click(object sender, EventArgs e)
        {
            if (_index > 0)
            {
                LuuCauTraLoi();
                _index--;
                HienThiCauHoi(_index);
            }
        }

        private void BtnSau_Click(object sender, EventArgs e)
        {
            if (_index < dsCauHoi.Rows.Count - 1)
            {
                LuuCauTraLoi();
                _index++;
                HienThiCauHoi(_index);
            }
        }

        private void BtnCuoi_Click(object sender, EventArgs e)
        {
            LuuCauTraLoi();
            _index = dsCauHoi.Rows.Count - 1;
            HienThiCauHoi(_index);
        }
        #endregion

        #region Nộp bài
        private void BtnNopBai_Click(object sender, EventArgs e)
        {
            LuuCauTraLoi();

            int chuaLam = dsCauHoi.Rows.Count - cauTraLoi.Count;
            string thongBao = chuaLam > 0
                ? $"Bạn còn {chuaLam} câu chưa làm!\n\nBạn có chắc muốn nộp bài?"
                : "Bạn có chắc muốn nộp bài?";

            if (MessageBox.Show(thongBao, "Xác nhận nộp bài",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                NopBai();
            }
        }
        private void NopBai()
        {
            timer?.Stop();
            LuuCauTraLoi();

            try
            {
                // Tính điểm thông qua DB layer
                _diem = dbLamBai.TinhDiem(dsCauHoi, cauTraLoi);

                // Lấy thông tin thí sinh
                string maND = UserSession.MaND;   // mã học sinh
                string hoTen = UserSession.HoTen; // họ tên học sinh

                // Lưu kết quả chính xác
                int maBai = dbLamBai.LuuKetQua(maND, _maDe, _diem, dsCauHoi.Rows.Count);

                // Hiển thị thông tin người dùng và kết quả trước khi đóng form
                MessageBox.Show(
                    $"✅ Hoàn thành bài thi!\n\n" +
                    $"Thí sinh: {hoTen} (Mã: {maND})\n" +
                    $"Số câu đúng: {_diem}/{dsCauHoi.Rows.Count}\n" +
                    $"Điểm: {_diem}\n" +
                    $"Mã bài thi: {maBai}",
                    "Kết quả",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        #endregion

    }
}
