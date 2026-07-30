using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;

namespace QuanLyMatKhau2026
{
    internal static class Module_CaiDat
    {
        // Tập các ký tự đặc biệt gợi ý mặc định ban đầu
        public static readonly string[] DANH_SACH_KY_TU_GOI_Y = new string[]
        {
            "!", "@", "#", "$", "%", "^", "&", "*", "(", ")",
            "_", "-", "+", "=", "{", "}", "[", "]", "|", ":",
            ";", "\"", "'", "<", ">", ",", ".", "?", "/", "~", "`"
        };

        /// <summary>
        /// Đảm bảo thư mục và bảng KyTuDacBiet_DuocChoPhep luôn tồn tại trong csdl1.db.
        /// Nếu bảng trống, khởi tạo danh sách mặc định ĐÃ ĐƯỢC MÃ HÓA.
        /// </summary>
        public static void KiemTraVaKhoiTaoBangKyTuDacBiet()
        {
            string dbPath = Module_DanDuongGPS.DuongDanCSDL1;

            // Đảm bảo thư mục chứa DB tồn tại
            string dir = Path.GetDirectoryName(dbPath) ?? string.Empty;
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string connectionString = $"Data Source={dbPath};";

            using (SqliteConnection conn = new SqliteConnection(connectionString))
            {
                conn.Open();

                // 1. Tạo bảng nếu chưa có
                string createTableSql = @"
                    CREATE TABLE IF NOT EXISTS ""KyTuDacBiet_DuocChoPhep"" (
                        ""ID"" INTEGER NOT NULL,
                        ""KyTuDacBiet"" TEXT,
                        PRIMARY KEY(""ID"" AUTOINCREMENT)
                    );";

                using (SqliteCommand cmd = new SqliteCommand(createTableSql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // 2. Nếu bảng hoàn toàn trống, nạp danh sách gợi ý mặc định (MÃ HÓA AES-256 trước khi lưu)
                string countSql = "SELECT COUNT(*) FROM KyTuDacBiet_DuocChoPhep;";
                using (SqliteCommand cmdCount = new SqliteCommand(countSql, conn))
                {
                    long count = Convert.ToInt64(cmdCount.ExecuteScalar() ?? 0);
                    if (count == 0)
                    {
                        using (SqliteTransaction transaction = conn.BeginTransaction())
                        {
                            string insertSql = "INSERT INTO KyTuDacBiet_DuocChoPhep (KyTuDacBiet) VALUES (@KyTu);";
                            foreach (string kytu in DANH_SACH_KY_TU_GOI_Y)
                            {
                                using (SqliteCommand cmdInsert = new SqliteCommand(insertSql, conn, transaction))
                                {
                                    // MÃ HÓA KÝ TỰ BẰNG MODULE AES
                                    string kyTuMaHoa = Module_BaoMatAES.MaHoa(kytu);
                                    cmdInsert.Parameters.AddWithValue("@KyTu", kyTuMaHoa);
                                    cmdInsert.ExecuteNonQuery();
                                }
                            }
                            transaction.Commit();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Lấy danh sách các ký tự đặc biệt từ CSDL và GIẢI MÃ trước khi trả về.
        /// </summary>
        public static List<string> LayDanhSachKyTuTrongCSDL()
        {
            List<string> list = new List<string>();
            string dbPath = Module_DanDuongGPS.DuongDanCSDL1;

            if (!File.Exists(dbPath)) return list;

            string connectionString = $"Data Source={dbPath};";

            using (SqliteConnection conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT KyTuDacBiet FROM KyTuDacBiet_DuocChoPhep;";
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string valMaHoa = reader["KyTuDacBiet"]?.ToString() ?? string.Empty;
                        if (!string.IsNullOrEmpty(valMaHoa))
                        {
                            // GIẢI MÃ CHUỖI TỪ CSDL BẰNG MODULE AES
                            string valGiaiMa = Module_BaoMatAES.GiaiMa(valMaHoa);
                            if (!string.IsNullOrEmpty(valGiaiMa))
                            {
                                list.Add(valGiaiMa);
                            }
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Xóa danh sách cũ và MÃ HÓA danh sách ký tự đặc biệt mới trước khi ghi vào CSDL.
        /// </summary>
        public static void LuuDanhSachKyTuVaoCSDL(List<string> danhSachKyTuChon)
        {
            string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
            string connectionString = $"Data Source={dbPath};";

            using (SqliteConnection conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                using (SqliteTransaction transaction = conn.BeginTransaction())
                {
                    // 1. Xóa toàn bộ ký tự cũ
                    string deleteSql = "DELETE FROM KyTuDacBiet_DuocChoPhep;";
                    using (SqliteCommand cmdDelete = new SqliteCommand(deleteSql, conn, transaction))
                    {
                        cmdDelete.ExecuteNonQuery();
                    }

                    // 2. Chèn danh sách ký tự mới (ĐÃ ĐƯỢC MÃ HÓA)
                    string insertSql = "INSERT INTO KyTuDacBiet_DuocChoPhep (KyTuDacBiet) VALUES (@KyTu);";
                    foreach (string kytu in danhSachKyTuChon)
                    {
                        using (SqliteCommand cmdInsert = new SqliteCommand(insertSql, conn, transaction))
                        {
                            // MÃ HÓA KÝ TỰ BẰNG MODULE AES
                            string kyTuMaHoa = Module_BaoMatAES.MaHoa(kytu);
                            cmdInsert.Parameters.AddWithValue("@KyTu", kyTuMaHoa);
                            cmdInsert.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }
    }
}