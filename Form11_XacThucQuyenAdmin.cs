using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public partial class Form11_XacThucQuyenAdmin : Form
    {
        private readonly string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
        private string ConnectionString => $"Data Source={dbPath};";
        private int _soLanSaiMatKhau = 0;

        public Form11_XacThucQuyenAdmin()
        {
            InitializeComponent();

            // Cấu hình cửa sổ dạng DialogPopup chuẩn
            this.ControlBox = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowIcon = true;

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent; // Căn giữa Form cha gọi nó
            this.TopMost = true; // Nổi lên trên cùng
            this.AutoScaleMode = AutoScaleMode.Dpi;

            this.Shown += Form11_XacThucQuyenAdmin_Shown;
        }

        /// <summary>
        /// 🟢 Overload cho phép truyền Tiêu đề Form tùy chỉnh linh hoạt khi gọi
        /// </summary>
        public Form11_XacThucQuyenAdmin(string tieuDeForm) : this()
        {
            if (!string.IsNullOrWhiteSpace(tieuDeForm))
            {
                this.Text = tieuDeForm;
            }
        }

        private void Form11_XacThucQuyenAdmin_Load(object sender, EventArgs e)
        {
            // 🟢 Triệt hạ cơ chế tự đóng của nút Xác thực (kryptonButton1_XacThuc)
            if (kryptonButton1_XacThuc != null)
            {
                kryptonButton1_XacThuc.DialogResult = DialogResult.None;
                this.AcceptButton = kryptonButton1_XacThuc; // Phím Enter = Xác thực
            }

            // Gán DialogResult.Cancel cho nút Thoát
            if (kryptonButton1_Thoat != null)
            {
                kryptonButton1_Thoat.DialogResult = DialogResult.Cancel;
            }

            // 1. Mặc định ẩn mật khẩu dạng '●'
            if (text_MatKhau != null)
            {
                text_MatKhau.PasswordChar = '●';
                text_MatKhau.Clear();
            }

            // 2. Cấu hình Checkbox Hiện mật khẩu
            if (Check_HienMatKhau != null)
            {
                Check_HienMatKhau.Checked = false;
                CapNhatMauCheckBox(Check_HienMatKhau);

                Check_HienMatKhau.CheckedChanged -= Check_HienMatKhau_CheckedChanged;
                Check_HienMatKhau.CheckedChanged += Check_HienMatKhau_CheckedChanged;
            }
        }

        private void Form11_XacThucQuyenAdmin_Shown(object? sender, EventArgs e)
        {
            // 🟢 Ép con trỏ chuột nhảy thẳng vào ô nhập mật khẩu
            this.BeginInvoke(new Action(() =>
            {
                if (text_MatKhau != null)
                {
                    this.ActiveControl = text_MatKhau;
                    text_MatKhau.Focus();
                    text_MatKhau.Select();
                    text_MatKhau.SelectionStart = text_MatKhau.Text.Length;
                    text_MatKhau.SelectionLength = 0;
                }
            }));
        }

        private void CapNhatMauCheckBox(CheckBox chk)
        {
            if (chk == null) return;
            chk.ForeColor = chk.Checked ? Color.DarkGreen : Color.Crimson;
        }

        private void Check_HienMatKhau_CheckedChanged(object? sender, EventArgs e)
        {
            if (text_MatKhau != null && Check_HienMatKhau != null)
            {
                text_MatKhau.PasswordChar = Check_HienMatKhau.Checked ? '\0' : '●';
                CapNhatMauCheckBox(Check_HienMatKhau);
            }
        }

        private void kryptonButton1_XacThuc_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.None;
            if (sender is KryptonButton btn) btn.DialogResult = DialogResult.None;

            string matKhauNhap = text_MatKhau?.Text.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(matKhauNhap))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu xác minh!", "Cảnh báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                text_MatKhau?.Focus();
                return;
            }

            try
            {
                string tenTaiKhoanHienTai = Module_PhienLamViec.TenTaiKhoanHienTai;

                // 1. Tài khoản Admin mặc định
                if (string.Equals(tenTaiKhoanHienTai, "Admin", StringComparison.OrdinalIgnoreCase) && matKhauNhap == "0000")
                {
                    _soLanSaiMatKhau = 0;
                    this.DialogResult = DialogResult.OK; // 🟢 XÁC THỰC THÀNH CÔNG
                    this.Close();
                    return;
                }

                // 2. Tra cứu trong CSDL
                if (!File.Exists(dbPath))
                {
                    MessageBox.Show("Không tìm thấy cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool xacMinhChinhXac = false;

                using (var conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT TenTaiKhoan, MatKhau FROM DangNhap;";

                    using (var cmd = new SqliteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string rawTen = reader["TenTaiKhoan"]?.ToString() ?? "";
                            string rawPass = reader["MatKhau"]?.ToString() ?? "";

                            string dbTen = Module_BaoMatAES.GiaiMa(rawTen);
                            string dbPass = Module_BaoMatAES.GiaiMa(rawPass);

                            if (string.Equals(dbTen, tenTaiKhoanHienTai, StringComparison.OrdinalIgnoreCase) && dbPass == matKhauNhap)
                            {
                                xacMinhChinhXac = true;
                                break;
                            }
                        }
                    }
                }

                if (xacMinhChinhXac)
                {
                    // 🟢 XÁC MINH THÀNH CÔNG -> TRẢ VỀ DIALOGRESULT.OK VÀ ĐÓNG FORM
                    _soLanSaiMatKhau = 0;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // 🔴 NHẬP SAI MẬT KHẨU
                    _soLanSaiMatKhau++;

                    if (_soLanSaiMatKhau >= 3)
                    {
                        MessageBox.Show(
                            "Bạn đã nhập sai mật khẩu quá 3 lần! Thao tác bị hủy bỏ để đảm bảo an toàn.",
                            "Cảnh báo bảo mật",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        this.DialogResult = DialogResult.Cancel; // HỦY THAO TÁC
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(
                            $"Mật khẩu không chính xác!\nBạn còn {3 - _soLanSaiMatKhau} lần thử.",
                            "Xác minh thất bại",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        text_MatKhau?.Clear();
                        text_MatKhau?.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xác minh mật khẩu:\n{ex.Message}", "Lỗi Hệ Thống",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void kryptonButton1_Thoat_Click(object sender, EventArgs e)
        {
            // 🔴 NÚT THOÁT / HỦY BỎ: Trả về Cancel để hủy hành động quan trọng
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

    }
}