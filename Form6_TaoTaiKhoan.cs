using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public partial class Form6_TaoTaiKhoan : Form
    {
        // 🟢 Chuỗi kết nối chuẩn cho Microsoft.Data.Sqlite
        private readonly string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
        private string ConnectionString => $"Data Source={dbPath};";

        public Form6_TaoTaiKhoan()
        {
            InitializeComponent();

            // Cấu hình cửa sổ form chuẩn
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AcceptButton = kryptonButton1_LuuTaiKhoanMoi;

            // 🟢 ĐĂNG KÝ SỰ KIỆN SHOWN (Bắt buộc để Focus hoạt động ổn định)
            this.Shown += Form6_TaoTaiKhoan_Shown;
        }

        // 1. SỰ KIỆN FORM LOAD   
        private void Form6_TaoTaiKhoan_Load(object sender, EventArgs e)
        {
            // 1. Kiểm tra và khởi tạo các bảng CSDL nếu chưa có
            KiemTraVaTaoBang();

            // 2. Nạp danh sách câu hỏi bảo mật vào 2 ComboBox
            Module_BaoMatAES.NapDanhSachCauHoiBaoMat(comboBox1_ChonCauHoiBaoMat1, comboBox1_ChonCauHoiBaoMat2);

            // 3. Cấu hình mặc định ẩn mật khẩu
            if (text_NhapMatKhauMoi != null)
                text_NhapMatKhauMoi.UseSystemPasswordChar = true;
            if (text_NhapLaiMatKhauMoi != null)
                text_NhapLaiMatKhauMoi.UseSystemPasswordChar = true;

            // 4. Cấu hình trạng thái ban đầu cho Check_HienMatKhau
            if (Check_HienMatKhau != null)
            {
                Check_HienMatKhau.Checked = false;
                Check_HienMatKhau.ForeColor = Color.Red; // Mặc định chưa tích -> màu đỏ
            }

            // Gán nút Enter cho thao tác lưu
            this.AcceptButton = kryptonButton1_LuuTaiKhoanMoi;
        }

        // 🟢 SỰ KIỆN SHOWN: Đợi Form vẽ xong 100% giao diện rồi mới kích hoạt Focus
        private void Form6_TaoTaiKhoan_Shown(object sender, EventArgs e)
        {
            if (text_TenDangNhapMoi != null && text_TenDangNhapMoi.CanFocus)
            {
                text_TenDangNhapMoi.Focus();
                text_TenDangNhapMoi.SelectAll();
            }
        }

        // 3. HÀM KIỂM TRA VÀ TẠO BẢNG TỰ ĐỘNG
        private void KiemTraVaTaoBang()
        {
            try
            {
                string dirPath = Path.GetDirectoryName(dbPath) ?? string.Empty;
                if (!string.IsNullOrEmpty(dirPath) && !Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }

                using (SqliteConnection conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();

                    // 🟢 Cập nhật bảng DangNhap có thêm cột MaBamTuyChon
                    string sqlDangNhap = @"
                CREATE TABLE IF NOT EXISTS DangNhap (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    TenTaiKhoan TEXT,
                    MatKhau TEXT,
                    MaBamTuyChon TEXT,
                    ThoiGianTao TEXT
                );";

                    using (SqliteCommand cmd = new SqliteCommand(sqlDangNhap, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Bảng CauHoiBaoMat
                    string sqlCauHoi = @"
                CREATE TABLE IF NOT EXISTS CauHoiBaoMat (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    CauHoiBaoMat_1 TEXT,
                    CauTraLoi_1 TEXT,
                    CauHoiBaoMat_2 TEXT,
                    CauTraLoi_2 TEXT
                );";

                    using (SqliteCommand cmd = new SqliteCommand(sqlCauHoi, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kiểm tra/tạo bảng cơ sở dữ liệu: " + ex.Message,
                                "Lỗi SQLite", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. SỰ KIỆN NÚT LƯU TÀI KHOẢN & CÂU HỎI BẢO MẬT  
        private void kryptonButton1_LuuTaiKhoanMoi_Click(object sender, EventArgs e)
        {
            string tenTaiKhoan = text_TenDangNhapMoi.Text.Trim();
            string matKhau = text_NhapMatKhauMoi.Text;
            string nhapLaiMatKhau = text_NhapLaiMatKhauMoi.Text;
            string maBamTuyChon = text_NhapMaBamTuyChon?.Text.Trim() ?? string.Empty;

            string cauHoi1 = comboBox1_ChonCauHoiBaoMat1?.Text.Trim() ?? string.Empty;
            string cauTraLoi1 = kryptonTextBox1_CauTraLoi1?.Text.Trim() ?? string.Empty;
            string cauHoi2 = comboBox1_ChonCauHoiBaoMat2?.Text.Trim() ?? string.Empty;
            string cauTraLoi2 = kryptonTextBox1_CauTraLoi2?.Text.Trim() ?? string.Empty;

            // 1. Kiểm tra nhập liệu
            if (string.IsNullOrEmpty(tenTaiKhoan) || string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(nhapLaiMatKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên tài khoản và Mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cauTraLoi1) || string.IsNullOrEmpty(cauTraLoi2))
            {
                MessageBox.Show("Vui lòng nhập câu trả lời cho cả 2 câu hỏi bảo mật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matKhau != nhapLaiMatKhau)
            {
                MessageBox.Show("Mật khẩu nhập lại không trùng khớp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (KiemTraTenTaiKhoanDaTonTai(tenTaiKhoan))
            {
                MessageBox.Show("Tên tài khoản này đã tồn tại trong hệ thống!", "Tài khoản trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Mã hóa dữ liệu bằng Module_BaoMatAES
            string tenTaiKhoanMaHoa = Module_BaoMatAES.MaHoa(tenTaiKhoan);
            string matKhauMaHoa = Module_BaoMatAES.MaHoa(matKhau);
            string maBamMaHoa = Module_BaoMatAES.MaHoa(maBamTuyChon);
            string thoiGianTao = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            string cauHoi1MaHoa = Module_BaoMatAES.MaHoa(cauHoi1);
            string cauTraLoi1MaHoa = Module_BaoMatAES.MaHoa(cauTraLoi1);
            string cauHoi2MaHoa = Module_BaoMatAES.MaHoa(cauHoi2);
            string cauTraLoi2MaHoa = Module_BaoMatAES.MaHoa(cauTraLoi2);

            try
            {
                using (SqliteConnection conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    using (SqliteTransaction transaction = conn.BeginTransaction())
                    {
                        // a) Chèn dữ liệu mới vào bảng DangNhap
                        string insertDangNhap = @"INSERT INTO DangNhap (TenTaiKhoan, MatKhau, MaBamTuyChon, ThoiGianTao) 
                                                  VALUES (@TenTaiKhoan, @MatKhau, @MaBamTuyChon, @ThoiGianTao);";

                        using (SqliteCommand cmd = new SqliteCommand(insertDangNhap, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@TenTaiKhoan", tenTaiKhoanMaHoa);
                            cmd.Parameters.AddWithValue("@MatKhau", matKhauMaHoa);
                            cmd.Parameters.AddWithValue("@MaBamTuyChon", maBamMaHoa);
                            cmd.Parameters.AddWithValue("@ThoiGianTao", thoiGianTao);
                            cmd.ExecuteNonQuery();
                        }

                        // b) Lưu bộ câu hỏi bảo mật
                        string deleteCauHoi = "DELETE FROM CauHoiBaoMat;";
                        using (SqliteCommand cmdDel = new SqliteCommand(deleteCauHoi, conn, transaction))
                        {
                            cmdDel.ExecuteNonQuery();
                        }

                        string insertCauHoi = @"INSERT INTO CauHoiBaoMat (CauHoiBaoMat_1, CauTraLoi_1, CauHoiBaoMat_2, CauTraLoi_2) 
                                                VALUES (@Hoi1, @TraLoi1, @Hoi2, @TraLoi2);";

                        using (SqliteCommand cmd = new SqliteCommand(insertCauHoi, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Hoi1", cauHoi1MaHoa);
                            cmd.Parameters.AddWithValue("@TraLoi1", cauTraLoi1MaHoa);
                            cmd.Parameters.AddWithValue("@Hoi2", cauHoi2MaHoa);
                            cmd.Parameters.AddWithValue("@TraLoi2", cauTraLoi2MaHoa);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }

                   /// MessageBox.Show("Tạo tài khoản thành công! Hệ thống đang tự động đăng nhập...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 🟢 NẠP THÔNG TIN VÀO PHIÊN LÀM VIỆC & BÁO KẾT QUẢ OK ĐỂ FORM 1 ĐĂNG NHẬP LUÔN
                    Module_PhienLamViec.TenTaiKhoanHienTai = tenTaiKhoan;
                    Module_PhienLamViec.MaBamTuyChonHienTai = maBamTuyChon;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu thông tin: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5. HÀM KIỂM TRA TÊN TÀI KHOẢN TRÙNG LẶP      
        private bool KiemTraTenTaiKhoanDaTonTai(string tenTaiKhoanMoi)
        {
            if (string.Equals(tenTaiKhoanMoi, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (!File.Exists(dbPath)) return false;

            try
            {
                using (SqliteConnection conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT TenTaiKhoan FROM DangNhap";

                    using (SqliteCommand cmd = new SqliteCommand(query, conn))
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dbTaiKhoanMaHoa = reader["TenTaiKhoan"]?.ToString() ?? string.Empty;
                            string dbTaiKhoanGiaiMa = Module_BaoMatAES.GiaiMa(dbTaiKhoanMaHoa);

                            if (string.Equals(dbTaiKhoanGiaiMa.Trim(), tenTaiKhoanMoi.Trim(), StringComparison.OrdinalIgnoreCase))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tra cứu danh sách tài khoản: " + ex.Message,
                                "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        // 6. SỰ KIỆN HIỆN / ẨN MẬT KHẨU & ĐỔI MÀU CHỮ        
        private void Check_HienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = Check_HienMatKhau.Checked;

            if (text_NhapMatKhauMoi != null)
                text_NhapMatKhauMoi.UseSystemPasswordChar = !isChecked;

            if (text_NhapLaiMatKhauMoi != null)
                text_NhapLaiMatKhauMoi.UseSystemPasswordChar = !isChecked;

            Check_HienMatKhau.ForeColor = isChecked ? Color.ForestGreen : Color.Red;
        }

        // 7. SỰ KIỆN NÚT THOÁT        
        private void kryptonButton1_Thoat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}