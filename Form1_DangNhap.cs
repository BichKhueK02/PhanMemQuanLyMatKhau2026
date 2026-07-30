using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public partial class Form1_DangNhap : Form
    {
        // 🟢 Chuỗi kết nối chuẩn cho Microsoft.Data.Sqlite
        private readonly string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
        private string ConnectionString => $"Data Source={dbPath};";
        private int _soLanSaiMatKhau = 0;
        private bool _dangXuLyGoiYMatKhau_Pic2 = false;
        private bool _daGoiMatKhau_Pic2 = false; // 🟢 Biến cờ ghi nhớ trạng thái hiển thị mật khẩu
        public Form1_DangNhap()
        {
            InitializeComponent();

            // 1. Không cho phóng to / thu nhỏ
            this.MaximizeBox = false;
            this.MinimizeBox = true;

            // 2. Khóa viền Form - Không cho kéo giãn bằng chuột
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // 3. Tự động căn chính giữa màn hình khi mở
            this.StartPosition = FormStartPosition.CenterScreen;

            // 4. Chống méo / rớt dòng giao diện khi màn hình để Scale 125%, 150%
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.Shown += Form1_DangNhap_Shown;
        }
        private void Form1_DangNhap_Shown(object? sender, EventArgs e)
        {
            BeginInvoke(new MethodInvoker(() =>
            {
                DatConTroNhapLieuStandard();
            }));
        }
        // 🟢 Đổi thành async void để chờ hàm truy vấn CSDL tự động đổ dữ liệu
        private async void Form1_DangNhap_Load(object sender, EventArgs e)
        {
            // 1. Cấu hình ban đầu cho ô mật khẩu (Mặc định ẩn mật khẩu bằng ký tự '●')
            if (text_MatKhau != null)
            {
                text_MatKhau.PasswordChar = '●';
            }
            if (label2_PhienBan != null)
            {  
                label2_PhienBan.Text = Module_PhienBan.LayThongTinPhienBan();
            }

            // 2. Cấu hình Checkbox hiện mật khẩu và đồng bộ màu sắc ngay khi mở Form
            if (Check_HienMatKhau != null)
            {
                Check_HienMatKhau.Checked = false;

                // 🟢 CẬP NHẬT MÀU NGAY KHI MỞ FORM (Mặc định chưa tích -> Màu đỏ Crimson)
                CapNhatMauCheckBox(Check_HienMatKhau);

                Check_HienMatKhau.CheckedChanged -= Check_HienMatKhau_CheckedChanged;
                Check_HienMatKhau.CheckedChanged += Check_HienMatKhau_CheckedChanged;
            }

            if (pictureBox2_GoiMatKhau != null)
            {
                pictureBox2_GoiMatKhau.Click -= pictureBox2_GoiMatKhau_Click;
                pictureBox2_GoiMatKhau.Click += pictureBox2_GoiMatKhau_Click;
            }

            // Đảm bảo các nút không tự động đóng form ngoài ý muốn
            if (kryptonButton1_DangNhap != null) kryptonButton1_DangNhap.DialogResult = DialogResult.None;
            if (kryptonButton1_ThoatPhanMem != null) kryptonButton1_ThoatPhanMem.DialogResult = DialogResult.None;

            // Tự động kiểm tra và tạo bảng DangNhap nếu chưa có trong CSDL
            KiemTraVaTaoBangDangNhap();

            // Tự động kiểm tra cấu hình và đổ dữ liệu gợi ý
            await TuDongGoiYThongTinAsync();
            this.AcceptButton = kryptonButton1_DangNhap;
        }

        private void Check_HienMatKhau_CheckedChanged(object? sender, EventArgs e)
        {
            if (text_MatKhau != null && Check_HienMatKhau != null)
            {
                // Thay đổi ký tự ẩn/hiện mật khẩu
                text_MatKhau.PasswordChar = Check_HienMatKhau.Checked ? '\0' : '●';

                // 🟢 CẬP NHẬT MÀU CHỮ CHECKBOX KHI NGƯỜI DÙNG BẤM TÍCH / BỎ TÍCH
                CapNhatMauCheckBox(Check_HienMatKhau);
            }
        }

        // 🟢 HÀM CẬP NHẬT MÀU CHỮ CHECKBOX (ĐƯỢC GIỮ NGUYÊN)
        private void CapNhatMauCheckBox(CheckBox chk)
        {
            if (chk == null) return;

            if (chk.Checked)
            {
                chk.ForeColor = Color.DarkGreen; // Tích chọn -> Màu xanh lá sẫm
            }
            else
            {
                chk.ForeColor = Color.Crimson;   // Bỏ tích / Chưa tích -> Màu đỏ cảnh báo
            }
        }
        private async Task TuDongGoiYThongTinAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dbPath) || !File.Exists(dbPath)) return;

                await using var conn = new SqliteConnection(ConnectionString);
                await conn.OpenAsync();

                // 1. Đọc cấu hình xem có được phép đổ LUÔN ra Textbox không
                bool choPhepGoiYTen = false;
                bool choPhepGoiYPass = false;

                const string sqlConfig = "SELECT ChoPhepGoiYTenDangNhap, ChoPhepGoiYMatMa FROM CauHinh_HeThong ORDER BY ID DESC LIMIT 1;";
                await using (var cmdConfig = new SqliteCommand(sqlConfig, conn))
                await using (var readerConfig = await cmdConfig.ExecuteReaderAsync())
                {
                    if (await readerConfig.ReadAsync())
                    {
                        string rawTen = readerConfig["ChoPhepGoiYTenDangNhap"]?.ToString() ?? string.Empty;
                        string rawPass = readerConfig["ChoPhepGoiYMatMa"]?.ToString() ?? string.Empty;

                        choPhepGoiYTen = (Module_BaoMatAES.GiaiMa(rawTen) == "True");
                        choPhepGoiYPass = (Module_BaoMatAES.GiaiMa(rawPass) == "True");
                    }
                }

                // Nếu không cấu hình nào bật thì thoát luôn
                if (!choPhepGoiYTen && !choPhepGoiYPass) return;

                // 2. Lấy dữ liệu và đổ ra Textbox tương ứng
                const string sqlAccount = "SELECT TenTaiKhoan, MatKhau FROM DangNhap ORDER BY ID DESC LIMIT 1;";
                await using var cmdAccount = new SqliteCommand(sqlAccount, conn);
                await using var readerAcc = await cmdAccount.ExecuteReaderAsync();

                if (await readerAcc.ReadAsync())
                {
                    if (choPhepGoiYTen && text_TenDangNhap != null)
                    {
                        string tenGiaiMa = Module_BaoMatAES.GiaiMa(readerAcc["TenTaiKhoan"]?.ToString() ?? string.Empty);
                        text_TenDangNhap.Text = tenGiaiMa;
                    }

                    if (choPhepGoiYPass && text_MatKhau != null)
                    {
                        string passGiaiMa = Module_BaoMatAES.GiaiMa(readerAcc["MatKhau"]?.ToString() ?? string.Empty);
                        text_MatKhau.Text = passGiaiMa;
                    }
                }
            }
            catch { } // Lỗi âm thầm bỏ qua để Form load bình thường
        }
        private void DatConTroNhapLieuStandard()
        {
            string tenDangNhap = text_TenDangNhap?.Text.Trim() ?? string.Empty;
            string matKhau = text_MatKhau?.Text.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(tenDangNhap))
            {
                // 1. Tên đăng nhập trống -> Đặt trỏ chuột vào ô Tên đăng nhập
                text_TenDangNhap?.Focus();
                if (text_TenDangNhap != null)
                {
                    text_TenDangNhap.SelectionStart = text_TenDangNhap.Text.Length;
                    text_TenDangNhap.SelectionLength = 0;
                }
            }
            else if (string.IsNullOrEmpty(matKhau))
            {
                // 2. Tên đăng nhập đã có chữ, Mật khẩu trống -> Đặt trỏ chuột vào ô Mật khẩu
                text_MatKhau?.Focus();
                if (text_MatKhau != null)
                {
                    text_MatKhau.SelectionStart = text_MatKhau.Text.Length;
                    text_MatKhau.SelectionLength = 0;
                }
            }
            else
            {
                // 3. Cả 2 ô đều đã có chữ -> Không đặt trỏ chuột vào ô nào cả (Focus ra nút bấm/Form)
                if (kryptonButton1_DangNhap != null)
                {
                    kryptonButton1_DangNhap.Focus();
                }
                else
                {
                    this.ActiveControl = null;
                }
            }
        }
        private void KiemTraVaTaoBangDangNhap()
        {
            try
            {
                string dirPath = Path.GetDirectoryName(dbPath) ?? string.Empty;

                if (!string.IsNullOrEmpty(dirPath) && !Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }

                using (var conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = @"
                        CREATE TABLE IF NOT EXISTS ""DangNhap"" (
                            ""ID"" INTEGER NOT NULL,
                            ""TenTaiKhoan"" TEXT,
                            ""MatKhau"" TEXT,
                            ""ThoiGianTao"" TEXT,
                            PRIMARY KEY(""ID"" AUTOINCREMENT)
                        );";

                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo bảng đăng nhập: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void kryptonButton1_DangNhap_Click(object sender, EventArgs e)
        {
            string taiKhoan = text_TenDangNhap?.Text.Trim() ?? string.Empty;
            string matKhau = text_MatKhau?.Text.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(taiKhoan) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DatConTroNhapLieuStandard();
                return;
            }

            // 🟢 XỬ LÝ CHO TÀI KHOẢN ADMIN MẶC ĐỊNH
            if (string.Equals(taiKhoan, "Admin", StringComparison.OrdinalIgnoreCase) && matKhau == "0000")
            {
                _soLanSaiMatKhau = 0;

                // Gán động tên nhập từ ô Textbox vào biến toàn cục
                Module_PhienLamViec.TenTaiKhoanHienTai = taiKhoan;

                MoManHinhChinh();
                return;
            }

            try
            {
                if (!File.Exists(dbPath))
                {
                    MessageBox.Show("Chưa tìm thấy cơ sở dữ liệu hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool dangNhapThanhCong = false;

                using (var conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT TenTaiKhoan, MatKhau FROM DangNhap;";

                    using (var cmd = new SqliteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dbTaiKhoanMaHoa = reader["TenTaiKhoan"]?.ToString() ?? string.Empty;
                            string dbMatKhauMaHoa = reader["MatKhau"]?.ToString() ?? string.Empty;

                            string dbTaiKhoanGiaiMa = Module_BaoMatAES.GiaiMa(dbTaiKhoanMaHoa);
                            string dbMatKhauGiaiMa = Module_BaoMatAES.GiaiMa(dbMatKhauMaHoa);

                            if (string.Equals(dbTaiKhoanGiaiMa, taiKhoan, StringComparison.OrdinalIgnoreCase) && dbMatKhauGiaiMa == matKhau)
                            {
                                dangNhapThanhCong = true;
                                break;
                            }
                        }
                    }
                }

                if (dangNhapThanhCong)
                {
                    _soLanSaiMatKhau = 0;

                    // 🟢 LƯU ĐỘNG TÊN TÀI KHOẢN VỪA ĐĂNG NHẬP THÀNH CÔNG VÀO BIẾN TOÀN CỤC
                    Module_PhienLamViec.TenTaiKhoanHienTai = taiKhoan;
                    Module_PhienLamViec.CapNhatThongTinTuCSDL(); // Lấy nốt mã băm tùy chọn nếu có

                    MoManHinhChinh();
                }
                else
                {
                    _soLanSaiMatKhau++;

                    if (_soLanSaiMatKhau >= 3)
                    {
                        MessageBox.Show(
                            "Phát hiện hành vi có thể người dùng chưa được cấp quyền sử dụng phần mềm. Vui lòng cung cấp đúng thông tin đăng nhập ở phiên làm việc sau",
                            "Cảnh báo bảo mật",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        Application.Exit();
                    }
                    else
                    {
                        MessageBox.Show($"Tên đăng nhập hoặc mật khẩu không chính xác!\nBạn còn {3 - _soLanSaiMatKhau} lần thử.", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        text_MatKhau?.Clear();
                        DatConTroNhapLieuStandard();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối cơ sở dữ liệu:\n{ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MoManHinhChinh()
        {
            Form_TrangChu formChu = new Form_TrangChu();
            this.Hide();
            formChu.ShowDialog();
            this.Close();
        }
        private void kryptonButton1_ThoatPhanMem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        /// <summary>
        /// 🟢 SỰ KIỆN CLICK VÀO ẢNH ĐỂ GỢI Ý MẬT KHẨU (DỰA THEO CẤU HÌNH)
        /// </summary>
        private async void pictureBox2_GoiMatKhau_Click(object? sender, EventArgs e)
        {
            if (_dangXuLyGoiYMatKhau_Pic2) return;

            _dangXuLyGoiYMatKhau_Pic2 = true;

            try
            {
                // 🔴 LẦN BẤM THỨ 2: NẾU ĐÃ GỢI Ý MẬT KHẨU TỪ ẢNH RỒI -> XÓA TRẮNG
                if (_daGoiMatKhau_Pic2)
                {
                    if (text_MatKhau != null)
                    {
                        text_MatKhau.Clear();
                        text_MatKhau.PasswordChar = '●';
                        if (Check_HienMatKhau != null) Check_HienMatKhau.Checked = false;
                    }

                    DatConTroNhapLieuStandard();
                    _daGoiMatKhau_Pic2 = false;
                    return;
                }

                // 🟢 LẦN BẤM THỨ 1: KIỂM TRA QUYỀN ĐÚP CHUỘT TỪ CSDL
                if (string.IsNullOrWhiteSpace(dbPath) || !File.Exists(dbPath)) return;

                await using var conn = new SqliteConnection(ConnectionString);
                await conn.OpenAsync();

                bool choPhepClickAnh = false;

                const string sqlConfig = "SELECT ChoPhepDupChuotVaoAnhGoiMatKhau FROM CauHinh_HeThong ORDER BY ID DESC LIMIT 1;";
                await using (var cmdConfig = new SqliteCommand(sqlConfig, conn))
                await using (var readerConfig = await cmdConfig.ExecuteReaderAsync())
                {
                    if (await readerConfig.ReadAsync())
                    {
                        string rawClick = readerConfig["ChoPhepDupChuotVaoAnhGoiMatKhau"]?.ToString() ?? string.Empty;
                        choPhepClickAnh = (Module_BaoMatAES.GiaiMa(rawClick) == "True");
                    }
                }

                // NẾU CẤU HÌNH LÀ FALSE -> TỪ CHỐI THỰC HIỆN
                if (!choPhepClickAnh) return;

                // NẾU LÀ TRUE -> LẤY MẬT KHẨU VÀ ĐỔ RA LUÔN
                const string sqlAccount = "SELECT MatKhau FROM DangNhap ORDER BY ID DESC LIMIT 1;";
                await using var cmdAccount = new SqliteCommand(sqlAccount, conn);
                object? result = await cmdAccount.ExecuteScalarAsync();

                if (result != null && !string.IsNullOrWhiteSpace(result.ToString()))
                {
                    if (text_MatKhau != null)
                    {
                        string passGiaiMa = Module_BaoMatAES.GiaiMa(result.ToString()!);
                        text_MatKhau.Text = passGiaiMa;

                        text_MatKhau.Focus();
                        text_MatKhau.SelectionStart = text_MatKhau.Text.Length;
                        text_MatKhau.SelectionLength = 0;
                    }

                    _daGoiMatKhau_Pic2 = true;
                }
                else
                {
                    MessageBox.Show("Chưa có thông tin mật khẩu trong hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                if (text_MatKhau != null) text_MatKhau.Clear();
                _daGoiMatKhau_Pic2 = false;
                MessageBox.Show("Lỗi gọi gợi ý mật khẩu từ ảnh: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangXuLyGoiYMatKhau_Pic2 = false;
            }
        }
        private void kryptonLinkLabel2_LinkClicked(object sender, EventArgs e)
        {
            if (sender is Control clickedControl && !clickedControl.Enabled) return;

            bool tuDongDangNhapSauKhiTao = false;

            try
            {
                if (sender is Control c1) c1.Enabled = false;

                using (Form6_TaoTaiKhoan frm6 = new Form6_TaoTaiKhoan())
                {
                    frm6.Owner = this;
                    frm6.ShowInTaskbar = false;
                    frm6.StartPosition = FormStartPosition.CenterParent;

                    this.Hide();

                    // 🟢 NẾU FORM 6 TRẢ VỀ OK (TẠO TÀI KHOẢN THÀNH CÔNG) -> BẬT CỜ ĐĂNG NHẬP
                    DialogResult res = frm6.ShowDialog(this);
                    if (res == DialogResult.OK)
                    {
                        tuDongDangNhapSauKhiTao = true;
                    }
                }

                // 🟢 TIẾN HÀNH VÀO THẲNG MÀN HÌNH CHÍNH
                if (tuDongDangNhapSauKhiTao)
                {
                    _soLanSaiMatKhau = 0;
                    MoManHinhChinh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở màn hình Tạo tài khoản:\n{ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (sender is Control c2) c2.Enabled = true;

                if (!tuDongDangNhapSauKhiTao)
                {
                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        this.Show();
                        this.Activate();
                    }
                }
            }
        }
        private void kryptonLinkLabel_QuenMatKhau_LinkClicked(object sender, EventArgs e)
        {
            if (sender is Control clickedControl && !clickedControl.Enabled) return;

            bool dangNhapThanhCongTuQuenPass = false;

            try
            {
                if (sender is Control c1) c1.Enabled = false;

                using (Form7_QuenMatKhau frm7 = new Form7_QuenMatKhau())
                {
                    frm7.Owner = this;
                    frm7.ShowInTaskbar = false;
                    frm7.StartPosition = FormStartPosition.CenterParent;

                    this.Hide();

                    DialogResult result = frm7.ShowDialog(this);

                    if (result == DialogResult.OK)
                    {
                        dangNhapThanhCongTuQuenPass = true;
                    }
                }

                if (dangNhapThanhCongTuQuenPass)
                {
                    _soLanSaiMatKhau = 0;
                    Module_PhienLamViec.CapNhatThongTinTuCSDL();
                    MoManHinhChinh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở màn hình Khôi phục mật khẩu:\n{ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (sender is Control c2) c2.Enabled = true;

                if (dangNhapThanhCongTuQuenPass)
                {
                    _soLanSaiMatKhau = 0;
                    MoManHinhChinh();
                }
                else
                {
                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        this.Show();
                        this.Activate();
                    }
                }
            }
        }


    }
}