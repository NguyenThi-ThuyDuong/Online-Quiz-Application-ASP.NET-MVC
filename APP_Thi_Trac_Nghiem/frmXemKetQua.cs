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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace APP_Thi_Trac_Nghiem
{
    public partial class frmXemKetQua : Form
    {
        private DB_KetQua dbKetQua = new DB_KetQua();
        private DataTable dtKetQua;
        private string maGV;
        private string tenGV;

        public frmXemKetQua(string ma, string ten)
        {
            InitializeComponent();
            maGV = ma;
            tenGV = ten;

            // Gắn event
            this.Load += FrmXemKetQua_Load;
            this.btnXoa.Click += BtnXoa_Click;
            //chuyển form chức năng
            this.btnKetQua.Click += BtnKetQua_Click;
            this.btnTrangChu.Click += BtnTrangChu_Click;
           
            this.btnThongTinGiangVien.Click += BtnThongTinGiangVien_Click;
            this.btnQLCauHoi.Click += BtnQLCauHoi_Click;
            this.btnTìmKiem.Click += BtnTimKiem_Click;




            // Xử lý placeholder ô tìm kiếm
            this.txtTimKiem.Enter += (s, e) =>
            {
                if (txtTimKiem.Text == "Tìm kiếm theo tên sinh viên")
                    txtTimKiem.Text = "";
                txtTimKiem.ForeColor = System.Drawing.Color.Black;
            };



        }

        private void BtnTrangChu_Click(object sender, EventArgs e)
        {
            this.Close();
           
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
        private void BtnQLCauHoi_Click(object sender, EventArgs e)
        {

            this.Hide();
            frmQuanLyCauHoi f = new frmQuanLyCauHoi(maGV, tenGV);
            f.ShowDialog();  // luôn xuất hiện trên cùng
            
            this.Close();



        }

        private void BtnThongTinGiangVien_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"Mã giáo viên: {maGV}\nHọ tên: {tenGV}",
                "Thông tin Giáo viên",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }




        private void BtnKetQua_Click(object sender, EventArgs e)
        {
            frmXemKetQua f = new frmXemKetQua(maGV, tenGV);
            this.Hide();
            f.ShowDialog();
            this.Close();

        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTKetQua.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một kết quả để xóa!");
                return;
            }

            if (!int.TryParse(dgvTKetQua.CurrentRow.Cells["Column1"].Value?.ToString(), out int maKQ))
            {
                MessageBox.Show("Không lấy được mã kết quả để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa kết quả này?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (dbKetQua.XoaKetQua(maKQ))
                {
                    MessageBox.Show("Xóa kết quả thành công!");
                    LoadKetQua();
                }
                else
                {
                    MessageBox.Show("Xóa kết quả thất bại!");
                }
            }
        }


        private void BtnTimKiem_Click(object sender, EventArgs e)
        {
            if (dtKetQua == null) return;

            string keyword = txtTimKiem.Text.Trim();
            DataView dv = dtKetQua.DefaultView;

            if (!string.IsNullOrEmpty(keyword) &&
                keyword != "Tìm kiếm theo tên sinh viên")
            {
                string safe = keyword.Replace("'", "''");
                dv.RowFilter = $"HoTen LIKE '%{safe}%'";
            }
            else
            {
                dv.RowFilter = "";
            }

            dgvTKetQua.DataSource = dv.ToTable();
        }

        private void FrmXemKetQua_Load(object sender, EventArgs e)
        {
            dgvTKetQua.AutoGenerateColumns = false;

            // Các cột trong DataTable trả về từ DB_KetQua:
            dgvTKetQua.Columns["Column1"].DataPropertyName = "MaKQ";
            dgvTKetQua.Columns["Column2"].DataPropertyName = "HoTen";
            dgvTKetQua.Columns["Column3"].DataPropertyName = "TenLop";
            dgvTKetQua.Columns["Column4"].DataPropertyName = "TenDeThi";
            dgvTKetQua.Columns["Column5"].DataPropertyName = "TongCau";
            dgvTKetQua.Columns["Column6"].DataPropertyName = "SoDung";
            dgvTKetQua.Columns["Column7"].DataPropertyName = "Diem";
            dgvTKetQua.Columns["Column8"].DataPropertyName = "NgayCham";

            LoadKetQua();
        }
        private void LoadKetQua()
        {
            string ma = UserSession.MaND;
            string ten = UserSession.HoTen;
            dtKetQua = dbKetQua.LoadKetQuaDayDu();
            dgvTKetQua.DataSource = dtKetQua;
            dgvTKetQua.ClearSelection();
        }






    }
}
