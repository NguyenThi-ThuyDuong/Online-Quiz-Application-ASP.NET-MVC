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
    public class DB_DeThi
    {



        // TableAdapter cho bảng DETHI trong DataSet QuanLiThiTracNghiem
        private DETHITableAdapter daDeThi = new DETHITableAdapter();

        public DB_DeThi() { }

        // --- LOAD TẤT CẢ ĐỀ THI ---
        public DataTable LoadDeThi()
        {
            return daDeThi.GetData();
        }

        // --- THÊM ĐỀ THI ---
        // maGV: tạm thời bạn truyền cứng 1 hoặc lấy theo tài khoản đăng nhập
        public bool ThemDeThi(string tenDe, string maMH, int thoiGianPhut, int tongCau, int maGV)
        {
            try
            {
                int? tg = thoiGianPhut;
                int? soCau = tongCau;
                bool? isActive = true;
                DateTime? ngayTao = DateTime.Now;

                // Chữ ký Insert đúng theo DataSet:
                // Insert(string TenDe, string MaMH,
                //        Nullable<int> MaGV, Nullable<int> ThoiGianPhut,
                //        Nullable<int> TongCau, Nullable<bool> IsActive,
                //        Nullable<DateTime> NgayTao)
                daDeThi.Insert(tenDe, maMH, maGV, tg, soCau, isActive, ngayTao);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm đề thi: " + ex.Message);
                return false;
            }
        }

        // --- SỬA ĐỀ THI ---
        // isActive: cho phép bật/tắt đề thi
        public bool SuaDeThi(int maDe, string tenDe, string maMH, int thoiGianPhut, int tongCau, int maGV, bool isActive)
        {
            try
            {
                // Lấy bảng DETHI từ DB
                var dt = daDeThi.GetData();

                // Tìm đúng dòng theo khóa chính
                var row = dt.FindByMaDe(maDe);
                if (row == null)
                {
                    MessageBox.Show("Không tìm thấy đề thi để sửa (MaDe = " + maDe + ")!");
                    return false;
                }

                // Cập nhật các cột
                row.TenDe = tenDe;
                row.MaMH = maMH;
                row.MaGV = maGV;
                row.ThoiGianPhut = thoiGianPhut;
                row.TongCau = tongCau;
                row.IsActive = isActive;
                // Nếu muốn update NgayTao luôn thì:
                // row.NgayTao = DateTime.Now;

                // Gửi thay đổi xuống DB
                daDeThi.Update(row);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật đề thi: " + ex.Message);
                return false;
            }
        }

        // --- XÓA ĐỀ THI ---
        public bool XoaDeThi(int maDe)
        {
            try
            {
                var dt = daDeThi.GetData();
                var row = dt.FindByMaDe(maDe);

                if (row == null)
                {
                    MessageBox.Show("Không tìm thấy đề thi để xóa (MaDe = " + maDe + ")!");
                    return false;
                }

                // Đánh dấu dòng là Deleted
                row.Delete();

                // Update xuống DB (sẽ thực hiện lệnh DELETE)
                daDeThi.Update(dt);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa đề thi: " + ex.Message);
                return false;
            }
        }
    }
}
