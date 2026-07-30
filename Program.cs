using System;
using System.Threading;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    internal static class Program
    {
        // 🟢 Tạo Mutex duy nhất cho toàn hệ thống Windows bằng GUID/Tên định danh cố định
        private static Mutex? _mutex = null;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Tên Mutex bí mật độc bản đại diện cho phần mềm Quản lý mật khẩu 2026
            const string mutexName = "Global\\QuanLyMatKhau2026_SingleInstance_Mutex_Guid_2026";

            // 1. Thử yêu cầu quyền sở hữu Mutex
            _mutex = new Mutex(true, mutexName, out bool createdNew);

            // 2. Nếu createdNew == false nghĩa là đã có 1 phiên bản của phần mềm đang chạy ngầm hoặc đang mở!
            if (!createdNew)
            {
                MessageBox.Show(
                    "Phần mềm Quản lý mật khẩu 2026 đang được chạy trên máy tính. Vui lòng kiểm tra dưới thanh Taskbar hoặc khay hệ thống.",
                    "Thông báo hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                // Đóng ứng dụng thứ 2 ngay lập tức
                return;
            }

            try
            {
                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();

                // 🟢 KÍCH HOẠT THEO DÕI TỰ ĐỘNG KHÓA TOÀN HỆ THỐNG
                Module_AutoLock.KhOI_TAO_TIMER();
                // 🟢 TỰ ĐỘNG KÍCH HOẠT CƠ CHẾ BẢO VỆ THƯ MỤC GỐC KHI MỞ PHẦN MỀM
                Module_BaoVeHeThong.ChinhSachBaoVeHeThongEXE(AppContext.BaseDirectory);
                // Chạy màn hình chính / Đăng nhập
                Application.Run(new Form1_DangNhap());
            }
            finally
            {
                // 3. Khi phần mềm thoát hoàn toàn -> Giải phóng Mutex cho lần chạy sau
                if (_mutex != null)
                {
                    _mutex.ReleaseMutex();
                    _mutex.Dispose();
                }
            }
        }
    }
}