using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace QuanLyMatKhau2026
{
    internal static class Module_BaoVeHeThong
    {
        /// <summary>
        /// 🛡️ CHÍNH SÁCH BẢO VỆ VÀ DỌN DẸP THƯ MỤC GỐC & THƯ MỤC DATABASE (SILENT)
        /// Quét và tiêu diệt toàn bộ tệp/thư mục lạ ngoài danh sách cho phép.
        /// </summary>
        /// <param name="rootPath">Đường dẫn thư mục gốc phần mềm (thường là AppContext.BaseDirectory)</param>
        public static void ChinhSachBaoVeHeThongEXE(string rootPath)
        {
            string currentExePath = AppDomain.CurrentDomain.BaseDirectory;

            // 🛑 BỎ QUA NẾU ĐANG CHẠY TRONG MÔI TRƯỜNG PHÁT TRIỂN / LẬP TRÌNH (BIN/DEBUG/RELEASE)
            bool isDevelopmentEnv = Debugger.IsAttached ||
                                    currentExePath.Contains(@"\bin\", StringComparison.OrdinalIgnoreCase) ||
                                    currentExePath.Contains(@"\bin\Debug\", StringComparison.OrdinalIgnoreCase) ||
                                    currentExePath.Contains(@"\bin\Release\", StringComparison.OrdinalIgnoreCase) ||
                                    currentExePath.Contains(@"net8.0-windows", StringComparison.OrdinalIgnoreCase);

            if (isDevelopmentEnv || string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath))
                return;

            // 🛡️ CHỐT CHẶN TỬ THẦN: Đảm bảo rootPath nằm đúng bên trong thư mục ứng dụng
            if (!rootPath.StartsWith(currentExePath, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // =========================================================
            // DANH SÁCH BẠCH KIM (WHITELIST) CẤP THƯ MỤC GỐC
            // =========================================================
            HashSet<string> allowedFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Database"
            };

            HashSet<string> allowedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "QuanLyMatKhau2026.exe",
                "QuanLyMatKhau2026.dll",
                "QuanLyMatKhau2026.deps.json",
                "QuanLyMatKhau2026.runtimeconfig.json",
                "Uninstall_PhanMemQuanLyMatKhau.exe",
                "e_sqlite3.dll",
                "Microsoft.Data.Sqlite.dll",
                "Krypton.Toolkit.dll"
            };

            // =========================================================
            // DANH SÁCH BẠCH KIM (WHITELIST) RIÊNG CHO THƯ MỤC DATABASE
            // =========================================================
            HashSet<string> allowedDatabaseFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "csdl1.db",
                "HuongDanSuDung.html",
                "NhatKy_Database.txt" // 🟢 Giữ lại tệp nhật ký riêng nằm trong thư mục Database
            };

            // Đường dẫn tệp nhật ký tổng quát ở thư mục gốc
            string currentLogFileName = $"NhatKy_ChinhSachBaoVe_{DateTime.Now:ddMMyyyy}.txt";
            string logPath = Path.Combine(rootPath, currentLogFileName);

            List<string> chiTiet = new List<string>(32);
            int fCount = 0, dCount = 0, eCount = 0;
            const int MAX_DELETE_PER_SESSION = 100;

            try
            {
                // =========================================================
                // 1. QUÉT & DỌN DẸP BÊN TRONG THƯ MỤC DATABASE
                // =========================================================
                string dbFolderPath = Path.Combine(rootPath, "Database");

                if (Directory.Exists(dbFolderPath))
                {
                    string dbLogPath = Path.Combine(dbFolderPath, "NhatKy_Database.txt");
                    List<string> chiTietDb = new List<string>(16);
                    int fCountDb = 0, dCountDb = 0, eCountDb = 0;

                    // 1a. Xóa toàn bộ thư mục con nằm trong Database (Database không được chứa thư mục con)
                    try
                    {
                        foreach (string subDirPath in Directory.EnumerateDirectories(dbFolderPath))
                        {
                            if (fCount + dCount >= MAX_DELETE_PER_SESSION) break;

                            DirectoryInfo subDirInfo = new DirectoryInfo(subDirPath);
                            try
                            {
                                RemoveReadOnlyRecursive(subDirInfo.FullName);
                                subDirInfo.Delete(true);
                                dCount++;
                                dCountDb++;
                                chiTietDb.Add($"[THƯ MỤC LẠ] Đã tiêu diệt: {subDirInfo.Name}");
                                chiTiet.Add($"[DATABASE - THƯ MỤC LẠ] Đã tiêu diệt: Database\\{subDirInfo.Name}");
                            }
                            catch
                            {
                                eCount++;
                                eCountDb++;
                                chiTietDb.Add($"[LỖI THƯ MỤC] Bị khóa: {subDirInfo.Name}");
                                chiTiet.Add($"[DATABASE - LỖI] Thư mục bị khóa: Database\\{subDirInfo.Name}");
                            }
                        }
                    }
                    catch { }

                    // 1b. Xóa toàn bộ tệp tin trong Database ngoài danh sách trắng và các tệp nhật ký NhatKy_*.txt
                    try
                    {
                        foreach (string filePath in Directory.EnumerateFiles(dbFolderPath))
                        {
                            if (fCount + dCount >= MAX_DELETE_PER_SESSION) break;

                            FileInfo fileInfo = new FileInfo(filePath);

                            // Bỏ qua csdl1.db, HuongDanSuDung.html và tệp nhật ký NhatKy_*.txt
                            if (allowedDatabaseFiles.Contains(fileInfo.Name) ||
                                fileInfo.Name.StartsWith("NhatKy_", StringComparison.OrdinalIgnoreCase))
                                continue;

                            bool daXoaThanhCong = XoaTepVoiCoCheRetry(fileInfo);
                            if (daXoaThanhCong)
                            {
                                fCount++;
                                fCountDb++;
                                chiTietDb.Add($"[TỆP LẠ] Đã xóa: {fileInfo.Name}");
                                chiTiet.Add($"[DATABASE - TỆP LẠ] Đã xóa: Database\\{fileInfo.Name}");
                            }
                            else
                            {
                                eCount++;
                                eCountDb++;
                                chiTietDb.Add($"[LỖI TỆP] Tệp bị khóa: {fileInfo.Name}");
                                chiTiet.Add($"[DATABASE - LỖI] Tệp bị khóa: Database\\{fileInfo.Name}");
                            }
                        }
                    }
                    catch { }

                    // 🟢 GHI TỆP NHẬT KÝ RIÊNG TRONG THƯ MỤC DATABASE KHI CÓ THAO TÁC XÓA
                    if (fCountDb > 0 || dCountDb > 0 || eCountDb > 0)
                    {
                        GhiDeNhatKy(dbLogPath, TaoNoiDungBaoCaoDatabase(fCountDb, dCountDb, eCountDb, chiTietDb));
                    }
                    else
                    {
                        // Nếu thư mục Database hoàn toàn sạch sẽ -> Dọn dẹp tệp log cũ trong Database (nếu có)
                        try
                        {
                            if (File.Exists(dbLogPath))
                            {
                                File.SetAttributes(dbLogPath, FileAttributes.Normal);
                                File.Delete(dbLogPath);
                            }
                        }
                        catch { }
                    }
                }

                // =========================================================
                // 2. XỬ LÝ THƯ MỤC LẠ Ở THƯ MỤC GỐC
                // =========================================================
                try
                {
                    foreach (string dirPath in Directory.EnumerateDirectories(rootPath))
                    {
                        if (fCount + dCount >= MAX_DELETE_PER_SESSION) break;

                        DirectoryInfo dirInfo = new DirectoryInfo(dirPath);

                        if ((dirInfo.Attributes & FileAttributes.ReparsePoint) != 0 || allowedFolders.Contains(dirInfo.Name))
                            continue;

                        try
                        {
                            RemoveReadOnlyRecursive(dirInfo.FullName);
                            dirInfo.Delete(true);
                            dCount++;
                            chiTiet.Add($"[THƯ MỤC RÁC] Đã tiêu diệt: {dirInfo.Name}");
                        }
                        catch
                        {
                            eCount++;
                            chiTiet.Add($"[LỖI THƯ MỤC] Bị khóa chặn: {dirInfo.Name}");
                        }
                    }
                }
                catch { }

                // =========================================================
                // 3. XỬ LÝ TỆP TIN LẠ Ở THƯ MỤC GỐC
                // =========================================================
                try
                {
                    foreach (string filePath in Directory.EnumerateFiles(rootPath))
                    {
                        if (fCount + dCount >= MAX_DELETE_PER_SESSION) break;

                        FileInfo fileInfo = new FileInfo(filePath);

                        // Giữ lại các tệp hệ thống và toàn bộ tệp nhật ký NhatKy_*.txt
                        if (allowedFiles.Contains(fileInfo.Name) ||
                            fileInfo.Name.StartsWith("NhatKy_", StringComparison.OrdinalIgnoreCase))
                            continue;

                        bool laTepThucThi = fileInfo.Extension.Equals(".exe", StringComparison.OrdinalIgnoreCase) ||
                                            fileInfo.Extension.Equals(".dll", StringComparison.OrdinalIgnoreCase);

                        bool daXoaThanhCong = XoaTepVoiCoCheRetry(fileInfo);

                        if (!daXoaThanhCong && laTepThucThi)
                        {
                            try
                            {
                                if (CuongBucTatTienTrinhDangLockFile(fileInfo.FullName, rootPath))
                                {
                                    daXoaThanhCong = XoaTepVoiCoCheRetry(fileInfo, retries: 5, delayMs: 100);

                                    if (daXoaThanhCong)
                                    {
                                        chiTiet.Add($"[TIÊU DIỆT SAU KILL] Đã ép xóa: {fileInfo.Name}");
                                    }
                                }
                            }
                            catch { }
                        }

                        if (daXoaThanhCong && !laTepThucThi)
                        {
                            fCount++;
                            chiTiet.Add($"[TỆP RÁC] Đã xóa trực tiếp: {fileInfo.Name}");
                        }
                        else if (daXoaThanhCong && laTepThucThi)
                        {
                            fCount++;
                            chiTiet.Add($"[TIÊU DIỆT EXE/DLL] Đã xóa trực tiếp: {fileInfo.Name}");
                        }
                        else
                        {
                            eCount++;
                            chiTiet.Add($"[THẤT BẠI] Tệp đang bị khóa chặt: {fileInfo.Name}");
                        }
                    }
                }
                catch { }

                // =========================================================
                // 4. ĐỒNG BỘ GHI NHẬT KÝ BẢO VỆ TỔNG QUÁT TẠI THƯ MỤC GỐC
                // =========================================================
                if (fCount > 0 || dCount > 0 || eCount > 0)
                {
                    GhiDeNhatKy(logPath, TaoNoiDungBaoCao(fCount, dCount, eCount, chiTiet));
                }
                else
                {
                    // Nếu môi trường hoàn toàn sạch sẽ -> Dọn dẹp tệp log cũ ở thư mục gốc (nếu có)
                    try
                    {
                        if (File.Exists(logPath))
                        {
                            File.SetAttributes(logPath, FileAttributes.Normal);
                            File.Delete(logPath);
                        }
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Lỗi chính sách bảo vệ hệ thống: {ex.Message}");
            }
        }

        #region HÀM BỔ TRỢ XỬ LÝ TỆP TIN & TIẾN TRÌNH

        private static void RemoveReadOnlyRecursive(string path)
        {
            try
            {
                DirectoryInfo d = new DirectoryInfo(path);
                d.Attributes &= ~FileAttributes.ReadOnly;

                foreach (FileInfo f in d.GetFiles())
                {
                    f.Attributes &= ~FileAttributes.ReadOnly;
                }

                foreach (DirectoryInfo subDir in d.GetDirectories())
                {
                    RemoveReadOnlyRecursive(subDir.FullName);
                }
            }
            catch { }
        }

        private static bool XoaTepVoiCoCheRetry(FileInfo fileInfo, int retries = 3, int delayMs = 50)
        {
            for (int i = 0; i < retries; i++)
            {
                try
                {
                    if (fileInfo.Exists)
                    {
                        fileInfo.Attributes = FileAttributes.Normal; // Ép gỡ ReadOnly
                        fileInfo.Delete(); // Xóa cứng trực tiếp
                    }
                    return true;
                }
                catch (UnauthorizedAccessException)
                {
                    return false;
                }
                catch (IOException)
                {
                    if (i < retries - 1) Thread.Sleep(delayMs);
                }
                catch
                {
                    return false;
                }
            }
            return false;
        }

        private static bool CuongBucTatTienTrinhDangLockFile(string filePath, string rootPath)
        {
            bool daKillThanhCong = false;
            try
            {
                var processList = Process.GetProcesses();
                foreach (Process p in processList)
                {
                    try
                    {
                        if (p.HasExited || p.Id <= 4) continue;

                        string processPath = p.MainModule?.FileName;
                        if (string.IsNullOrWhiteSpace(processPath) || !processPath.StartsWith(rootPath, StringComparison.OrdinalIgnoreCase))
                            continue;

                        if (processPath.Equals(filePath, StringComparison.OrdinalIgnoreCase))
                        {
                            p.Kill();
                            p.WaitForExit(1500);
                            daKillThanhCong = true;
                        }
                    }
                    catch { }
                    finally { p.Dispose(); }
                }
            }
            catch { }
            return daKillThanhCong;
        }

        /// <summary>
        /// Tạo nội dung báo cáo nhật ký riêng cho thư mục Database
        /// </summary>
        private static string TaoNoiDungBaoCaoDatabase(int files, int dirs, int errs, List<string> chiTiet)
        {
            string tenTaiKhoan = string.IsNullOrWhiteSpace(Module_PhienLamViec.TenTaiKhoanHienTai)
                ? "System (Quyền hệ thống)"
                : Module_PhienLamViec.TenTaiKhoanHienTai;

            StringBuilder sb = new StringBuilder();

            sb.AppendLine();
            sb.AppendLine($"[NHẬT KÝ BẢO VỆ THƯ MỤC DATABASE - {Module_PhienBan.TEN_PHAN_MEM.ToUpper()}]");
            sb.AppendLine("-------------------------------------------------------------");
            sb.AppendLine($"Phần mềm            : {Module_PhienBan.TEN_PHAN_MEM}");
            sb.AppendLine($"Thời gian thực hiện : ngày {DateTime.Now:dd/MM/yyyy}, giờ {DateTime.Now:HH:mm:ss}");
            sb.AppendLine($"Tài khoản thực hiện : {tenTaiKhoan}");
            sb.AppendLine($"Máy tính            : {Environment.MachineName}");
            sb.AppendLine($"Phạm vi bảo vệ      : Thư mục Database");
            sb.AppendLine("-------------------------------------------------------------");
            sb.AppendLine("KẾT QUẢ TỔNG HỢP:");
            sb.AppendLine($"- Tệp tin đã xóa   : {files:D2}");
            sb.AppendLine($"- Thư mục đã xóa   : {dirs:D2}");
            sb.AppendLine($"- Lỗi phát sinh    : {errs:D2}");
            sb.AppendLine("-------------------------------------------------------------");
            sb.AppendLine("CHI TIẾT XỬ LÝ:");

            foreach (string item in chiTiet) sb.AppendLine(item);

            sb.AppendLine("-------------------------------------------------------------");
            sb.AppendLine("Ghi chú: Thư mục Database độc quyền chỉ lưu trữ csdl1.db và HuongDanSuDung.html.");
            sb.AppendLine("Mọi tệp/thư mục khác xuất hiện sẽ tự động bị loại bỏ để đảm bảo an toàn.");
            sb.AppendLine("-------------------------------------------------------------");

            string result = sb.ToString();
            sb.Clear();
            return result;
        }

        private static string TaoNoiDungBaoCao(int files, int dirs, int errs, List<string> chiTiet)
        {
            string tenTaiKhoan = string.IsNullOrWhiteSpace(Module_PhienLamViec.TenTaiKhoanHienTai)
                ? "System (Quyền hệ thống)"
                : Module_PhienLamViec.TenTaiKhoanHienTai;

            StringBuilder sb = new StringBuilder();

            sb.AppendLine();
            sb.AppendLine($"[BÁO CÁO CƠ CHẾ BẢO VỆ HỆ THỐNG - {Module_PhienBan.TEN_PHAN_MEM.ToUpper()}]");
            sb.AppendLine("-------------------------------------------------------------");
            sb.AppendLine($"Tên phần mềm        : {Module_PhienBan.TEN_PHAN_MEM}");
            sb.AppendLine($"Phiên bản           : {Module_PhienBan.PHIEN_BAN}");
            sb.AppendLine($"Cập nhật ngày       : {Module_PhienBan.NGAY_CAP_NHAT}");
            sb.AppendLine($"Người phát triển    : {Module_PhienBan.NGUOI_PHAT_TRIEN}");
            sb.AppendLine($"Tài khoản hiện tại  : {tenTaiKhoan}");
            sb.AppendLine($"Máy tính            : {Environment.MachineName}");
            sb.AppendLine($"Thời gian thực hiện : ngày {DateTime.Now:dd/MM/yyyy}, giờ {DateTime.Now:HH:mm:ss}");
            sb.AppendLine($"Trạng thái          : Đã quét và xử lý thành công tệp/thư mục bất thường");
            sb.AppendLine("-------------------------------------------------------------");

            if (files > 0 || dirs > 0 || errs > 0)
            {
                sb.AppendLine("KẾT QUẢ TỔNG HỢP:");
                sb.AppendLine($"- Tệp tin đã xóa   : {files:D2}");
                sb.AppendLine($"- Thư mục đã xóa   : {dirs:D2}");
                sb.AppendLine($"- Lỗi phát sinh    : {errs:D2}");
                sb.AppendLine($"- Lý do            : Đây là thư mục độc quyền thuộc quản lý");
                sb.AppendLine($"                     và bảo vệ của {Module_PhienBan.TEN_PHAN_MEM}.");
                sb.AppendLine($"                     Hệ thống đã tự động loại bỏ");
                sb.AppendLine($"                     các tệp/thư mục không hợp lệ.");
            }
            else
            {
                sb.AppendLine("KẾT QUẢ TỔNG HỢP:");
                sb.AppendLine("Hệ thống ổn định, không phát hiện");
                sb.AppendLine("tệp hoặc thư mục bất thường.");
            }

            sb.AppendLine("-------------------------------------------------------------");
            sb.AppendLine("CHI TIẾT THỰC HIỆN:");

            foreach (string item in chiTiet) sb.AppendLine(item);

            sb.AppendLine("-------------------------------------------------------------");
            sb.AppendLine($"Ghi chú: Hoạt động tự vệ do {Module_PhienBan.TEN_PHAN_MEM} tự động thực thi.");
            sb.AppendLine("Quy trình diễn ra hoàn toàn trong phạm vi thư mục ứng dụng");
            sb.AppendLine("và không can thiệp vào các tài nguyên khác của hệ điều hành.");
            sb.AppendLine("-------------------------------------------------------------");

            string result = sb.ToString();
            sb.Clear();
            return result;
        }

        private static void GhiDeNhatKy(string logPath, string logContent)
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    var dir = Path.GetDirectoryName(logPath);
                    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                        Directory.CreateDirectory(dir);

                    if (File.Exists(logPath))
                        File.SetAttributes(logPath, FileAttributes.Normal);

                    File.WriteAllText(logPath, logContent, Encoding.UTF8);
                    return;
                }
                catch { Thread.Sleep(200); }
            }
        }

        #endregion
    }
}