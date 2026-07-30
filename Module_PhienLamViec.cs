using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public static class Module_PhienLamViec
    {
        // 🟢 Biến toàn cục lưu tên tài khoản đăng nhập hiện tại
        private static string _tenTaiKhoanHienTai = string.Empty;
        private static string _maBamTuyChonHienTai = string.Empty;

        public static string TenTaiKhoanHienTai
        {
            get => _tenTaiKhoanHienTai;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _tenTaiKhoanHienTai = value.Trim();
            }
        }

        public static string MaBamTuyChonHienTai
        {
            get => _maBamTuyChonHienTai;
            set => _maBamTuyChonHienTai = value ?? string.Empty;
        }

        /// <summary>
        /// Đọc thông tin phiên làm việc từ CSDL (dùng khi khôi phục phiên)
        /// </summary>
        public static void CapNhatThongTinTuCSDL()
        {
            try
            {
                string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
                if (!File.Exists(dbPath)) return;

                using (var conn = new SqliteConnection($"Data Source={dbPath};"))
                {
                    conn.Open();
                    string sql = "SELECT TenTaiKhoan, MaBamTuyChon FROM DangNhap ORDER BY ID DESC LIMIT 1;";
                    using (var cmd = new SqliteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string tenEnc = reader["TenTaiKhoan"]?.ToString() ?? "";
                            string maBamEnc = reader["MaBamTuyChon"]?.ToString() ?? "";

                            string tenGiaiMa = Module_BaoMatAES.GiaiMa(tenEnc);
                            if (!string.IsNullOrWhiteSpace(tenGiaiMa))
                                _tenTaiKhoanHienTai = tenGiaiMa.Trim();

                            _maBamTuyChonHienTai = Module_BaoMatAES.GiaiMa(maBamEnc);
                        }
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// 🟢 HÀM CẬP NHẬT GIAO DIỆN TỰ ĐỘNG LẤY TỪ BIẾN TOÀN CỤC
        /// </summary>
        public static void CapNhatLabelTaiKhoan(Label? lblTarget = null)
        {
            string tenTaiKhoan = TenTaiKhoanHienTai;

            // Nếu biến toàn cục rỗng, thử đọc lại từ CSDL
            if (string.IsNullOrEmpty(tenTaiKhoan))
            {
                CapNhatThongTinTuCSDL();
                tenTaiKhoan = TenTaiKhoanHienTai;
            }

            // 1. Nếu truyền trực tiếp Label
            if (lblTarget != null && !lblTarget.IsDisposed)
            {
                lblTarget.Text = $"Tài khoản: {tenTaiKhoan}";
                return;
            }

            // 2. Tự động quét tìm label2_TenTaiKhoanDangNhap trên Form_TrangChu đang mở
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is Form_TrangChu frmTrangChu && !frmTrangChu.IsDisposed)
                {
                    Control[] matchLabels = frmTrangChu.Controls.Find("label2_TenTaiKhoanDangNhap", true);
                    if (matchLabels.Length > 0 && matchLabels[0] is Label lblFound && !lblFound.IsDisposed)
                    {
                        lblFound.Text = $"Tài khoản: {tenTaiKhoan}";
                    }
                    break;
                }
            }
        }
    }
}