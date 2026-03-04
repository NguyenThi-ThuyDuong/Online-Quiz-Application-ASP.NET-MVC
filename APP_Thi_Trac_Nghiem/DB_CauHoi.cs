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
    public class DB_CauHoi
    {
        // Khai báo các TableAdapter từ DataSet
        QuanLiThiTracNghiem data = new QuanLiThiTracNghiem();
       QuanLiThiTracNghiemTableAdapters.CAUHOITableAdapter daCauHoi = new QuanLiThiTracNghiemTableAdapters.CAUHOITableAdapter();
        QuanLiThiTracNghiemTableAdapters.DAPANTableAdapter daDapAn = new QuanLiThiTracNghiemTableAdapters.DAPANTableAdapter();
        QuanLiThiTracNghiemTableAdapters.MONHOCTableAdapter daMonHoc = new QuanLiThiTracNghiemTableAdapters.MONHOCTableAdapter();
      

        public DB_CauHoi() { }

        // --- LOAD DATA ---
        public DataTable LoadMonHoc()
        {
            return daMonHoc.GetData();
        }

        public DataTable LoadCauHoiByMonHoc(string maMH)
        {
            try
            {
                return daCauHoi.GetDataByMaMH(maMH);
            }
            catch
            {
                return daCauHoi.GetData();
            }
        }

        public DataTable LoadDapAnByCauHoi(int maCH)
        {
            return daDapAn.GetDataByMaCH(maCH);
        }

        public bool KiemTraCauHoiTrung(string noiDung, string maMH)
        {
            var dt = daCauHoi.GetDataByNoiDung_MonHoc(noiDung, maMH);
            return dt.Rows.Count > 0;
        }
        public int? ThemCauHoi(string noiDung, string maMH, int doKho, int maGV, List<DapAn> listDapAn)
        {
            // Khai báo và khởi tạo maCH ở ngoài để có thể sử dụng cho logic rollback trong catch
            int maCH = -1;
            try
            {
                // KIỂM TRA TRÙNG CÂU HỎI
                if (KiemTraCauHoiTrung(noiDung, maMH))
                {
                    MessageBox.Show("Câu hỏi đã tồn tại trong môn này!");
                    return null;
                }

                // 1. Thêm câu hỏi → lấy ID tự tăng
                maCH = Convert.ToInt32(
          daCauHoi.InsertQuery(maMH, noiDung, (byte)doKho, maGV, DateTime.Now)
        );

                // 2. Thêm các đáp án
                foreach (var da in listDapAn)
                {
                    daDapAn.Insert(maCH, da.LuaChon.ToString(), da.NoiDung, da.IsCorrect);
                }

                return maCH; // trả về mã câu hỏi tự tăng
            }
            catch (Exception ex)
            {
                // Thêm logic Rollback nếu câu hỏi đã được chèn (maCH > 0) nhưng đáp án bị lỗi
                if (maCH > 0)
                {
                    try
                    {
                        // Xóa câu hỏi vừa thêm để đảm bảo tính toàn vẹn (atomicity)
                        daCauHoi.DeleteQuery(maCH);
                        MessageBox.Show("Lỗi thêm đáp án (ConstraintException)! Đã rollback và xóa câu hỏi vừa thêm. Chi tiết lỗi: " + ex.Message);
                    }
                    catch (Exception exRollback)
                    {
                        MessageBox.Show("Lỗi nghiêm trọng: Lỗi thêm đáp án VÀ không thể rollback câu hỏi (" + maCH + "). Chi tiết lỗi rollback: " + exRollback.Message);
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi thêm câu hỏi: " + ex.Message);
                }
                return null;
            }
        }
        public DataTable TimKiemCauHoi(string maMH, string keyword)
        {
            DataTable dt = LoadCauHoiByMonHoc(maMH);

            if (string.IsNullOrWhiteSpace(keyword))
                return dt;

            keyword = keyword.ToLower();

            // Lọc trong DataTable
            var rows = dt.AsEnumerable()
                .Where(r => r["NoiDung"].ToString().ToLower().Contains(keyword));

            if (!rows.Any())
                return dt.Clone(); // trả bảng rỗng

            return rows.CopyToDataTable();
        }



        // --- SỬA CÂU HỎI ---
        public bool SuaCauHoi(int maCH, string noiDung, int doKho, List<DapAn> listDapAn)
        {
            try
            {
                daCauHoi.UpdateQuery(noiDung, (byte)doKho, maCH);

                daDapAn.DeleteByMaCH(maCH);

                foreach (var da in listDapAn)
                {
                    daDapAn.Insert(maCH, da.LuaChon.ToString(), da.NoiDung, da.IsCorrect);
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
                return false;
            }
        }

        // --- XÓA CÂU HỎI ---
        public bool XoaCauHoi(int maCH)
        {
            try
            {
                daDapAn.DeleteByMaCH(maCH);
                daCauHoi.DeleteQuery(maCH);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
                return false;
            }
        }
    }
}
