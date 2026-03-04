using APP_Thi_Trac_Nghiem.QuanLiThiTracNghiemTableAdapters;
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
    public partial class frmNhapThongTinThi : Form
    {
        private string _maND;
        private string _hoTen;
        public frmNhapThongTinThi(string maND, string hoTen)
        {
            InitializeComponent();
            this.btnBatDau.Click += BtnBatDau_Click;
            this.btnHuy.Click += BtnHuy_Click;
            this.Load += FrmNhapThongTinThi_Load;
            _maND = maND;
            _hoTen = hoTen;
        }

        private void FrmNhapThongTinThi_Load(object sender, EventArgs e)
        {
            lblHoTen.Text = "Thí sinh: " + _hoTen;

            try
            {
                var adapter = new MONHOCTableAdapter();
                var data = adapter.GetData();
                cboMonHoc.DataSource = data;
                cboMonHoc.DisplayMember = "TenMH";
                cboMonHoc.ValueMember = "MaMH";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải môn học: " + ex.Message);
            }
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void BtnBatDau_Click(object sender, EventArgs e)
        {
            if (cboMonHoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn môn học!");
                return;
            }

            string maMon = cboMonHoc.SelectedValue.ToString();

            frmLamBai frm = new frmLamBai(_maND, _hoTen, maMon);
            this.Hide();
            frm.ShowDialog();
            this.Close();
        }
    }
}
