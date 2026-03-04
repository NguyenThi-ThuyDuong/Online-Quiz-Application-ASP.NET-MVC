using APP_Thi_Trac_Nghiem.QuanLiThiTracNghiemTableAdapters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP_Thi_Trac_Nghiem
{
    public class DB_LamBai
    {
        // Lấy danh sách câu hỏi theo môn học
        public QuanLiThiTracNghiem.CAUHOIDataTable LayCauHoi(string maMon)
        {
            try
            {
                CAUHOITableAdapter cauHoiAdapter = new CAUHOITableAdapter();
                var allRows = cauHoiAdapter.GetData().Where(row => row.MaMH == maMon);

                QuanLiThiTracNghiem.CAUHOIDataTable dt = new QuanLiThiTracNghiem.CAUHOIDataTable();
                foreach (var r in allRows)
                {
                    dt.ImportRow(r);
                }

                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy câu hỏi: " + ex.Message);
            }
        }

        // Lấy danh sách đáp án theo mã câu hỏi
        public List<QuanLiThiTracNghiem.DAPANRow> LayDapAn(int maCauHoi)
        {
            try
            {
                var dapAnAdapter = new DAPANTableAdapter();
                return dapAnAdapter.GetData()
                    .Where(da => da.MaCH == maCauHoi)
                    .OrderBy(da => da.LuaChon)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy đáp án: " + ex.Message);
            }
        }

        // Kiểm tra đáp án đúng
        public string LayDapAnDung(string maCauHoi)
        {
            try
            {
                var dapAnAdapter = new DAPANTableAdapter();
                var dapAnDung = dapAnAdapter.GetData()
                    .FirstOrDefault(da => da.MaCH.ToString() == maCauHoi && da.IsCorrect);

                return dapAnDung?.LuaChon?.Trim() ?? "";
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy đáp án đúng: " + ex.Message);
            }
        }

        // Tính điểm bài thi
        public int TinhDiem(QuanLiThiTracNghiem.CAUHOIDataTable dsCauHoi, Dictionary<int, string> cauTraLoi)
        {
            int diem = 0;
            var dapAnAdapter = new DAPANTableAdapter();

            for (int i = 0; i < dsCauHoi.Rows.Count; i++)
            {
                if (!cauTraLoi.ContainsKey(i)) continue;

                var cauHoiRow = dsCauHoi[i];
                var dapAnDung = dapAnAdapter.GetData()
                    .FirstOrDefault(da => da.MaCH == cauHoiRow.MaCH && da.IsCorrect);

                if (dapAnDung != null)
                {
                    string luaChonDung = (dapAnDung.LuaChon ?? "").Trim();
                    if (cauTraLoi[i] == luaChonDung)
                    {
                        diem++;
                    }
                }
            }

            return diem;
        }

        // Lưu kết quả bài thi
        public int LuuKetQua(string maND, string maMon, int diem, int tongCau)
        {
            try
            {
                // Lấy mã đề thi
                var deThiAdapter = new DETHITableAdapter();
                var dsDe = deThiAdapter.GetData().Where(de => de.MaMH.ToString() == maMon).ToList();

                if (dsDe.Count == 0)
                {
                    throw new Exception("Không tìm thấy đề thi cho môn này!");
                }

                int maDe = dsDe.First().MaDe;
                int maHV = Convert.ToInt32(maND);

                // Tạo bài thi mới
                var baiThiAdapter = new BAITHITableAdapter();
                baiThiAdapter.Insert(maHV, maDe, DateTime.Now, DateTime.Now, "Completed");
                int maBai = baiThiAdapter.GetData().OrderByDescending(r => r.MaBai).First().MaBai;

                // Lưu kết quả
                var kqAdapter = new KETQUATableAdapter();
                kqAdapter.Insert(maBai, tongCau, diem, diem, DateTime.Now);

                return maBai;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lưu kết quả: " + ex.Message);
            }

        }
    }
}
