using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QuanLyMatKhau2026
{
    public partial class Form8_CaiDatHeThong : Form
    {
        private readonly string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
        private string ConnectionString => $"Data Source={dbPath};";
        public Form8_CaiDatHeThong()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.Sizable; // Cho phép thay đổi kích thước và hiển thị viền chuẩn
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            if (toolStripStatusLabel1_PhienBan != null)
            {
                toolStripStatusLabel1_PhienBan.Text = Module_PhienBan.LayThongTinPhienBan();
                // Kết quả trên giao diện: "Phần mềm Quản lý mật khẩu 2026 - Phiên bản 1.0.12"
            }
        }
        private void Form8_CaiDatHeThong_Load(object sender, EventArgs e)
        {
            // 🟢 0. Đăng ký sự kiện đổi màu chữ linh hoạt khi người dùng tích/bỏ tích CheckBox
            DangKySuKienDoiMauCheckBox();

            // 🟢 Đăng ký sự kiện Ẩn/Hiện thời gian khóa và Xử lý chọn "Không khóa"
            checkBox1_ChoPhepTuDongKhoaPhanMem.CheckedChanged += CheckBox_HienThiThoiGianKhoa_CheckedChanged;
            comboBox1_ThoiGianKhoaTuDong.SelectedIndexChanged += ComboBox_ThoiGianKhoa_SelectedIndexChanged;

            // 1. Khởi tạo bảng nếu chưa có
            KiemTraVaTaoBangCauHinh();

            // 2. Nạp dữ liệu ComboBox Thời gian khóa tự động
            if (comboBox1_ThoiGianKhoaTuDong.Items.Count == 0)
            {
                comboBox1_ThoiGianKhoaTuDong.Items.AddRange(new object[]
                {
                    "Không khóa", // Index 0
                    "30 giây",    // Index 1
                    "1 phút",     // Index 2
                    "3 phút",     // Index 3
                    "5 phút"      // Index 4
                });
            }

            // 3. Nạp dữ liệu ComboBox Chế độ phần mềm
            if (comboBox1_CheDoPhanMem.Items.Count == 0)
            {
                comboBox1_CheDoPhanMem.Items.AddRange(new object[]
                {
                    "Tạo khóa một chiều",
                    "Tạo khóa ngẫu nhiên"
                });
            }

            // 4. Tải cấu hình cũ từ CSDL lên giao diện (đã tích hợp giải mã và cập nhật màu)
            TaiCauHinhLenGiaoDien();
            InitToolTips();
        }
        private void InitToolTips()
        {
            if (toolTip1 == null) return;

            toolTip1.IsBalloon = true;
            toolTip1.ToolTipTitle = "Gợi ý thao tác";
            toolTip1.ToolTipIcon = ToolTipIcon.Info;

            // UX: phản hồi nhanh – không gây khó chịu
            toolTip1.InitialDelay = 300;
            toolTip1.AutoPopDelay = 2500;
            toolTip1.ReshowDelay = 100;
            toolTip1.ShowAlways = true;

            var tips = new Dictionary<Control, string>
    {
        // ===== QUẢN LÝ CÀI ĐẶT & TIỆN ÍCH =====
        { kryptonButton_LuuCaiDat, "Lưu cấu hình" }
    };

            foreach (var tip in tips)
            {
                if (tip.Key != null) // An toàn khi control bị ẩn / đổi tên
                    toolTip1.SetToolTip(tip.Key, tip.Value);
            }
        }
        //region HÀM XỬ LÝ MÀU SẮC CHECKBOX HỖ TRỢ UX
        private void CapNhatMauCheckBox(CheckBox chk)
        {
            if (chk == null) return;

            if (chk.Checked)
            {
                chk.ForeColor = Color.DarkGreen; // Màu xanh lá sẫm sang trọng
            }
            else
            {
                chk.ForeColor = Color.Crimson;   // Màu đỏ cảnh báo rõ ràng
            }
        }
        /// <summary>
        /// 🟢 Đăng ký sự kiện CheckedChanged hàng loạt cho các CheckBox
        /// </summary>
        private void DangKySuKienDoiMauCheckBox()
        {
            CheckBox[] listCheckBox = new CheckBox[]
            {
                checkBox1_ChoPhepGoiYTenDangNhap,
                checkBox1_ChoPhepGoiYMatMa,
                checkBox1_ChoPhepDupChuotVaoAnhGoiMatKhau,
                checkBox1_ChoPhepTuDongKhoaPhanMem
            };

            foreach (var chk in listCheckBox)
            {
                if (chk != null)
                {
                    // Hủy đăng ký cũ (nếu có) để tránh trùng lặp sự kiện
                    chk.CheckedChanged -= CheckBox_DoiMau_CheckedChanged;
                    chk.CheckedChanged += CheckBox_DoiMau_CheckedChanged;
                }
            }
        }
        /// <summary>
        /// 🟢 Sự kiện dùng chung cho tất cả CheckBox khi thay đổi trạng thái Tích/Bỏ tích
        /// </summary>
        private void CheckBox_DoiMau_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is CheckBox chk)
            {
                CapNhatMauCheckBox(chk);
            }
        }
        /// <summary>
        /// 🟢 Cập nhật lại màu sắc cho tất cả CheckBox trên Form cùng lúc
        /// </summary>
        private void CapNhatToanBoMauCheckBox()
        {
            CapNhatMauCheckBox(checkBox1_ChoPhepGoiYTenDangNhap);
            CapNhatMauCheckBox(checkBox1_ChoPhepGoiYMatMa);
            CapNhatMauCheckBox(checkBox1_ChoPhepDupChuotVaoAnhGoiMatKhau);
            CapNhatMauCheckBox(checkBox1_ChoPhepTuDongKhoaPhanMem);
        }
        //endregion
        //region LOGIC ẨN HIỆN COMBOBOX THỜI GIAN KHÓA
        /// <summary>
        /// 🟢 Ẩn/Hiện Label và ComboBox dựa vào trạng thái của CheckBox tự động khóa
        /// </summary>
        private void CheckBox_HienThiThoiGianKhoa_CheckedChanged(object? sender, EventArgs e)
        {
            bool dangDuocTich = checkBox1_ChoPhepTuDongKhoaPhanMem.Checked;

            // Nếu được tích -> Hiện, Nếu bỏ tích -> Ẩn
            label1_ThoiGianKhoaTuDong.Visible = dangDuocTich;
            comboBox1_ThoiGianKhoaTuDong.Visible = dangDuocTich;

            // 🟢 THÊM MỚI THEO YÊU CẦU UX: 
            // Nếu người dùng tích bật (True) mà ComboBox đang ở "Không khóa" (Index 0) 
            // hoặc chưa chọn gì (Index -1), thì tự động nảy sang "30 giây" (Index 1) cho đẹp.
            if (dangDuocTich && comboBox1_ThoiGianKhoaTuDong.SelectedIndex <= 0)
            {
                comboBox1_ThoiGianKhoaTuDong.SelectedIndex = 1; // "30 giây"
            }
        }
        /// <summary>
        /// 🟢 Tự động bỏ tích CheckBox nếu người dùng cố tình chọn "Không khóa"
        /// </summary>
        private void ComboBox_ThoiGianKhoa_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (comboBox1_ThoiGianKhoaTuDong.SelectedItem?.ToString() == "Không khóa")
            {
                // Tự động bỏ tích CheckBox
                checkBox1_ChoPhepTuDongKhoaPhanMem.Checked = false;
            }
        }
        private void KiemTraVaTaoBangCauHinh()
        {
            try
            {
                using (SqliteConnection conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = @"
                        CREATE TABLE IF NOT EXISTS ""CauHinh_HeThong"" (
                          ""ID"" INTEGER NOT NULL,
                          ""ChoPhepGoiYTenDangNhap"" TEXT,
                          ""ChoPhepGoiYMatMa"" TEXT,
                          ""ChoPhepDupChuotVaoAnhGoiMatKhau"" TEXT,
                          ""ChoPhepTuDongKhoaPhanMem"" TEXT,
                          ""ThoiGianKhoaTuDong"" TEXT,
                          ""CheDoPhanMem"" TEXT,
                          PRIMARY KEY(""ID"" AUTOINCREMENT)
                        );";
                    using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo bảng cấu hình: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void TaiCauHinhLenGiaoDien()
        {
            try
            {
                using (SqliteConnection conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT * FROM CauHinh_HeThong ORDER BY ID DESC LIMIT 1;";
                    using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Đọc dữ liệu mã hóa từ CSDL
                            string goiYTenMaHoa = reader["ChoPhepGoiYTenDangNhap"]?.ToString() ?? string.Empty;
                            string goiYMatMaMaHoa = reader["ChoPhepGoiYMatMa"]?.ToString() ?? string.Empty;
                            string dupChuotVaoAnhDeGoiMatKhau = reader["ChoPhepDupChuotVaoAnhGoiMatKhau"]?.ToString() ?? string.Empty;
                            string tuDongKhoaMaHoa = reader["ChoPhepTuDongKhoaPhanMem"]?.ToString() ?? string.Empty;
                            string thoiGianMaHoa = reader["ThoiGianKhoaTuDong"]?.ToString() ?? string.Empty;
                            string cheDoMaHoa = reader["CheDoPhanMem"]?.ToString() ?? string.Empty;

                            // Giải mã
                            string goiYTenGiaiMa = Module_BaoMatAES.GiaiMa(goiYTenMaHoa);
                            string goiYMatMaGiaiMa = Module_BaoMatAES.GiaiMa(goiYMatMaMaHoa);
                            string dupChuotVaoAnhDeGoiMatKhauGiaiMa = Module_BaoMatAES.GiaiMa(dupChuotVaoAnhDeGoiMatKhau);
                            string tuDongKhoaGiaiMa = Module_BaoMatAES.GiaiMa(tuDongKhoaMaHoa);
                            string thoiGianGiaiMa = Module_BaoMatAES.GiaiMa(thoiGianMaHoa);
                            string cheDoGiaiMa = Module_BaoMatAES.GiaiMa(cheDoMaHoa);

                            // Gán giá trị lên các Control
                            checkBox1_ChoPhepGoiYTenDangNhap.Checked = (goiYTenGiaiMa == "True");
                            checkBox1_ChoPhepGoiYMatMa.Checked = (goiYMatMaGiaiMa == "True");
                            checkBox1_ChoPhepDupChuotVaoAnhGoiMatKhau.Checked = (dupChuotVaoAnhDeGoiMatKhauGiaiMa == "True");
                            checkBox1_ChoPhepTuDongKhoaPhanMem.Checked = (tuDongKhoaGiaiMa == "True");

                            string thoiGian = string.IsNullOrEmpty(thoiGianGiaiMa) ? "1 phút" : thoiGianGiaiMa;
                            if (comboBox1_ThoiGianKhoaTuDong.Items.Contains(thoiGian))
                                comboBox1_ThoiGianKhoaTuDong.SelectedItem = thoiGian;
                            else
                                comboBox1_ThoiGianKhoaTuDong.SelectedIndex = 1;

                            string cheDo = string.IsNullOrEmpty(cheDoGiaiMa) ? "Tạo khóa một chiều" : cheDoGiaiMa;
                            if (comboBox1_CheDoPhanMem.Items.Contains(cheDo))
                                comboBox1_CheDoPhanMem.SelectedItem = cheDo;
                            else
                                comboBox1_CheDoPhanMem.SelectedIndex = 0;
                        }
                        else
                        {
                            // Nếu bảng trống thì đặt mặc định
                            comboBox1_ThoiGianKhoaTuDong.SelectedIndex = 1; // "30 giây"
                            comboBox1_CheDoPhanMem.SelectedIndex = 0;
                        }
                    }
                }

                // 🟢 ĐỒNG BỘ MÀU XANH / ĐỎ CHO TẤT CẢ CHECKBOX SAU KHI TẢI DỮ LIỆU BẢNG LÊN
                CapNhatToanBoMauCheckBox();

                // 🟢 Cập nhật lại ẩn/hiện ComboBox lúc Form mới mở lên
                label1_ThoiGianKhoaTuDong.Visible = checkBox1_ChoPhepTuDongKhoaPhanMem.Checked;
                comboBox1_ThoiGianKhoaTuDong.Visible = checkBox1_ChoPhepTuDongKhoaPhanMem.Checked;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải cấu hình: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // Sự kiện nút Lưu Cài Đặt (có tích hợp mã hóa AES trước khi lưu)
        private async void kryptonButton_LuuCaiDat_Click(object sender, EventArgs e)
        {
            string tenGoc = kryptonButton_LuuCaiDat.Values.Text;
            Image hiconGoc = kryptonButton_LuuCaiDat.Values.Image;

            try
            {
                // 🟢 Sửa lỗi mâu thuẫn giao diện (Đã tích ô khóa nhưng thời gian là "Không khóa")
                if (checkBox1_ChoPhepTuDongKhoaPhanMem.Checked && comboBox1_ThoiGianKhoaTuDong.SelectedItem?.ToString() == "Không khóa")
                {
                    checkBox1_ChoPhepTuDongKhoaPhanMem.Checked = false; // Hệ thống tự động gỡ tích ngay trên UI
                }

                kryptonButton_LuuCaiDat.Enabled = false;
                kryptonButton_LuuCaiDat.Values.Text = "Đang lưu...";
                kryptonButton_LuuCaiDat.Values.Image = null;
                kryptonButton_LuuCaiDat.Refresh();

                // Lấy giá trị thô từ giao diện sau khi đã fix lỗi logic ở trên
                string goiYTen = checkBox1_ChoPhepGoiYTenDangNhap.Checked.ToString();
                string goiYMatKhau = checkBox1_ChoPhepGoiYMatMa.Checked.ToString();
                string dupChuotVaoAnhDeGoiMatKhau = checkBox1_ChoPhepDupChuotVaoAnhGoiMatKhau.Checked.ToString();
                string tuDongKhoa = checkBox1_ChoPhepTuDongKhoaPhanMem.Checked.ToString();

                string thoiGianKhoa = comboBox1_ThoiGianKhoaTuDong.SelectedItem?.ToString() ?? "1 phút";
                string cheDo = comboBox1_CheDoPhanMem.SelectedItem?.ToString() ?? "Tạo khóa một chiều";

                // Gọi hàm Module_BaoMatAES.MaHoa() để mã hóa dữ liệu trước khi đẩy vào CSDL
                string goiYTenMaHoa = Module_BaoMatAES.MaHoa(goiYTen);
                string goiYMatKhauMaHoa = Module_BaoMatAES.MaHoa(goiYMatKhau);
                string dupChuotVaoAnhDeGoiMatKhauMaHoa = Module_BaoMatAES.MaHoa(dupChuotVaoAnhDeGoiMatKhau);
                string tuDongKhoaMaHoa = Module_BaoMatAES.MaHoa(tuDongKhoa);
                string thoiGianKhoaMaHoa = Module_BaoMatAES.MaHoa(thoiGianKhoa);
                string cheDoMaHoa = Module_BaoMatAES.MaHoa(cheDo);

                using (SqliteConnection conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();

                    // Kiểm tra xem đã có dòng cấu hình nào chưa
                    long count = 0;
                    string countSql = "SELECT COUNT(*) FROM CauHinh_HeThong;";
                    using (SqliteCommand cmdCount = new SqliteCommand(countSql, conn))
                    {
                        count = (long)cmdCount.ExecuteScalar();
                    }

                    string sql = "";
                    if (count > 0)
                    {
                        // Nếu có rồi thì cập nhật vào dòng mới nhất (ID lớn nhất)
                        sql = @"UPDATE CauHinh_HeThong 
                                SET ChoPhepGoiYTenDangNhap = @GoiYTen, 
                                    ChoPhepGoiYMatMa = @GoiYMatKhau, 
                                    ChoPhepDupChuotVaoAnhGoiMatKhau = @DupChuotVaoAnhDeGoiMatKhau,
                                    ChoPhepTuDongKhoaPhanMem = @TuDongKhoa, 
                                    ThoiGianKhoaTuDong = @ThoiGian, 
                                    CheDoPhanMem = @CheDo 
                                WHERE ID = (SELECT MAX(ID) FROM CauHinh_HeThong);";
                    }
                    else
                    {
                        // Nếu chưa có thì thêm mới dòng đầu tiên
                        sql = @"INSERT INTO CauHinh_HeThong 
                                (ChoPhepGoiYTenDangNhap, ChoPhepGoiYMatMa, ChoPhepDupChuotVaoAnhGoiMatKhau, ChoPhepTuDongKhoaPhanMem, ThoiGianKhoaTuDong, CheDoPhanMem) 
                                VALUES (@GoiYTen, @GoiYMatKhau, @DupChuotVaoAnhDeGoiMatKhau, @TuDongKhoa, @ThoiGian, @CheDo);";
                    }

                    using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                    {
                        // Truyền các giá trị đã mã hóa vào Parameters
                        cmd.Parameters.AddWithValue("@GoiYTen", goiYTenMaHoa);
                        cmd.Parameters.AddWithValue("@GoiYMatKhau", goiYMatKhauMaHoa);
                        cmd.Parameters.AddWithValue("@DupChuotVaoAnhDeGoiMatKhau", dupChuotVaoAnhDeGoiMatKhauMaHoa);
                        cmd.Parameters.AddWithValue("@TuDongKhoa", tuDongKhoaMaHoa);
                        cmd.Parameters.AddWithValue("@ThoiGian", thoiGianKhoaMaHoa);
                        cmd.Parameters.AddWithValue("@CheDo", cheDoMaHoa);
                        cmd.ExecuteNonQuery();
                    }
                }
                Module_AutoLock.CapNhatCauHinhTuCSDL();
                await Task.Delay(100); // Hiệu ứng mượt mắt
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu cấu hình: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                kryptonButton_LuuCaiDat.Values.Text = tenGoc;
                kryptonButton_LuuCaiDat.Values.Image = hiconGoc;
                kryptonButton_LuuCaiDat.Enabled = true;
            }
        }
    }
}