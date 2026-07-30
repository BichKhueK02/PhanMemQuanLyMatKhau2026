using System;
using System.IO;

namespace QuanLyMatKhau2026
{
    internal static class Module_DanDuongGPS
    {
        // 🟢 Thư mục Database nằm ngay cạnh file EXE (Cấu trúc Portable thư mục mẹ con)
        public static readonly string ThuMucCoSoDuLieu = Path.Combine(
            AppContext.BaseDirectory,
            "Database"
        );
        public static readonly string PhanMemHoTro = Path.Combine(
           AppContext.BaseDirectory,
           "Uninstall_PhanMemQuanLyMatKhau.exe"
       );
        // Đường dẫn CSDL 1
        public static readonly string DuongDanCSDL1 = Path.Combine(ThuMucCoSoDuLieu, "csdl1.db");
        public static readonly string DuongDanTepHuonDanSuDung = Path.Combine(ThuMucCoSoDuLieu, "HuongDanSuDung.html");
        // Static constructor: Tự động kiểm tra và tạo thư mục Database cạnh file EXE ngay khi khởi động
        static Module_DanDuongGPS()
        {
            try
            {
                if (!Directory.Exists(ThuMucCoSoDuLieu))
                {
                    Directory.CreateDirectory(ThuMucCoSoDuLieu);
                }
            }
            catch
            {
                // Xử lý dự phòng nếu hệ thống chặn tạo thư mục
            }
        }
    }
}