using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP_Thi_Trac_Nghiem
{
    // 1. CÁC LỚP QUẢN LÝ TỔ CHỨC 

    public class Khoa
    {
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
        public string DienThoai { get; set; }
        public string Email { get; set; }
    }

    public class Lop
    {
        public string MaLop { get; set; }
        public string TenLop { get; set; }
        public string MaKhoa { get; set; }
        public string KhoaHoc { get; set; }
        public int SiSo { get; set; }
    }






    // 2. CÁC LỚP NGƯỜI DÙNG VÀ ĐĂNG NHẬP

    public class VaiTro
    {
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }
    }

    public class NguoiDung
    {
        public int MaND { get; set; }
        public string HoTen { get; set; }
        public string TenDangNhap { get; set; }
        public byte[] MatKhau { get; set; }
        public int MaVaiTro { get; set; }
        public string Email { get; set; }
        public string DienThoai { get; set; }
        public bool IsActive { get; set; }
        public DateTime NgayTao { get; set; }
    }

    public class GiaoVien
    {
        public int MaGV { get; set; }
        public int? MaND { get; set; }
        public string MaKhoa { get; set; }
        public string HocVi { get; set; }
        public string Email { get; set; }
        public string DienThoai { get; set; }
    }

    public class HocVien
    {
        public int MaHV { get; set; }
        public int? MaND { get; set; }
        public string MaLop { get; set; }
        public DateTime? NgaySinh { get; set; } = DateTime.Now;
        public string Email { get; set; }
        public string DienThoai { get; set; }
    }




    // 3. CÁC LỚP CÂU HỎI VÀ ĐỀ THI
    public class MonHoc
    {
        public string MaMH { get; set; }
        public string TenMH { get; set; }
        public string MaKhoa { get; set; }
        public int SoTinChi { get; set; }
    }

    public class DeThi
    {
        public int MaDe { get; set; }
        public string TenDe { get; set; }
        public string MaMH { get; set; }
        public int? MaGV { get; set; }
        public int ThoiGianPhut { get; set; }
        public int TongCau { get; set; }
        public bool IsActive { get; set; }
        public DateTime NgayTao { get; set; }
    }

    public class CauHoi
    {
        public int MaCH { get; set; }
        public string MaMH { get; set; }
        public string NoiDung { get; set; }
        public byte DoKho { get; set; }   // 1= Dễ, 2=TB, 3=Khó
        public int? MaGV { get; set; }
        public DateTime NgayTao { get; set; }

        public List<DapAn> DanhSachDapAn { get; set; } = new List<DapAn>();
    }

    public class DapAn
    {
        public char LuaChon { get; set; }  // A/B/C/D
        public string NoiDung { get; set; }
        public bool IsCorrect { get; set; }
    }






    // 4. CÁC LỚP BÀI THI VÀ KẾT QUẢ


    public class BaiThi
    {
        public int MaBai { get; set; }
        public int MaHV { get; set; }
        public int MaDe { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime? ThoiGianKetThuc { get; set; }
        public string TrangThai { get; set; }  // InProgress, Completed, Cancelled

        public List<ChiTietBaiThi> ChiTiet { get; set; } = new List<ChiTietBaiThi>();
    }

    public class ChiTietBaiThi
    {
        public int ID { get; set; }
        public int MaBai { get; set; }
        public int MaCH { get; set; }
        public int? MaDA_CHON { get; set; }
        public bool? IsCorrect { get; set; }
        public DateTime ThoiGian { get; set; }
    }
    public class KetQua
    {
        public int MaKQ { get; set; }
        public int MaBai { get; set; }
        public int TongCau { get; set; }
        public int SoDung { get; set; }
        public decimal Diem { get; set; }
        public DateTime NgayCham { get; set; }
    }

    public class PhanQuyen
    {
        public int MaND { get; set; }
        public string Quyen { get; set; }
    }
}
