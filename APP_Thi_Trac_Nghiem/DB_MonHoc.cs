using APP_Thi_Trac_Nghiem.QuanLiThiTracNghiemTableAdapters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP_Thi_Trac_Nghiem
{
    public class DB_MonHoc
    {
        private MONHOCTableAdapter daMonHoc;
        private KHOATableAdapter daKhoa;

        public DB_MonHoc()
        {
            daMonHoc = new MONHOCTableAdapter();
            daKhoa = new KHOATableAdapter();
        }

        public DataTable LoadMonHoc()
        {
            return daMonHoc.GetData();
        }

        public DataTable LoadKhoa()
        {
            return daKhoa.GetData();
        }

        public bool InsertMonHoc(string maMH, string tenMH, string maKhoa, int soTinChi)
        {
            try
            {
                daMonHoc.Insert(maMH, tenMH, maKhoa, soTinChi);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public bool UpdateMonHoc(string tenMH, string maKhoa, int soTinChi, string original_MaMH)
        {
            try
            {
                daMonHoc.UpdateQuery(
                    tenMH,        // TenMH mới
                    maKhoa,       // MaKhoa mới
                    soTinChi,     // SoTinChi mới
                    original_MaMH // WHERE MaMH = original_MaMH
                );

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi Update: " + ex.Message);
                return false;
            }
        }



        public bool DeleteMonHoc(string original_MaMH)
        {
            try
            {
                daMonHoc.DeleteQuery(original_MaMH);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi Delete: " + ex.Message);
                return false;
            }
        }
        public DataTable TimKiemMonHoc(string keyword)
        {
            // Lấy toàn bộ dữ liệu môn học
            DataTable dt = daMonHoc.GetData();

            // Nếu chuỗi tìm kiếm trống  trả toàn bộ
            if (string.IsNullOrWhiteSpace(keyword))
                return dt;

            // Lọc bằng DataView (cách tốt nhất)
            DataView dv = new DataView(dt);

            dv.RowFilter = $"MaMH LIKE '%{keyword}%' OR TenMH LIKE '%{keyword}%'";

            return dv.ToTable();
        }

    }
}
