using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public partial class Form9_DichVuSo : Form
    {
        // Trỏ kết nối sang CSDL 1
        private readonly string _csdl1Path = Module_DanDuongGPS.DuongDanCSDL1;
        private const string TEN_BANG = "DanhSach_TenDichVuSo";
        private int _selectedID = -1;
        private bool isEditing = false;

        public Form9_DichVuSo()
        {
            InitializeComponent();

            // =========================================================================
            // CẤU HÌNH CĂN GIỮA MÀN HÌNH / FORM CHA (BẮT BUỘC ĐẶT Ở ĐÂY)
            // =========================================================================
            this.StartPosition = FormStartPosition.CenterScreen; // Căn chính giữa màn hình
            this.FormBorderStyle = FormBorderStyle.FixedSingle;  // Khóa viền không cho kéo giãn
            this.MaximizeBox = false;                            // Tắt nút phóng to
            this.MinimizeBox = false;                            // Tắt nút thu nhỏ
            this.AutoScaleMode = AutoScaleMode.Dpi;              // Chống mờ/méo giao diện

            Load += Form9_DichVuSo_Load;
            kryptonDataGridView1_DanhSach_DonVi.CellClick += kryptonDataGridView1_DanhSach_DonVi_CellClick;

            InitToolTips();
        }

        private void Form9_DichVuSo_Load(object? sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.AcceptButton = kryptonButton1_Them; // ✅ Enter = Thêm

            this.Text = "Quản lý danh sách tên dịch vụ số";

            TaoBangNeuChuaCo();
            LoadDanhSachDonVi();
            ResetInput();
            textBox_TenDichVu.Focus();
        }

        private void InitToolTips()
        {
            toolTip1.IsBalloon = true;
            toolTip1.ToolTipTitle = "Gợi ý thao tác";
            toolTip1.ToolTipIcon = ToolTipIcon.Info;

            var tips = new Dictionary<Control, string>
            {
                { kryptonButton1_Them, "Thêm dịch vụ số mới" },
                { kryptonButton1_Sua, "Chỉnh sửa tên dịch vụ số đang chọn" },
                { kryptonButton1_Xoa, "Xóa dịch vụ số đang chọn" },
                { textBox_TenDichVu, "Nhập tên dịch vụ số (VD: OTP, PIN, Mật khẩu số...)" },
                { kryptonTextBox1_SoLuongKyTuMatKhau, "Nhập số lượng ký tự số (Từ 1 đến 150 ký tự)" }
            };

            foreach (var tip in tips)
            {
                if (tip.Key != null)
                    toolTip1.SetToolTip(tip.Key, tip.Value);
            }
        }

        private bool KiemTraHopLeSoLuongKyTu(out int soLuong)
        {
            soLuong = 0;
            string rawInput = kryptonTextBox1_SoLuongKyTuMatKhau.Text.Trim();

            if (string.IsNullOrWhiteSpace(rawInput))
            {
                MessageBox.Show(
                    "Vui lòng nhập số lượng ký tự số!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                kryptonTextBox1_SoLuongKyTuMatKhau.Focus();
                return false;
            }

            if (!int.TryParse(rawInput, out soLuong) || soLuong < 1 || soLuong > 150)
            {
                MessageBox.Show(
                    "Số lượng ký tự số không hợp lệ!\nVui lòng nhập số nguyên từ 1 đến 150.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                kryptonTextBox1_SoLuongKyTuMatKhau.Focus();
                kryptonTextBox1_SoLuongKyTuMatKhau.SelectAll();
                return false;
            }

            return true;
        }

        private void TaoBangNeuChuaCo()
        {
            string dir = Path.GetDirectoryName(_csdl1Path) ?? string.Empty;
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            using var cn = new SqliteConnection($"Data Source={_csdl1Path}");
            cn.Open();
            using var cmd = cn.CreateCommand();

            cmd.CommandText = $@"
                CREATE TABLE IF NOT EXISTS {TEN_BANG} (
                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Ten_DichVuSo TEXT,
                    SoLuong_KyTuSo TEXT,
                    ThoiGian TEXT
                );";
            cmd.ExecuteNonQuery();
        }

        private string TryGiaiMa(object value)
        {
            if (value == null || value == DBNull.Value) return string.Empty;
            string s = value.ToString()!.Trim();
            if (string.IsNullOrWhiteSpace(s)) return string.Empty;

            try
            {
                string decoded = Module_BaoMatAES.GiaiMa(s).Trim();
                return string.IsNullOrEmpty(decoded) ? s : decoded;
            }
            catch
            {
                return s;
            }
        }

        private void LoadDanhSachDonVi(int? selectID = null)
        {
            using var cn = new SqliteConnection($"Data Source={_csdl1Path}");
            cn.Open();
            using var cmd = cn.CreateCommand();

            cmd.CommandText = $"SELECT ID, Ten_DichVuSo, SoLuong_KyTuSo, ThoiGian FROM {TEN_BANG} ORDER BY ID ASC";

            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            // Thêm cột STT nếu chưa có
            if (!dt.Columns.Contains("STT"))
                dt.Columns.Add("STT", typeof(string));

            // Tạm thời gỡ DataSource để tăng tốc độ nạp/giải mã
            kryptonDataGridView1_DanhSach_DonVi.DataSource = null;

            int stt = 1;
            foreach (DataRow row in dt.Rows)
            {
                string tenDonVi = TryGiaiMa(row["Ten_DichVuSo"]);
                row["Ten_DichVuSo"] = tenDonVi;

                // Giải mã số lượng ký tự số do người dùng lưu (mặc định 6 ký tự số cho mã PIN/OTP nếu trống)
                string soLuongKyTu = TryGiaiMa(row["SoLuong_KyTuSo"]);
                row["SoLuong_KyTuSo"] = string.IsNullOrEmpty(soLuongKyTu) ? "06" : soLuongKyTu;

                string thoiGian = TryGiaiMa(row["ThoiGian"]);
                if (DateTime.TryParse(thoiGian, out DateTime dtParsed))
                {
                    row["ThoiGian"] = dtParsed.ToString("dd-MM-yyyy HH:mm:ss");
                }
                else
                {
                    row["ThoiGian"] = thoiGian;
                }

                row["STT"] = stt++.ToString();
            }

            // Gán lại DataSource sau khi đã giải mã toàn bộ bảng
            kryptonDataGridView1_DanhSach_DonVi.DataSource = dt;

            // Cập nhật số lượng lên Label
            CapNhatLabelTongCongDonVi(dt.Rows.Count);

            // Cấu hình giao diện Grid
            CauHinhGiaoDienGrid(selectID);
        }

        private void CauHinhGiaoDienGrid(int? selectID)
        {
            if (kryptonDataGridView1_DanhSach_DonVi.Columns.Count == 0) return;

            // ===== IN ĐẬM + CĂN GIỮA TIÊU ĐỀ =====
            var headerStyle = kryptonDataGridView1_DanhSach_DonVi.ColumnHeadersDefaultCellStyle;
            headerStyle.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 10f, FontStyle.Bold);
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // ===== Fill và chia tỷ lệ các cột =====
            kryptonDataGridView1_DanhSach_DonVi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            kryptonDataGridView1_DanhSach_DonVi.DefaultCellStyle.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 9f);

            if (kryptonDataGridView1_DanhSach_DonVi.Columns.Contains("STT"))
            {
                kryptonDataGridView1_DanhSach_DonVi.Columns["STT"].FillWeight = 15;
                kryptonDataGridView1_DanhSach_DonVi.Columns["STT"].HeaderText = "STT";
                kryptonDataGridView1_DanhSach_DonVi.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                kryptonDataGridView1_DanhSach_DonVi.Columns["STT"].DisplayIndex = 0;
            }

            if (kryptonDataGridView1_DanhSach_DonVi.Columns.Contains("Ten_DichVuSo"))
            {
                kryptonDataGridView1_DanhSach_DonVi.Columns["Ten_DichVuSo"].FillWeight = 45;
                kryptonDataGridView1_DanhSach_DonVi.Columns["Ten_DichVuSo"].HeaderText = "Tên dịch vụ số";
                kryptonDataGridView1_DanhSach_DonVi.Columns["Ten_DichVuSo"].DisplayIndex = 1;
            }

            if (kryptonDataGridView1_DanhSach_DonVi.Columns.Contains("SoLuong_KyTuSo"))
            {
                kryptonDataGridView1_DanhSach_DonVi.Columns["SoLuong_KyTuSo"].FillWeight = 20;
                kryptonDataGridView1_DanhSach_DonVi.Columns["SoLuong_KyTuSo"].HeaderText = "Số lượng ký tự số";
                kryptonDataGridView1_DanhSach_DonVi.Columns["SoLuong_KyTuSo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                kryptonDataGridView1_DanhSach_DonVi.Columns["SoLuong_KyTuSo"].DisplayIndex = 2;
            }

            if (kryptonDataGridView1_DanhSach_DonVi.Columns.Contains("ThoiGian"))
            {
                kryptonDataGridView1_DanhSach_DonVi.Columns["ThoiGian"].FillWeight = 20;
                kryptonDataGridView1_DanhSach_DonVi.Columns["ThoiGian"].HeaderText = "Thời gian tạo";
                kryptonDataGridView1_DanhSach_DonVi.Columns["ThoiGian"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                kryptonDataGridView1_DanhSach_DonVi.Columns["ThoiGian"].DisplayIndex = 3;
            }

            // ===== Ẩn ID =====
            if (kryptonDataGridView1_DanhSach_DonVi.Columns.Contains("ID"))
                kryptonDataGridView1_DanhSach_DonVi.Columns["ID"].Visible = false;

            kryptonDataGridView1_DanhSach_DonVi.AllowUserToAddRows = false;
            kryptonDataGridView1_DanhSach_DonVi.ReadOnly = true;
            kryptonDataGridView1_DanhSach_DonVi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // ===== Chọn dòng =====
            kryptonDataGridView1_DanhSach_DonVi.ClearSelection();
            if (selectID.HasValue)
            {
                foreach (DataGridViewRow row in kryptonDataGridView1_DanhSach_DonVi.Rows)
                {
                    if (row.Cells["ID"].Value != null && Convert.ToInt32(row.Cells["ID"].Value) == selectID.Value)
                    {
                        row.Selected = true;
                        kryptonDataGridView1_DanhSach_DonVi.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
            else if (kryptonDataGridView1_DanhSach_DonVi.Rows.Count > 0)
            {
                int last = kryptonDataGridView1_DanhSach_DonVi.Rows.Count - 1;
                kryptonDataGridView1_DanhSach_DonVi.Rows[last].Selected = true;
                kryptonDataGridView1_DanhSach_DonVi.FirstDisplayedScrollingRowIndex = last;
            }
        }

        private void kryptonDataGridView1_DanhSach_DonVi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = kryptonDataGridView1_DanhSach_DonVi.Rows[e.RowIndex];
            _selectedID = Convert.ToInt32(row.Cells["ID"].Value);

            string tenDonVi = row.Cells["Ten_DichVuSo"].Value?.ToString() ?? "";
            textBox_TenDichVu.Text = tenDonVi.Trim();

            // Đưa giá trị Số lượng ký tự số từ bảng lên ô nhập liệu
            string soLuongKyTu = row.Cells["SoLuong_KyTuSo"].Value?.ToString() ?? "";
            kryptonTextBox1_SoLuongKyTuMatKhau.Text = soLuongKyTu.Trim();

            textBox_TenDichVu.Focus();
            textBox_TenDichVu.SelectAll();
            kryptonButton1_Sua.Text = "Lưu";
            isEditing = true;
            this.AcceptButton = kryptonButton1_Sua; // ✅ Enter = Lưu
        }

        private void ResetInput()
        {
            _selectedID = -1;
            textBox_TenDichVu.Clear();
            kryptonTextBox1_SoLuongKyTuMatKhau.Text = "06"; // Mặc định gợi ý 6 ký tự số
            kryptonButton1_Sua.Text = "Sửa";
            isEditing = false;
            this.AcceptButton = kryptonButton1_Them; // ✅ Enter = Thêm
        }

        private void kryptonButton1_Them_Click(object sender, EventArgs e)
        {
            string tenDonVi = textBox_TenDichVu.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenDonVi))
            {
                MessageBox.Show(
                    "Chưa nhập tên dịch vụ số để lưu vào cơ sở dữ liệu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                textBox_TenDichVu.Focus();
                return;
            }

            // Kiểm tra tính hợp lệ của Số lượng ký tự nhập vào (1 - 150)
            if (!KiemTraHopLeSoLuongKyTu(out int soLuongKyTu)) return;

            using var cn = new SqliteConnection($"Data Source={_csdl1Path}");
            cn.Open();

            // Kiểm tra trùng lặp tên dịch vụ số
            using var check = cn.CreateCommand();
            check.CommandText = $"SELECT ID, Ten_DichVuSo, ThoiGian FROM {TEN_BANG}";
            using var reader = check.ExecuteReader();
            while (reader.Read())
            {
                string existingTen = TryGiaiMa(reader.GetString(1));
                if (string.Equals(existingTen, tenDonVi, StringComparison.OrdinalIgnoreCase))
                {
                    int existingID = reader.GetInt32(0);
                    string tg = TryGiaiMa(reader.GetString(2));
                    MessageBox.Show(
                        $"Dịch vụ số '{tenDonVi}' (ID {existingID}) đã được tạo ngày {tg}.\nBạn không thể thêm trùng tên, nhưng có thể sửa tên!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }
            reader.Close();

            // Thêm mới và MÃ HÓA toàn bộ giá trị thực tế trước khi lưu vào CSDL
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $"INSERT INTO {TEN_BANG} (Ten_DichVuSo, SoLuong_KyTuSo, ThoiGian) VALUES (@ten, @soluong, @time)";
            cmd.Parameters.AddWithValue("@ten", Module_BaoMatAES.MaHoa(tenDonVi));
            cmd.Parameters.AddWithValue("@soluong", Module_BaoMatAES.MaHoa(soLuongKyTu.ToString("D2"))); // Định dạng số (VD: 06, 08, 12...)
            cmd.Parameters.AddWithValue("@time", Module_BaoMatAES.MaHoa(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
            cmd.ExecuteNonQuery();

            // Load lại dữ liệu và chọn dòng cuối
            LoadDanhSachDonVi();
            ResetInput();
        }

        private void kryptonButton1_Sua_Click(object sender, EventArgs e)
        {
            if (!isEditing || _selectedID < 0)
            {
                MessageBox.Show("Bạn chưa chọn dịch vụ số để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenDonViMoi = textBox_TenDichVu.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenDonViMoi))
            {
                MessageBox.Show("Chưa nhập tên dịch vụ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra tính hợp lệ của Số lượng ký tự nhập vào (1 - 150)
            if (!KiemTraHopLeSoLuongKyTu(out int soLuongKyTuMoi)) return;

            using var cn = new SqliteConnection($"Data Source={_csdl1Path}");
            cn.Open();

            // Kiểm tra trùng tên với bản ghi khác
            using var check = cn.CreateCommand();
            check.CommandText = $"SELECT ID, Ten_DichVuSo FROM {TEN_BANG} WHERE ID <> @id";
            check.Parameters.AddWithValue("@id", _selectedID);
            using var reader = check.ExecuteReader();
            while (reader.Read())
            {
                string existingTen = TryGiaiMa(reader.GetString(1));
                if (string.Equals(existingTen, tenDonViMoi, StringComparison.OrdinalIgnoreCase))
                {
                    int existingID = reader.GetInt32(0);
                    MessageBox.Show(
                        $"Dịch vụ số '{tenDonViMoi}' (ID {existingID}) đã tồn tại.\nBạn không thể lưu trùng tên!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }
            reader.Close();

            // Cập nhật thông tin kèm MÃ HÓA
            using var cmd = cn.CreateCommand();
            cmd.CommandText = $"UPDATE {TEN_BANG} SET Ten_DichVuSo=@ten, SoLuong_KyTuSo=@soluong, ThoiGian=@time WHERE ID=@id";
            cmd.Parameters.AddWithValue("@ten", Module_BaoMatAES.MaHoa(tenDonViMoi));
            cmd.Parameters.AddWithValue("@soluong", Module_BaoMatAES.MaHoa(soLuongKyTuMoi.ToString("D2")));
            cmd.Parameters.AddWithValue("@time", Module_BaoMatAES.MaHoa(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
            cmd.Parameters.AddWithValue("@id", _selectedID);
            cmd.ExecuteNonQuery();

            // Load lại dữ liệu và reset input
            LoadDanhSachDonVi(_selectedID);
            ResetInput();
        }

        private void kryptonButton1_Xoa_Click(object sender, EventArgs e)
        {
            if (!isEditing || _selectedID < 0)
            {
                MessageBox.Show("Bạn chưa chọn dịch vụ số để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var cn = new SqliteConnection($"Data Source={_csdl1Path}");
            cn.Open();
            using var cmd = cn.CreateCommand();

            cmd.CommandText = $"DELETE FROM {TEN_BANG} WHERE ID=@id";
            cmd.Parameters.AddWithValue("@id", _selectedID);
            cmd.ExecuteNonQuery();

            LoadDanhSachDonVi();
            ResetInput();
        }

        private void CapNhatLabelTongCongDonVi(int soLuong)
        {
            label_tongCongDonVi.Text = $"Tổng cộng: {soLuong} dịch vụ số";
        }

    }
}