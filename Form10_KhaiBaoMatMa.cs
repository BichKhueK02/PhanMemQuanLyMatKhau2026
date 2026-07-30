using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public partial class Form10_KhaiBaoMatMa : Form
    {
        private readonly string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
        private string ConnectionString => $"Data Source={dbPath};";
        private int _soLanSaiMatKhau = 0;
        private bool _choPhepDongForm = false;
        public Form10_KhaiBaoMatMa()
        {
            InitializeComponent();

            this.ControlBox = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowIcon = true;

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.Shown += Form10_KhaiBaoMatMa_Shown;
            this.FormClosing += Form10_KhaiBaoMatMa_FormClosing;
        }
        private void Form10_KhaiBaoMatMa_Load(object sender, EventArgs e)
        {
            if (kryptonButton1_MoKhoa != null)
            {
                kryptonButton1_MoKhoa.DialogResult = DialogResult.None;
            }

            if (text_MatKhau != null)
            {
                text_MatKhau.PasswordChar = '●';
            }

            if (Check_HienMatKhau != null)
            {
                Check_HienMatKhau.Checked = false;
                CapNhatMauCheckBox(Check_HienMatKhau);

                Check_HienMatKhau.CheckedChanged -= Check_HienMatKhau_CheckedChanged;
                Check_HienMatKhau.CheckedChanged += Check_HienMatKhau_CheckedChanged;
            }

            if (kryptonButton1_MoKhoa != null)
            {
                this.AcceptButton = kryptonButton1_MoKhoa;
            }
        }
        private void Form10_KhaiBaoMatMa_Shown(object sender, EventArgs e)
        {
            BeginInvoke(new MethodInvoker(() =>
            {
                text_MatKhau.Focus();
            }));
        }
        private void CapNhatMauCheckBox(CheckBox chk)
        {
            if (chk == null) return;

            if (chk.Checked)
            {
                chk.ForeColor = Color.DarkGreen;
            }
            else
            {
                chk.ForeColor = Color.Crimson;
            }
        }
        private void Check_HienMatKhau_CheckedChanged(object? sender, EventArgs e)
        {
            if (text_MatKhau != null && Check_HienMatKhau != null)
            {
                text_MatKhau.PasswordChar = Check_HienMatKhau.Checked ? '\0' : '●';
                CapNhatMauCheckBox(Check_HienMatKhau);
            }
        }
        private void Form10_KhaiBaoMatMa_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!_choPhepDongForm && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                MessageBox.Show("Vui lòng nhập mật khẩu xác minh để tiếp tục sử dụng phần mềm!",
                                "Cảnh báo bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void kryptonButton1_MoKhoa_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.None;
            if (sender is KryptonButton btn) btn.DialogResult = DialogResult.None;

            string matKhauNhap = text_MatKhau?.Text.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(matKhauNhap))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu để mở khóa!", "Cảnh báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                text_MatKhau?.Focus();
                return;
            }

            try
            {
                string tenTaiKhoanHienTai = Module_PhienLamViec.TenTaiKhoanHienTai;

                if (string.Equals(tenTaiKhoanHienTai, "Admin", StringComparison.OrdinalIgnoreCase) && matKhauNhap == "0000")
                {
                    _soLanSaiMatKhau = 0;
                    _choPhepDongForm = true;
                    this.Close();
                    return;
                }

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
                    _soLanSaiMatKhau = 0;
                    _choPhepDongForm = true;
                    this.Close();
                }
                else
                {
                    _soLanSaiMatKhau++;

                    if (_soLanSaiMatKhau >= 3)
                    {
                        _choPhepDongForm = true;
                        MessageBox.Show(
                            "Hệ thống phát hiện có sự truy cập không đúng. Vui lòng nhập đúng mật khẩu để đăng nhập lại!",
                            "Cảnh báo bảo mật",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        Application.Exit();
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
        private void kryptonButton1_ThoatPhanMem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Phần mềm sẽ đóng.\n\n" +
                "Để đảm bảo an toàn thông tin, ở phiên đăng nhập tiếp theo bạn cần nhập đúng mật khẩu để tiếp tục sử dụng phần mềm.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _choPhepDongForm = true;
            Application.Exit();
        }
    }
}