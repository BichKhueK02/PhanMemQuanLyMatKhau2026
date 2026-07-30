using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO; // Thêm thư viện này để dùng được File.Exists
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMatKhau2026
{
    internal static class Module_PhienBan
    {
        // Thêm 'static' vào các biến
        private static readonly string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
        private static string ConnectionString => $"Data Source={dbPath};";

        public const string TEN_PHAN_MEM = "Phần mềm Quản lý mật khẩu 2026";
        public const string PHIEN_BAN = "1.0.12";
        public const string NGAY_CAP_NHAT = "26/07/2026";
        public const string NGUOI_PHAT_TRIEN = "LeTrungKien";
        public static string LayThongTinPhienBan()
        {
            return $"Phiên bản {PHIEN_BAN}";
        }
        // Thêm 'static' vào hàm
        public static string LayCheDoPhanMemTuCSDL()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dbPath) || !File.Exists(dbPath)) return "Tạo khóa một chiều";

                using (var conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT CheDoPhanMem FROM CauHinh_HeThong ORDER BY ID DESC LIMIT 1;";
                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        object? result = cmd.ExecuteScalar();
                        if (result != null && !string.IsNullOrWhiteSpace(result.ToString()))
                        {
                            string cheDoGiaiMa = Module_BaoMatAES.GiaiMa(result.ToString()!);
                            if (!string.IsNullOrEmpty(cheDoGiaiMa))
                            {
                                return cheDoGiaiMa;
                            }
                        }
                    }
                }
            }
            catch { }

            return "Tạo khóa một chiều"; // Mặc định nếu chưa có cấu hình
        }
    }
}