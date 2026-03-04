using APP_Thi_Trac_Nghiem.QuanLiThiTracNghiemTableAdapters;
using System;
using System.Data;
using System.Linq;

namespace APP_Thi_Trac_Nghiem
{
    public class DB_LichThi
    {
        private LICHTHITableAdapter daLichThi = new LICHTHITableAdapter();

        public DataTable LoadLichThi() => daLichThi.GetData();

        public DataTable LoadLichThiByMonHoc(string maMH)
        {
            if (string.IsNullOrEmpty(maMH))
                return daLichThi.GetData();

            return daLichThi.GetDataByMaMH(maMH);
        }
        public DataTable LoadLichThiFull()
        {
            return daLichThi.GetDataFull();
        }

        public bool ThemLichThi(int maDe, DateTime ngayThi, DateTime gioBatDau, string diaDiem, string ghiChu)
        {
            try
            {
                daLichThi.Insert(
                    maDe,
                    ngayThi,
                    gioBatDau.TimeOfDay,   // TIME
                    diaDiem,               // đúng vị trí
                    ghiChu,                // đúng vị trí
                    true,
                    DateTime.Now
                );

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi thêm lịch thi: " + ex.Message);
                return false;
            }
        }

        public bool SuaLichThi(int maLich, int maDe, DateTime ngayThi,
            DateTime gioBatDau, bool isActive,
            string diaDiem, string ghiChu)
        {
            try
            {
                var dt = daLichThi.GetData();
                var rows = dt.Select("MaLich = " + maLich);

                if (rows.Length == 0)
                {
                    System.Windows.Forms.MessageBox.Show("Không tìm thấy lịch thi!");
                    return false;
                }

                var row = rows[0];

                row["MaDe"] = maDe;
                row["NgayThi"] = ngayThi;
                row["GioBatDau"] = gioBatDau.TimeOfDay;
                row["DiaDiem"] = diaDiem;
                row["GhiChu"] = ghiChu;
                row["IsActive"] = isActive;

                daLichThi.Update(dt);

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi sửa lịch thi: " + ex.Message);
                return false;
            }
        }

        public bool XoaLichThi(int maLich)
        {
            try
            {
                var dt = daLichThi.GetData();
                var rows = dt.Select("MaLich = " + maLich);

                if (rows.Length == 0)
                {
                    System.Windows.Forms.MessageBox.Show("Không tìm thấy lịch thi!");
                    return false;
                }

                rows[0].Delete();
                daLichThi.Update(dt);
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi xóa lịch thi: " + ex.Message);
                return false;
            }
        }
        public string LayMaMonTheoDe(int maDe)
        {
            var deAd = new DETHITableAdapter();
            var de = deAd.GetData().FirstOrDefault(d => d.MaDe == maDe);

            if (de == null)
                throw new Exception("Không tìm thấy đề thi!");

            return de.MaMH.Trim();
        }
        public DataTable LoadLichThiActive()
        {
            var dt = daLichThi.GetDataFull();
            var rows = dt.Select("IsActive = 1");

            DataTable dtActive = dt.Clone();
            foreach (var r in rows)
                dtActive.ImportRow(r);

            return dtActive;
        }


    }
}
