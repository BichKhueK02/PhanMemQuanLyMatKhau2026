using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public partial class Form7_QuenMatKhau : Form
    {
        // Đường dẫn CSDL csdl1.db từ Module_DanDuongGPS
        private readonly string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
        private string ConnectionString => $"Data Source={dbPath};";
        public Form7_QuenMatKhau()
        {
            InitializeComponent();

            // Cấu hình cửa sổ Form chuẩn
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            // 🟢 Gán phím Enter mặc định cho nút Tìm lại mật khẩu
            this.AcceptButton = kryptonButton1_TimLauMatKhau;
            //Cách gọi Form7_QuenMatKhau_Shown như thế nào
            this.Shown += Form7_QuenMatKhau_Shown;
        }
        // 1. SỰ KIỆN FORM LOAD
        private void Form7_QuenMatKhau_Load(object sender, EventArgs e)
        {
            // Tự động kiểm tra và khởi tạo bảng CauHoiBaoMat nếu chưa có
            KiemTraVaTaoBangCauHoiBaoMat();

            // Nạp danh sách câu hỏi vào ComboBox 1 & ComboBox 2 (nếu trong Designer chưa thêm)

            Module_BaoMatAES.NapDanhSachCauHoiBaoMat(comboBox1_ChonCauHoiBaoMat1, comboBox1_ChonCauHoiBaoMat2);

            // Khóa không cho sửa 2 ô kết quả (chỉ hiển thị sau khi xác minh đúng)
            if (kryptonTextBox1_TenTaiKhoan != null) kryptonTextBox1_TenTaiKhoan.ReadOnly = true;
            if (kryptonTextBox2_MatMa != null) kryptonTextBox2_MatMa.ReadOnly = true;
            // Xóa sạch dữ liệu ô kết quả ban đầu
            kryptonTextBox1_TenTaiKhoan?.Clear();
            kryptonTextBox2_MatMa?.Clear();  
        }
        private void Form7_QuenMatKhau_Shown(object sender, EventArgs e)
        {
            kryptonTextBox1_CauTraLoi1.Focus();
        }
        // 2. HÀM TẠO BẢNG CÂU HỎI BẢO MẬT TỰ ĐỘNG      
        private void KiemTraVaTaoBangCauHoiBaoMat()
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
                    string createTableSql = @"
                        CREATE TABLE IF NOT EXISTS ""CauHoiBaoMat"" (
                            ""ID"" INTEGER NOT NULL,
                            ""CauHoiBaoMat_1"" TEXT,
                            ""CauTraLoi_1"" TEXT,
                            ""CauHoiBaoMat_2"" TEXT,
                            ""CauTraLoi_2"" TEXT,
                            PRIMARY KEY(""ID"" AUTOINCREMENT)
                        );";

                    using (SqliteCommand cmd = new SqliteCommand(createTableSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo bảng câu hỏi bảo mật:\n{ex.Message}",
                                "Lỗi SQLite", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void kryptonButton1_TimLauMatKhau_Click(object sender, EventArgs e)
        {
            string cauHoi1 = comboBox1_ChonCauHoiBaoMat1?.Text.Trim() ?? string.Empty;
            string cauTraLoi1 = kryptonTextBox1_CauTraLoi1?.Text.Trim() ?? string.Empty;
            string cauHoi2 = comboBox1_ChonCauHoiBaoMat2?.Text.Trim() ?? string.Empty;
            string cauTraLoi2 = kryptonTextBox1_CauTraLoi2?.Text.Trim() ?? string.Empty;

            // 1. Kiểm tra không được để trống
            if (string.IsNullOrEmpty(cauTraLoi1) || string.IsNullOrEmpty(cauTraLoi2))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ câu trả lời cho cả 2 câu hỏi bảo mật!",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Tra cứu dữ liệu câu hỏi bảo mật trong CSDL
            if (!File.Exists(dbPath))
            {
                MessageBox.Show("Chưa tìm thấy cơ sở dữ liệu hệ thống!",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool xacMinhThanhCong = false;
            try
            {
                using (SqliteConnection conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    string sqlCheck = "SELECT CauHoiBaoMat_1, CauTraLoi_1, CauHoiBaoMat_2, CauTraLoi_2 FROM CauHoiBaoMat;";

                    using (SqliteCommand cmd = new SqliteCommand(sqlCheck, conn))
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Giải mã dữ liệu từ CSDL bằng Module_BaoMatAES
                            string dbHoi1 = Module_BaoMatAES.GiaiMa(reader["CauHoiBaoMat_1"]?.ToString() ?? "");
                            string dbTraloi1 = Module_BaoMatAES.GiaiMa(reader["CauTraLoi_1"]?.ToString() ?? "");
                            string dbHoi2 = Module_BaoMatAES.GiaiMa(reader["CauHoiBaoMat_2"]?.ToString() ?? "");
                            string dbTraloi2 = Module_BaoMatAES.GiaiMa(reader["CauTraLoi_2"]?.ToString() ?? "");

                            // So sánh không phân biệt hoa thường và loại bỏ khoảng trắng thừa
                            bool khopHoi1 = string.Equals(dbHoi1, cauHoi1, StringComparison.OrdinalIgnoreCase);
                            bool khopTraLoi1 = string.Equals(dbTraloi1.Trim(), cauTraLoi1.Trim(), StringComparison.OrdinalIgnoreCase);
                            bool khopHoi2 = string.Equals(dbHoi2, cauHoi2, StringComparison.OrdinalIgnoreCase);
                            bool khopTraLoi2 = string.Equals(dbTraloi2.Trim(), cauTraLoi2.Trim(), StringComparison.OrdinalIgnoreCase);

                            if (khopHoi1 && khopTraLoi1 && khopHoi2 && khopTraLoi2)
                            {
                                xacMinhThanhCong = true;
                                break;
                            }
                        }
                    }
                }

                // 3. Nếu xác minh đúng -> Lấy thông tin và ĐĂNG NHẬP THẲNG
                if (xacMinhThanhCong)
                {
                    LayVaHienThiThongTinDangNhap();
                    MessageBox.Show("Xác minh thông tin bảo mật thành công! Đang chuyển vào màn hình chính...",
                                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 🟢 TRẢ VỀ DIALOGRESULT.OK ĐỂ FORM1 BIẾT VÀ CHO VÀO TRANG CHỦ LUÔN
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Câu hỏi hoặc câu trả lời bảo mật không chính xác!\nVui lòng kiểm tra lại.",
                                    "Xác minh thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    kryptonTextBox1_TenTaiKhoan?.Clear();
                    kryptonTextBox2_MatMa?.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi kiểm tra thông tin bảo mật:\n{ex.Message}",
                                "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LayVaHienThiThongTinDangNhap()
        {
            try
            {
                using (SqliteConnection conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();

                    // 🟢 SỬA LẠI: Đổi ASC thành DESC để lấy tài khoản mới nhất được thêm vào hệ thống
                    string sqlSelect = "SELECT TenTaiKhoan, MatKhau FROM DangNhap ORDER BY ID DESC LIMIT 1;";

                    using (SqliteCommand cmd = new SqliteCommand(sqlSelect, conn))
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string dbTaiKhoanMaHoa = reader["TenTaiKhoan"]?.ToString() ?? string.Empty;
                            string dbMatKhauMaHoa = reader["MatKhau"]?.ToString() ?? string.Empty;

                            // Giải mã AES 2 chiều
                            string taiKhoanGiaiMa = Module_BaoMatAES.GiaiMa(dbTaiKhoanMaHoa);
                            string matKhauGiaiMa = Module_BaoMatAES.GiaiMa(dbMatKhauMaHoa);

                            // Gán vào 2 TextBox kết quả
                            if (kryptonTextBox1_TenTaiKhoan != null) kryptonTextBox1_TenTaiKhoan.Text = taiKhoanGiaiMa;
                            if (kryptonTextBox2_MatMa != null) kryptonTextBox2_MatMa.Text = matKhauGiaiMa;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy thông tin tài khoản nào trong hệ thống!",
                                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi giải mã tài khoản:\n{ex.Message}",
                                "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // 6. SỰ KIỆN NÚT THOÁT     
        private void kryptonButton1_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}