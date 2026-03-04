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
            try
            {
                QuanLiThiTracNghiem ds = new QuanLiThiTracNghiem();

                daKetQua.Fill(ds.KETQUA);
                daBaiThi.Fill(ds.BAITHI);
                daHocVien.Fill(ds.HOCVIEN);
                daNguoiDung.Fill(ds.NGUOIDUNG);
                daLop.Fill(ds.LOP);
                daDeThi.Fill(ds.DETHI);

                // Tạo DataTable trả ra cho form
                DataTable result = new DataTable();
                result.Columns.Add("MaKQ", typeof(int));
                result.Columns.Add("HoTen", typeof(string));
                result.Columns.Add("TenLop", typeof(string));
                result.Columns.Add("TenDeThi", typeof(string));
                result.Columns.Add("TongCau", typeof(int));
                result.Columns.Add("SoDung", typeof(int));
                result.Columns.Add("Diem", typeof(decimal));
                result.Columns.Add("NgayCham", typeof(DateTime));

                foreach (QuanLiThiTracNghiem.KETQUARow kq in ds.KETQUA)
                {
                    string hoTen = "";
                    string tenLop = "";
                    string tenDeThi = "";
                    int tongCau = 0;
                    int soDung = 0;
                    decimal diem = 0;
                    object ngayCham = DBNull.Value;

                    // Lấy các cột từ chính KETQUA
                    try { tongCau = kq.TongCau; } catch { }
                    try { soDung = kq.SoDung; } catch { }
                    try { diem = kq.Diem; } catch { }
                    try { ngayCham = kq.NgayCham; } catch { }

                    try
                    {
                        // KETQUA -> BAITHI
                        var bai = kq.BAITHIRow;
                        // BAITHI -> HOCVIEN
                        var hv = bai.HOCVIENRow;
                        // HOCVIEN -> LOP, NGUOIDUNG
                        var lop = hv.LOPRow;
                        var nd = hv.NGUOIDUNGRow;
                        // BAITHI -> DETHI
                        var de = bai.DETHIRow;

                        hoTen = nd.HoTen;
                        tenLop = lop.TenLop;
                        tenDeThi = de.TenDe;
                    }
                    catch
                    {
                    }

                    result.Rows.Add(
                        kq.MaKQ,
                        hoTen,
                        tenLop,
                        tenDeThi,
                        tongCau,
                        soDung,
                        diem,
                        ngayCham
                    );
                }

                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load kết quả: " + ex.Message);
                return new DataTable();
            }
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
