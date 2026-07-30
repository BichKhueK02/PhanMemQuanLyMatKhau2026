using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public static class Module_AutoLock
    {
        private static System.Windows.Forms.Timer _lockTimer;
        private static ActivityFilter _activityFilter;
        private static bool _isLocked = false;

        public static void KhOI_TAO_TIMER()
        {
            if (_lockTimer == null)
            {
                _lockTimer = new System.Windows.Forms.Timer();
                _lockTimer.Tick += LockTimer_Tick;
            }

            if (_activityFilter == null)
            {
                _activityFilter = new ActivityFilter();
                Application.AddMessageFilter(_activityFilter);
            }

            CapNhatCauHinhTuCSDL();
        }

        public static void CapNhatCauHinhTuCSDL()
        {
            try
            {
                string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
                if (!File.Exists(dbPath)) return;

                using (var conn = new SqliteConnection($"Data Source={dbPath};"))
                {
                    conn.Open();
                    string sql = "SELECT ChoPhepTuDongKhoaPhanMem, ThoiGianKhoaTuDong FROM CauHinh_HeThong ORDER BY ID DESC LIMIT 1;";
                    using (var cmd = new SqliteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string tuDongKhoaMaHoa = reader["ChoPhepTuDongKhoaPhanMem"]?.ToString() ?? "";
                            string thoiGianMaHoa = reader["ThoiGianKhoaTuDong"]?.ToString() ?? "";

                            string isEnabled = Module_BaoMatAES.GiaiMa(tuDongKhoaMaHoa);
                            string timeText = Module_BaoMatAES.GiaiMa(thoiGianMaHoa);

                            if (isEnabled == "True")
                            {
                                int intervalMs = ChuyenDoiThoiGianSangMS(timeText);
                                _lockTimer.Interval = intervalMs;
                                _lockTimer.Stop();
                                _lockTimer.Start();
                                return;
                            }
                        }
                    }
                }

                _lockTimer?.Stop();
            }
            catch
            {
                _lockTimer?.Stop();
            }
        }

        public static void ResetTimer()
        {
            if (_lockTimer != null && _lockTimer.Enabled && !_isLocked)
            {
                _lockTimer.Stop();
                _lockTimer.Start();
            }
        }

        private static void LockTimer_Tick(object sender, EventArgs e)
        {
            _lockTimer.Stop();

            if (_isLocked) return;

            // 🟢 LẤY FORM ĐANG HOẠT ĐỘNG TRÊN MÀN HÌNH HIỆN TẠI
            Form activeForm = Form.ActiveForm;

            // 🔴 1. NẾU ĐANG Ở FORM 1 (ĐĂNG NHẬP) HOẶC ĐANG KHÓA BỞI FORM 10 -> KHÔNG LÀM GÌ CẢ
            if (activeForm is Form1_DangNhap || activeForm is Form10_KhaiBaoMatMa)
            {
                ResetTimer();
                return;
            }

            // 🟢 2. NẾU ĐANG Ở CÁC FORM KHÁC (Trang chủ, Cài đặt...) -> TIẾN HÀNH KHÓA MÀN HÌNH
            if (Application.OpenForms.Count > 0)
            {
                _isLocked = true;

                using (Form10_KhaiBaoMatMa frmLock = new Form10_KhaiBaoMatMa())
                {
                    frmLock.StartPosition = FormStartPosition.CenterScreen;
                    frmLock.TopMost = true;
                    frmLock.ShowDialog();
                }

                _isLocked = false;
                ResetTimer();
            }
        }

        private static int ChuyenDoiThoiGianSangMS(string text)
        {
            return text switch
            {
                "30 giây" => 30 * 1000,
                "1 phút" => 1 * 60 * 1000,
                "3 phút" => 3 * 60 * 1000,
                "5 phút" => 5 * 60 * 1000,
                _ => 1 * 60 * 1000
            };
        }

        private class ActivityFilter : IMessageFilter
        {
            private const int WM_MOUSEMOVE = 0x0200;
            private const int WM_LBUTTONDOWN = 0x0201;
            private const int WM_RBUTTONDOWN = 0x0204;
            private const int WM_KEYDOWN = 0x0100;

            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg == WM_MOUSEMOVE || m.Msg == WM_LBUTTONDOWN ||
                    m.Msg == WM_RBUTTONDOWN || m.Msg == WM_KEYDOWN)
                {
                    ResetTimer();
                }
                return false;
            }
        }
    }
}