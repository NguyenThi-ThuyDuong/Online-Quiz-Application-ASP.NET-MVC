using APP_Thi_Trac_Nghiem.QuanLiThiTracNghiemTableAdapters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace APP_Thi_Trac_Nghiem
{
    public class DB_TaiKhoan
    {

        QuanLiThiTracNghiem data =new QuanLiThiTracNghiem();
        QuanLiThiTracNghiemTableAdapters.HOCVIENTableAdapter daHocVien = new QuanLiThiTracNghiemTableAdapters.HOCVIENTableAdapter();
        QuanLiThiTracNghiemTableAdapters.GIAOVIENTableAdapter daGiangVien = new QuanLiThiTracNghiemTableAdapters.GIAOVIENTableAdapter();
        QuanLiThiTracNghiemTableAdapters.VAITROTableAdapter daVaiTro = new QuanLiThiTracNghiemTableAdapters.VAITROTableAdapter();
        QuanLiThiTracNghiemTableAdapters.NGUOIDUNGTableAdapter daUser = new QuanLiThiTracNghiemTableAdapters.NGUOIDUNGTableAdapter();
        QuanLiThiTracNghiemTableAdapters.KHOATableAdapter daKhoa = new QuanLiThiTracNghiemTableAdapters.KHOATableAdapter();
        QuanLiThiTracNghiemTableAdapters.LOPTableAdapter daLop = new QuanLiThiTracNghiemTableAdapters.LOPTableAdapter();
      


        // xử lí

        public DB_TaiKhoan()
        {


        }

        // Phương thức Tải dữ liệu
        public DataTable loadTaiKhoan()
        {
            return daUser.GetData();
        }
        public DataTable loadKhoa()
        {
            return daKhoa.GetData(); // trả về tất cả các khoa
        }
        public DataTable loadlop()
        {
            return daLop.GetData(); // trả về tất cả các khoa
        }

        public DataTable loadVaiTro()
        {
            return daVaiTro.GetData();
        }

        // --- LẤY TÊN HỌC VIÊN TỪ MaHV ---
        public string LayTenHocVien(int maHV)
        {
            try
            {
                DataTable dtHV = daHocVien.GetDataByMaHV(maHV);
                if (dtHV == null || dtHV.Rows.Count == 0 || dtHV.Rows[0]["MaND"] == DBNull.Value)
                    return "Không rõ";

                int maND = Convert.ToInt32(dtHV.Rows[0]["MaND"]);
                DataTable dtND = daUser.GetDataByMaND(maND);
                if (dtND != null && dtND.Rows.Count > 0)
                    return dtND.Rows[0]["HoTen"].ToString();

                return "Không rõ";
            }
            catch
            {
                return "Lỗi truy vấn";
            }
        }

        // --- HASH & KIỂM TRA TỒN TẠI ---
        public byte[] HashPassword(string password)
        {
            using (var sha = SHA512.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        public bool KiemTraTonTai(string tenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap)) return false;

            try
            {
                object result = daUser.KiemTraTonTai(tenDangNhap);
                if (result == null || result == DBNull.Value) return false;

                int count = Convert.ToInt32(result);
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        
        public int ThemNguoiDung(string tenDN, byte[] matKhau, string hoTen, int maVaiTro, string email)
        {
            if (KiemTraTonTai(tenDN)) return -1;

            daUser.InsertUser(
                hoTen,
                tenDN,
                matKhau,
                maVaiTro,
                email // Đã thêm
               
            );
            DataTable dt = daUser.GetDataByDN(tenDN, matKhau);
             return Convert.ToInt32(dt.Rows[0]["MaND"]);
        }

        // THÊM GIẢNG VIÊN

        public bool ThemGiangVien(string tenDN, byte[] matKhau, string hoTen, string maKhoa, string email)
        {
            int maND = ThemNguoiDung(tenDN, matKhau, hoTen, 2,email); // Vai trò 2 = Giảng viên

            if (maND <= 0) return false;

            daGiangVien.InsertGiangVien(maND, maKhoa, email);
            return true;
        }



        // THÊM SINH VIÊN

        public bool ThemSinhVien(string tenDN, byte[] matKhau, string hoTen, string maLop,string email, DateTime ngaysinh)
        {
            int maND = ThemNguoiDung(tenDN, matKhau, hoTen, 3,email); // Vai trò 3 = Sinh viên

            if (maND <= 0) return false;

            daHocVien.InsertHV(maND, maLop,  email);
            return true;
        }

        public int CapNhatTaiKhoan(DataTable dt)
        {
            int count = 0;
            NGUOIDUNGTableAdapter da = new NGUOIDUNGTableAdapter();

            foreach (DataRow row in dt.Rows)
            {
                int maND = Convert.ToInt32(row["MaND"]);
                string hoTen = row["HoTen"].ToString();
                string email = row["Email"].ToString();
                string dienThoai = row["DienThoai"].ToString();
                int vaiTro = Convert.ToInt32(row["MaVaiTro"]);
                bool isActive = Convert.ToBoolean(row["IsActive"]);

                da.UpdateQuery(
                    hoTen,
                    email,
                    dienThoai,
                    vaiTro,
                    isActive,
                    maND
                );

                count++;
            }

            return count;
        }




        // Xóa tài khoản
        public int XoaTaiKhoan(int maND)
        {
            try
            {
                return daUser.DeleteByMa(maND);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa tài khoản: " + ex.Message);
            }
        }

        public DataTable GetDataBySearch(string text)
        {
           
   

            return daUser.GetDataBySearch("%"+ text + "%");
        }


    }
}
