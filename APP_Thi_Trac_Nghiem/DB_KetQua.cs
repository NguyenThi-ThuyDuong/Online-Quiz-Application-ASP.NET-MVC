using APP_Thi_Trac_Nghiem.QuanLiThiTracNghiemTableAdapters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APP_Thi_Trac_Nghiem
{
    public class DB_KetQua
    {

        private KETQUATableAdapter daKetQua = new KETQUATableAdapter();
        private BAITHITableAdapter daBaiThi = new BAITHITableAdapter();
        private HOCVIENTableAdapter daHocVien = new HOCVIENTableAdapter();
        private NGUOIDUNGTableAdapter daNguoiDung = new NGUOIDUNGTableAdapter();
        private LOPTableAdapter daLop = new LOPTableAdapter();
        private DETHITableAdapter daDeThi = new DETHITableAdapter();

        public DB_KetQua() { }

        /// <summary>
        /// </summary>
        public DataTable LoadKetQuaDayDu()
        {
            var adapter = new QuanLiThiTracNghiemTableAdapters.KETQUATableAdapter();
            return adapter.GetDatafull(); 
        }


        /// <summary>
        /// </summary>
        public bool XoaKetQua(int maKQ)
        {
            try
            {
                QuanLiThiTracNghiem ds = new QuanLiThiTracNghiem();
                daKetQua.Fill(ds.KETQUA);

                var row = ds.KETQUA.FindByMaKQ(maKQ);
                if (row == null)
                {
                    MessageBox.Show("Không tìm thấy kết quả cần xóa (MaKQ = " + maKQ + ")!");
                    return false;
                }

                row.Delete();
                daKetQua.Update(ds.KETQUA);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa kết quả: " + ex.Message);
                return false;
            }
        }

       
    }
}
