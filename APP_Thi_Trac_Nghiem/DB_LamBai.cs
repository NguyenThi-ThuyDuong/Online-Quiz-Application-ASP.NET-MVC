using APP_Thi_Trac_Nghiem.QuanLiThiTracNghiemTableAdapters;
using System;
using System.Collections.Generic;
using System.Linq;

namespace APP_Thi_Trac_Nghiem
{
    public class DB_LamBai
    {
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

        // Tính số câu đúng
        public int TinhDiem(QuanLiThiTracNghiem.CAUHOIDataTable dsCauHoi, Dictionary<int, string> cauTraLoi)
        {
            int soDung = 0;

            var dapAnAdapter = new DAPANTableAdapter();

            for (int i = 0; i < dsCauHoi.Rows.Count; i++)
            {
                if (!cauTraLoi.ContainsKey(i)) continue;

                var cauHoiRow = dsCauHoi[i];

                // Lấy đáp án đúng duy nhất
                var dapAnDung = dapAnAdapter.GetData()
                    .FirstOrDefault(da => da.MaCH == cauHoiRow.MaCH && da.IsCorrect);

                if (dapAnDung != null)
                {
                    if (cauTraLoi[i] == dapAnDung.LuaChon.Trim())
                        soDung++;
                }
            }

            return soDung;
        }

        // Lấy bộ câu hỏi theo đề
        public QuanLiThiTracNghiem.CAUHOIDataTable LayCauHoiTheoDe(int maDe)
        {
            try
            {
                var deThiAdapter = new DETHITableAdapter();
                var de = deThiAdapter.GetData().FirstOrDefault(x => x.MaDe == maDe);

                if (de == null)
                    throw new Exception("Đề thi không tồn tại!");

                string maMH = de.MaMH.Trim();
                int soCau = de.TongCau;

                var cauHoiAdapter = new CAUHOITableAdapter();

                // Lấy câu hỏi theo môn, RANDOM, đúng số câu
                var ds = cauHoiAdapter.GetData()
                        .Where(ch => ch.MaMH.Trim() == maMH)
                        .OrderBy(ch => Guid.NewGuid())
                        .Take(soCau)
                        .ToList();

                var dt = new QuanLiThiTracNghiem.CAUHOIDataTable();
                foreach (var r in ds) dt.ImportRow(r);

                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy câu hỏi theo đề: " + ex.Message);
            }
        }

        // Lưu kết quả bài thi
        public int LuuKetQua(string maND, int maDe, int soDung, int tongCau)
        {
            try
            {
                // 1) Lấy học viên từ MaND → MaHV
                var hvAdapter = new HOCVIENTableAdapter();
                var hocVien = hvAdapter.GetData()
                              .FirstOrDefault(h => h.MaND == int.Parse(maND));

                if (hocVien == null)
                    throw new Exception("Không tìm thấy học viên!");

                int maHV = hocVien.MaHV;

                // 2) Tạo bài thi mới
                var baiThiAdapter = new BAITHITableAdapter();
                DateTime now = DateTime.Now;

                baiThiAdapter.Insert(maHV, maDe, now, now, "Completed");

                // 3) Lấy bài thi vừa tạo (mới nhất)
                var baiThi = baiThiAdapter.GetData()
                            .Where(b => b.MaHV == maHV && b.MaDe == maDe)
                            .OrderByDescending(b => b.ThoiGianBatDau)
                            .FirstOrDefault();

                if (baiThi == null)
                    throw new Exception("Không thể tạo bài thi mới!");

                int maBai = baiThi.MaBai;

                // 4) Lưu vào bảng kết quả
                double diem10 = Math.Round((double)soDung / tongCau * 10, 2);

                var kqAdapter = new KETQUATableAdapter();
                kqAdapter.Insert(maBai, tongCau, soDung, (decimal)diem10, DateTime.Now);


                return maBai;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lưu kết quả: " + ex.Message);
            }
        }

        // Lấy thời gian theo đề
        public int LayThoiGianTheoDe(int maDe)
        {
            var deAdapter = new DETHITableAdapter();
            var de = deAdapter.GetData().FirstOrDefault(d => d.MaDe == maDe);

            if (de == null)
                throw new Exception("Không tìm thấy đề!");

            return de.ThoiGianPhut;
        }
        // Kiểm tra sinh viên đã làm đề này chưa
        public bool DaLamBai(string maND, int maDe)
        {
            var hvAdapter = new HOCVIENTableAdapter();
            var hocVien = hvAdapter.GetData()
                          .FirstOrDefault(h => h.MaND == int.Parse(maND));

            if (hocVien == null)
                throw new Exception("Không tìm thấy học viên!");

            int maHV = hocVien.MaHV;

            var baiThiAdapter = new BAITHITableAdapter();
            var daLam = baiThiAdapter.GetData()
                        .Any(b => b.MaHV == maHV && b.MaDe == maDe);

            return daLam;
        }

    }
}
