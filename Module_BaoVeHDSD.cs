using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    internal static class Module_BaoVeHDSD
    {
        private static string DbPath => Module_DanDuongGPS.DuongDanCSDL1;
        private static string ConnectionString => $"Data Source={DbPath};";

        /// <summary>
        /// Tính mã băm SHA-256 của một tệp bất kỳ
        /// </summary>
        public static string TinhMaHashTep(string duongDanTep)
        {
            if (!File.Exists(duongDanTep)) return string.Empty;

            try
            {
                // Dùng FileShare.ReadWrite để tính Hash mượt mà không bị khóa file khi ứng dụng đang chạy
                using (var fs = new FileStream(duongDanTep, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(fs);
                    return Convert.ToHexString(hashBytes); // Trả về chuỗi Hex SHA-256
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Tự động khởi tạo 2 bảng bảo vệ nếu chưa có trong csdl1.db
        /// </summary>
        private static void KiemTraVaTaoBang(SqliteConnection conn)
        {
            // Bảng bảo vệ Hướng dẫn sử dụng
            string sqlTableHDSD = @"
                CREATE TABLE IF NOT EXISTS ""BaoVe_HDSD"" (
                    ""ID"" INTEGER NOT NULL,
                    ""Ma_Hash"" TEXT,
                    PRIMARY KEY(""ID"" AUTOINCREMENT)
                );";

            // Bảng bảo vệ Phần mềm hỗ trợ Uninstaller
            string sqlTableUninstaller = @"
                CREATE TABLE IF NOT EXISTS ""BaoVe_Uninstaller"" (
                    ""ID"" INTEGER NOT NULL,
                    ""Ma_Hash"" TEXT,
                    PRIMARY KEY(""ID"" AUTOINCREMENT)
                );";

            using (var cmd = new SqliteCommand(sqlTableHDSD, conn))
            {
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new SqliteCommand(sqlTableUninstaller, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        #region KIỂM TRA TỆP HƯỚNG DẪN SỬ DỤNG (HTML)

        public static bool KiemTraTepHDSDHopLe(string duongDanHtml, out string lyDoLoi)
        {
            lyDoLoi = string.Empty;

            if (!File.Exists(duongDanHtml))
            {
                lyDoLoi = "Tệp Hướng dẫn sử dụng (HuongDanSuDung.html) không tồn tại.";
                return false;
            }

            string hashLuuDb = LayHashTuCSDL("BaoVe_HDSD");
            if (string.IsNullOrEmpty(hashLuuDb)) return true; // Lần đầu chạy chưa có Hash -> Cho phép

            string hashThucTe = TinhMaHashTep(duongDanHtml);

            if (!string.Equals(hashLuuDb, hashThucTe, StringComparison.OrdinalIgnoreCase))
            {
                lyDoLoi = "Tệp Hướng dẫn sử dụng (HuongDanSuDung.html) đã bị chỉnh sửa hoặc can thiệp trái phép!";
                return false;
            }

            return true;
        }

        #endregion

        #region KIỂM TRA TỆP UNINSTALLER (EXE)

        public static bool KiemTraTepUninstallerHopLe(out string lyDoLoi)
        {
            lyDoLoi = string.Empty;
            string duongDanUninstaller = Module_DanDuongGPS.PhanMemHoTro;

            if (!File.Exists(duongDanUninstaller))
            {
                lyDoLoi = "Không tìm thấy tệp hỗ trợ gỡ cài đặt (Uninstall_PhanMemQuanLyMatKhau.exe)!";
                return false;
            }

            string hashLuuDb = LayHashTuCSDL("BaoVe_Uninstaller");
            if (string.IsNullOrEmpty(hashLuuDb)) return true; // Lần đầu chạy chưa có Hash -> Cho phép

            string hashThucTe = TinhMaHashTep(duongDanUninstaller);

            if (!string.Equals(hashLuuDb, hashThucTe, StringComparison.OrdinalIgnoreCase))
            {
                lyDoLoi = "Phát hiện tệp gỡ cài đặt (Uninstall_PhanMemQuanLyMatKhau.exe) đã bị thay thế hoặc chỉnh sửa mã nguồn trái phép!";
                return false;
            }

            return true;
        }

        #endregion

        #region HÀM DÙNG CHUNG CSDL

        private static string LayHashTuCSDL(string tenBang)
        {
            try
            {
                if (!File.Exists(DbPath)) return string.Empty;

                using (var conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    KiemTraVaTaoBang(conn);

                    string sqlSelect = $"SELECT Ma_Hash FROM {tenBang} ORDER BY ID DESC LIMIT 1;";
                    using (var cmd = new SqliteCommand(sqlSelect, conn))
                    {
                        object? res = cmd.ExecuteScalar();
                        if (res != null && !string.IsNullOrWhiteSpace(res.ToString()))
                        {
                            return Module_BaoMatAES.GiaiMa(res.ToString()!);
                        }
                    }
                }
            }
            catch { }

            return string.Empty;
        }

        private static void LuuHashVaoCSDL(string tenBang, string duongDanTep)
        {
            if (!File.Exists(duongDanTep)) return;

            string hashHienTai = TinhMaHashTep(duongDanTep);
            if (string.IsNullOrEmpty(hashHienTai)) return;

            string hashMaHoa = Module_BaoMatAES.MaHoa(hashHienTai);

            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                KiemTraVaTaoBang(conn);

                using (var cmdDelete = new SqliteCommand($"DELETE FROM {tenBang};", conn))
                {
                    cmdDelete.ExecuteNonQuery();
                }

                using (var cmdInsert = new SqliteCommand($"INSERT INTO {tenBang} (Ma_Hash) VALUES (@MaHash);", conn))
                {
                    cmdInsert.Parameters.AddWithValue("@MaHash", hashMaHoa);
                    cmdInsert.ExecuteNonQuery();
                }
            }
        }

        #endregion

        /// <summary>
        /// 🟢 HÀM 1: KIỂM TRA TOÀN VẸN TẤT CẢ CÁC TỆP HỆ THỐNG KHI MỞ PHẦN MỀM
        /// </summary>
        public static void KiemTraToanVenKhiKhoiDong()
        {
            try
            {
                // 1. Kiểm tra file HTML Hướng dẫn sử dụng
                string pathHtml = Module_DanDuongGPS.DuongDanTepHuonDanSuDung;
                if (!KiemTraTepHDSDHopLe(pathHtml, out string loiHtml))
                {
                    MessageBox.Show($"CẢNH BÁO BẢO MẬT:\n\n{loiHtml}\n\nVui lòng kiểm tra lại cấu trúc phần mềm.",
                                    "Cảnh Báo Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // 2. Kiểm tra file EXE Uninstaller
                if (!KiemTraTepUninstallerHopLe(out string loiExe))
                {
                    MessageBox.Show($"CẢNH BÁO BẢO MẬT UNINSTALLER:\n\n{loiExe}\n\nChức năng gỡ cài đặt có thể bị khóa để đảm bảo an toàn.",
                                    "Cảnh Báo Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi kiểm tra Hash khởi động: {ex.Message}");
            }
        }

        /// <summary>
        /// 🟢 HÀM 2: TỰ ĐỘNG TÍNH VÀ LƯU HASH CHO TOÀN BỘ TỆP HỆ THỐNG KHI THOÁT
        /// </summary>
        public static void LuuHashKhiThoat()
        {
            try
            {
                // Lưu Hash cho tệp HDSD
                LuuHashVaoCSDL("BaoVe_HDSD", Module_DanDuongGPS.DuongDanTepHuonDanSuDung);

                // Lưu Hash cho tệp Uninstaller
                LuuHashVaoCSDL("BaoVe_Uninstaller", Module_DanDuongGPS.PhanMemHoTro);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi lưu Hash khi thoát: {ex.Message}");
            }
        }
    }
}