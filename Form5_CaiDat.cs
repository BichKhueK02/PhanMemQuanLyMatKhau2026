using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public partial class Form5_CaiDat : Form
    {
        // 🟢 TỐI ƯU 1: Bộ đệm (Cache) cho các Form con để tái sử dụng RAM
        private Form8_CaiDatHeThong? _frm8CaiDatHeThong = null;
        private Form3_KyTuDacBiet? _frm3KyTuDacBiet = null;
        private Form4_DichVu? _frm4DichVu = null;
        private Form6_TaoTaiKhoan? _frm6TaoTaiKhoan = null;
        private Form7_QuenMatKhau? _frm7QuenMatKhau = null;
        private Form9_DichVuSo? _frm9DichVuSo = null;
        public Form5_CaiDat()
        {
            InitializeComponent();
        }
        private void Form5_CaiDat_Load(object sender, EventArgs e)
        {
            OpenForm8InsideTableLayoutPanel();

        }
        private void OpenForm8InsideTableLayoutPanel()
        {
            try
            {
                if (tableLayoutPanel3_ManHinhCaiDat == null) return;

                // Nếu form chưa tạo hoặc đã bị đóng/hủy -> Khởi tạo mới
                if (_frm8CaiDatHeThong == null || _frm8CaiDatHeThong.IsDisposed)
                {
                    _frm8CaiDatHeThong = new Form8_CaiDatHeThong();
                    _frm8CaiDatHeThong.TopLevel = false;                          // Dạng control nhúng
                    _frm8CaiDatHeThong.FormBorderStyle = FormBorderStyle.None;    // Tắt viền
                    _frm8CaiDatHeThong.Dock = DockStyle.Fill;                     // Trải đều ô
                }

                // Nếu chưa được Add vào TableLayoutPanel thì thêm vào
                if (!tableLayoutPanel3_ManHinhCaiDat.Controls.Contains(_frm8CaiDatHeThong))
                {
                    tableLayoutPanel3_ManHinhCaiDat.Controls.Clear(); // Dọn chỗ
                    tableLayoutPanel3_ManHinhCaiDat.Controls.Add(_frm8CaiDatHeThong, 0, 0);
                }

                _frm8CaiDatHeThong.BringToFront();
                _frm8CaiDatHeThong.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể hiển thị Cài đặt hệ thống:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private T HienThiFormNoi<T>(ref T frmInstance) where T : Form, new()
        {
            // Nếu chưa có hoặc đã bị Dispose -> Khởi tạo mới
            if (frmInstance == null || frmInstance.IsDisposed)
            {
                frmInstance = new T();
                frmInstance.Show(this);
            }
            else
            {
                // Nếu bị thu nhỏ -> Phóng to lại
                if (frmInstance.WindowState == FormWindowState.Minimized)
                {
                    frmInstance.WindowState = FormWindowState.Normal;
                }

                // Kéo lên trên cùng và kích hoạt
                frmInstance.BringToFront();
                frmInstance.Activate();
            }
            return frmInstance;
        }
        private void duyetKyTuDacBiet_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.None;
            if (sender is Krypton.Toolkit.KryptonButton btn) btn.DialogResult = DialogResult.None;

            try
            {
                HienThiFormNoi(ref _frm3KyTuDacBiet);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở giao diện Ký tự đặc biệt:\n{ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void themDichVu_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                HienThiFormNoi(ref _frm4DichVu);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở giao diện Quản lý Dịch vụ:\n{ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void themDichVuSo_toolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                HienThiFormNoi(ref _frm9DichVuSo);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở giao diện Quản lý Dịch vụ số:\n{ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void taoTaiKhoan_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                HienThiFormNoi(ref _frm6TaoTaiKhoan);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở giao diện Tạo tài khoản:\n{ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void quenMatKhau_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                HienThiFormNoi(ref _frm7QuenMatKhau);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở giao diện Khôi phục mật khẩu:\n{ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void goCaiDatPhanMem_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 🟢 TẦNG 1: Kiểm tra Debug
            bool isDebugging = System.Diagnostics.Debugger.IsAttached;

            // 🟢 TẦNG 2: Kiểm tra đường dẫn bin
            string appPath = Application.StartupPath;
            bool isDirectoryInBin = appPath.IndexOf(@"\bin\", StringComparison.OrdinalIgnoreCase) >= 0;

            if (isDebugging || isDirectoryInBin)
            {
                MessageBox.Show(
                    "Không thể thực thi do đang trong môi trường phát triển!\n\n" +
                    "Chức năng gỡ cài đặt chỉ hoạt động trên bản cài đặt chính thức của người dùng.",
                    "Cảnh báo môi trường", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Form11_XacThucQuyenAdmin frm11 = new Form11_XacThucQuyenAdmin("Xác thực quyền gỡ cài đặt phần mềm"))
            {
                frm11.StartPosition = FormStartPosition.CenterParent;

                if (frm11.ShowDialog(this) == DialogResult.OK)
                {
                    ThucHienGoiUninstaller();
                }
            }
        }
        private void ThucHienGoiUninstaller()
        {
            try
            {
                string baseDir = AppContext.BaseDirectory.TrimEnd('\\');
                string uninstallerPath = Module_DanDuongGPS.PhanMemHoTro; // Đường dẫn tới Uninstall_PhanMemQuanLyMatKhau.exe

                // 1. Kiểm tra sự tồn tại của tệp trên ổ cứng
                if (!File.Exists(uninstallerPath))
                {
                    MessageBox.Show("Không tìm thấy tệp hỗ trợ gỡ cài đặt (Uninstall_PhanMemQuanLyMatKhau.exe)!",
                                    "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 🟢 2. KIỂM TRA MÃ HASH TÍNH TOÀN VẸN
                if (!Module_BaoVeHDSD.KiemTraTepUninstallerHopLe(out string lyDoLoi))
                {
                    // a. Ghi nhật ký sự cố vi phạm vào tệp NhatKy_CoCheBaoVe.txt
                    GhiNhatKyCoCheBaoVe($"[CẢNH BÁO BẢO MẬT] Phát hiện tệp gỡ cài đặt bị can thiệp trái phép. Lý do: {lyDoLoi}");

                    // b. Tiến hành XÓA TỆP VI PHẠM ngay lập tức
                    try
                    {
                        File.Delete(uninstallerPath);
                        GhiNhatKyCoCheBaoVe("[HÀNH ĐỘNG] Đã xóa thành công tệp vi phạm khỏi hệ thống.");
                    }
                    catch (Exception exDelete)
                    {
                        GhiNhatKyCoCheBaoVe($"[LỖI XÓA TỆP] Không thể xóa tệp vi phạm. Chi tiết: {exDelete.Message}");
                    }

                    // c. Bật thông báo cảnh báo nghiêm trọng cho người dùng
                    MessageBox.Show(
                        $"CẢNH BÁO BẢO MẬT HỆ THỐNG:\n\n" +
                        $"Phát hiện tệp gỡ cài đặt (Uninstall_PhanMemQuanLyMatKhau.exe) đã bị can thiệp hoặc thay đổi mã nguồn trái phép!\n\n" +
                        $"• Chi tiết: {lyDoLoi}\n" +
                        $"• Tình trạng: Hệ thống đã XÓA tệp vi phạm và lưu vết vào 'NhatKy_CoCheBaoVe.txt'.\n\n" +
                        $"Thao tác gỡ cài đặt bị TỪ CHỐI để bảo đảm an toàn cho phần mềm!",
                        "Vi Phạm Bảo Mật",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop
                    );

                    return; // DỪNG THỰC THI NGAY LẬP TỨC
                }

                // 🟢 3. NẾU MÃ HASH HỢP LỆ -> TIẾN HÀNH MÃ HÓA TOKEN VÀ CHẠY UNINSTALLER
                string encryptedToken = BaoMatDong_Uninstall.MaHoa(BaoMatDong_Uninstall.NOI_DUNG_CAP_QUYEN);

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = uninstallerPath,
                    Arguments = $"\"{baseDir}\" \"{encryptedToken}\"",
                    WorkingDirectory = baseDir,
                    UseShellExecute = true
                };

                Process.Start(startInfo);
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thực thi: {ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Hàm bổ trợ tự động tạo và ghi nhật ký sự cố bảo vệ vào file NhatKy_CoCheBaoVe.txt
        /// </summary>
        private void GhiNhatKyCoCheBaoVe(string noiDung)
        {
            try
            {
                string logPath = Path.Combine(AppContext.BaseDirectory, "NhatKy_CoCheBaoVe.txt");
                string logEntry = $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {noiDung}{Environment.NewLine}";

                File.AppendAllText(logPath, logEntry, System.Text.Encoding.UTF8);
            }
            catch
            {
                // Âm thầm bỏ qua nếu bị khóa ghi file
            }
        }

        private void cauHinhHeThong_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Chuyển Focus vào Form 8 đang nhúng nếu nó đã được nạp
            if (_frm8CaiDatHeThong != null && !_frm8CaiDatHeThong.IsDisposed)
            {
                _frm8CaiDatHeThong.Activate();
            }
        }
        private void thongTinLienHe_ToolStripMenuItem_Click(object sender, EventArgs e)
    {
        string tieuDe = $"Giới thiệu - {Module_PhienBan.TEN_PHAN_MEM}";
        MessageBox.Show(TaoNoiDungGioiThieu(), tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
        private string TaoNoiDungGioiThieu()
        {
            string line = new string('─', 40);

            return $"""
        Phiên bản: {Module_PhienBan.PHIEN_BAN}
        Ngày đóng gói: {Module_PhienBan.NGAY_CAP_NHAT}
        Người phát triển: {Module_PhienBan.NGUOI_PHAT_TRIEN}
        {line}

        GIỚI THIỆU
        {Module_PhienBan.TEN_PHAN_MEM} hỗ trợ quản lý, lưu trữ và bảo vệ mật khẩu an toàn, khoa học. Dữ liệu được mã hóa và lưu trữ cục bộ trên máy tính, giúp bạn hoàn toàn chủ động kiểm soát và ngăn chặn nguy cơ rò rỉ thông tin.

        TÍNH NĂNG CHÍNH
        • Quản lý, tìm kiếm và lưu trữ mật khẩu an toàn.
        • Mã hóa dữ liệu bảo vệ thông tin cá nhân.
        • Khôi phục quyền truy cập qua câu hỏi bảo mật.
        • Giao diện tối giản, hoạt động ổn định.

        YÊU CẦU CẤU HÌNH
        • OS: Windows 10/11 (64-bit) | .NET Desktop Runtime 8.0+
        • Phần cứng: RAM 4GB+ | Đĩa trống 200MB+ | Màn hình 1366x768+

        KHUYẾN CÁO BẢO MẬT
        • Ghi nhớ kỹ mật khẩu và câu trả lời bảo mật (nếu quên cả 2, dữ liệu không thể khôi phục).
        • Không chia sẻ file cơ sở dữ liệu cho người không có thẩm quyền.
        • Thường xuyên sao lưu dữ liệu định kỳ để phòng sự cố.
        {line}
        
        BẢN QUYỀN: © {DateTime.Now.Year} {Module_PhienBan.NGUOI_PHAT_TRIEN}

        Xin chân thành cảm ơn Quý người dùng đã tin tưởng và sử dụng {Module_PhienBan.TEN_PHAN_MEM}!
        """;
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            _frm8CaiDatHeThong?.Dispose();
            _frm3KyTuDacBiet?.Dispose();
            _frm4DichVu?.Dispose();
            _frm6TaoTaiKhoan?.Dispose();
            _frm7QuenMatKhau?.Dispose();
            _frm9DichVuSo?.Dispose();
        }
        private void kryptonButton1_GoiFormKyTuDacBiet_Click(object sender, EventArgs e) { }
        private void kryptonButton1_QuanLyDichVu_Click(object sender, EventArgs e) { }
        private void kryptonButton1_GoCaiDat_Click(object sender, EventArgs e) { }
        private void kryptonButton1_TaoTiaKhoanMoi_Click(object sender, EventArgs e) { }
        private void kryptonButton1_QuenMatKhau_Click(object sender, EventArgs e) { }
        private void caiDatChung_ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        // Thêm vào trong class Form5_CaiDat
        public void ReloadDuLieuTuRam()
        {
            try
            {
                // Đảm bảo Form8 (Cài đặt hệ thống) được nạp lại hoặc ưu tiên hiển thị
                OpenForm8InsideTableLayoutPanel();

                System.Diagnostics.Debug.WriteLine("Form5: Đã nạp lại giao diện từ RAM thành công!");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi Reload Form5: {ex.Message}");
            }
        }
    }
}