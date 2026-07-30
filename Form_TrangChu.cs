using Krypton.Toolkit;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public partial class Form_TrangChu : Form
    {
        // 🟢 TỐI ƯU 1: Tạo biến lưu trữ (Cache) để tái sử dụng Form thay vì liên tục "new"
        private Form2_TrangChu? _frmTrangChuChild = null;
        private Form5_CaiDat? _frmCaiDatChild = null;
        private Form? _activeForm = null;
        // 🟢 TỐI ƯU 2: Biến màu thành tĩnh (static readonly) để không tốn CPU tạo đi tạo lại
        private static readonly Color HighlightColor = Color.FromArgb(11, 199, 1);
        private KryptonButton? _currentButton = null;
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        private const int SW_RESTORE = 9;
        public Form_TrangChu()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;

            if (label2_PhienBan != null)
            {
                label2_PhienBan.Text = Module_PhienBan.LayThongTinPhienBan();
            }
        }
        private void Form_TrangChu_Load(object sender, EventArgs e)
        {
        
            Module_PhienLamViec.CapNhatLabelTaiKhoan(label2_TenTaiKhoanDangNhap);
            // 🟢 TỐI ƯU 3: Đã xóa code lặp. Chỉ gọi mở Form2 đúng 1 lần duy nhất khi chạy phần mềm
            HighlightNavButton(kryptonButton1_TrangChu);
            HienThiFormCon(LayHoacTaoForm2());

            // 🟢 Kiểm tra tính toàn vẹn tệp Hướng dẫn sử dụng ngay khi mở ứng dụng
            Module_BaoVeHDSD.KiemTraToanVenKhiKhoiDong();
        }
        // 🟢 TỐI ƯU 4: Hàm xử lý thông minh, CHỈ ẨN/HIỆN chứ không xóa bỏ Form khỏi RAM
        private void HienThiFormCon(Form childForm)
        {
            if (childForm == null || panelMain == null) return;

            // Nếu đúng là Form đang xem thì không làm gì cả (Chống giật khung hình)
            if (_activeForm == childForm) return;

            // Ẩn form hiện tại đi để chừa chỗ hiển thị (Không Close hay Dispose để giữ trạng thái nhập liệu)
            if (_activeForm != null && !_activeForm.IsDisposed)
            {
                _activeForm.Hide();
            }

            _activeForm = childForm;

            // Cấu hình nhúng vào Panel
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Nếu Form chưa từng được thêm vào Panel thì Add vào
            if (!panelMain.Controls.Contains(childForm))
            {
                panelMain.Controls.Add(childForm);
            }

            childForm.BringToFront();
            childForm.Show();
        }
        // ================= HÀM CACHING CÁC FORM CON =================
        private Form2_TrangChu LayHoacTaoForm2()
        {
            if (_frmTrangChuChild == null || _frmTrangChuChild.IsDisposed)
            {
                _frmTrangChuChild = new Form2_TrangChu();
            }
            return _frmTrangChuChild;
        }
        private Form5_CaiDat LayHoacTaoForm5()
        {
            if (_frmCaiDatChild == null || _frmCaiDatChild.IsDisposed)
            {
                _frmCaiDatChild = new Form5_CaiDat();
            }
            return _frmCaiDatChild;
        }
        // ============================================================
        public void CapNhatHienThiTaiKhoan(string tenTaiKhoan)
        {
            if (label2_TenTaiKhoanDangNhap != null && !label2_TenTaiKhoanDangNhap.IsDisposed)
            {
                label2_TenTaiKhoanDangNhap.Text = $"Tài khoản: {tenTaiKhoan}";
            }
        }
        private void kryptonButton1_TrangChu_Click(object sender, EventArgs e)
        {
            HighlightNavButton((KryptonButton)sender);

            // 1. KIỂM TRA RAM: Xem form đã tồn tại và đang sống trong bộ nhớ chưa?
            bool daTonTaiTrongRam = (_frmTrangChuChild != null && !_frmTrangChuChild.IsDisposed);

            // 2. GỌI FORM: Nếu chưa có sẽ tự new, nếu có rồi thì lấy từ cache
            Form2_TrangChu frm = LayHoacTaoForm2();

            // 3. ĐƯA LÊN MẶT TIỀN: Nhúng vào Panel và BringToFront
            HienThiFormCon(frm);

            // 4. XỬ LÝ DỮ LIỆU THÔNG MINH
            if (daTonTaiTrongRam)
            {
                // Nếu đã có trong RAM -> Gọi Reload để cập nhật dữ liệu mới nhất
                frm.ReloadDuLieuTuRam();
            }
            else
            {
                // Nếu mới khởi tạo (new) -> Bỏ qua, vì sự kiện Form_Load của Form2 sẽ tự động chạy
                System.Diagnostics.Debug.WriteLine("Form2 mới khởi tạo, đã chạy Form_Load tự động.");
            }
        }
        private void kryptonButton1_CaiDat_Click(object sender, EventArgs e)
        {
            HighlightNavButton((KryptonButton)sender);

            // 1. KIỂM TRA RAM
            bool daTonTaiTrongRam = (_frmCaiDatChild != null && !_frmCaiDatChild.IsDisposed);

            // 2. GỌI FORM
            Form5_CaiDat frm = LayHoacTaoForm5();

            // 3. ĐƯA LÊN MẶT TIỀN
            HienThiFormCon(frm);

            // 4. XỬ LÝ DỮ LIỆU THÔNG MINH
            if (daTonTaiTrongRam)
            {
                frm.ReloadDuLieuTuRam();
            }
        }
        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void HighlightNavButton(KryptonButton? clickedButton)
        {
            if (clickedButton == null || clickedButton.IsDisposed) return;
            if (_currentButton == clickedButton) return;

            if (_currentButton != null && !_currentButton.IsDisposed)
            {
                ResetKryptonButton(_currentButton);
            }

            _currentButton = clickedButton;
            ApplyHighlightColor(_currentButton);
        }
        private void ApplyHighlightColor(KryptonButton btn)
        {
            if (btn == null || btn.IsDisposed) return;

            btn.StateCommon.Back.Color1 = HighlightColor;
            btn.StateCommon.Back.Color2 = HighlightColor;

            btn.OverrideDefault.Back.Color1 = HighlightColor;
            btn.OverrideDefault.Back.Color2 = HighlightColor;

            btn.Refresh();
        }
        private void ResetKryptonButton(KryptonButton btn)
        {
            if (btn == null || btn.IsDisposed) return;

            btn.StateCommon.Back.Color1 = Color.Empty;
            btn.StateCommon.Back.Color2 = Color.Empty;

            btn.OverrideDefault.Back.Color1 = Color.Empty;
            btn.OverrideDefault.Back.Color2 = Color.Empty;

            btn.Refresh();
        }
        // 🟢 TỐI ƯU 5: Bắt buộc giải phóng toàn bộ rác khi Form Chính đóng lại
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // 🟢 Tự động tính và lưu Hash tệp HDSD vào csdl1.db khi thoát
            Module_BaoVeHDSD.LuuHashKhiThoat();
            _frmTrangChuChild?.Dispose();
            _frmCaiDatChild?.Dispose();
        }
        private void kryptonButton2_HuongDanSuDung_Click(object sender, EventArgs e)
        {
            // 1. Lấy đường dẫn tệp HTML từ Module_DanDuongGPS
            string duongDanHtml = Module_DanDuongGPS.DuongDanTepHuonDanSuDung;

            // 2. Kiểm tra tệp có tồn tại trên ổ cứng không
            if (!File.Exists(duongDanHtml))
            {
                MessageBox.Show("Không tìm thấy tệp Hướng dẫn sử dụng tại:\n" + duongDanHtml,
                                "Lỗi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 🟢 2.5 KIỂM TRA TÍNH TOÀN VẸN (HASH) - NẾU BỊ SỬA DỮ LIỆU THÌ TỪ CHỐI MỞ
            if (!Module_BaoVeHDSD.KiemTraTepHDSDHopLe(duongDanHtml, out string lyDoLoi))
            {
                MessageBox.Show($"CẢNH BÁO BẢO MẬT HỆ THỐNG:\n\n{lyDoLoi}\n\nHệ thống TỪ CHỐI MỞ TỆP để bảo vệ an toàn phần mềm!",
                                "Từ Chối Truy Cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return; // DỪNG LẠI NGAY LẬP TỨC!
            }

            try
            {
                // 3. KIỂM TRA TRONG RAM: Tìm xem có trình duyệt nào đang mở tệp này không
                string tieuDeCanTim = "Hướng Dẫn Sử Dụng - Quản Lý Mật Khẩu 2026";

                Process[] tienTrinhDangChay = Process.GetProcesses();
                foreach (Process p in tienTrinhDangChay)
                {
                    if (!string.IsNullOrEmpty(p.MainWindowTitle) &&
                        p.MainWindowTitle.IndexOf(tieuDeCanTim, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        IntPtr hWnd = p.MainWindowHandle;
                        if (hWnd != IntPtr.Zero)
                        {
                            ShowWindow(hWnd, SW_RESTORE);
                            SetForegroundWindow(hWnd);
                            return; // Đã lôi cửa sổ lên thành công từ RAM
                        }
                    }
                }

                // 4. NẾU CHƯA MỞ: Gọi trình duyệt mặc định của hệ thống để mở tệp
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = duongDanHtml,
                    UseShellExecute = true
                };

                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi cố gắng mở Hướng dẫn sử dụng:\n{ex.Message}",
                                "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}