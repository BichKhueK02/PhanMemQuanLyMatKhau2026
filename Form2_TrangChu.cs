using Krypton.Toolkit;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Policy;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public partial class Form2_TrangChu : Form
    {
        private bool _isUpdatingSelection = false;
        // 🟢 HẰNG SỐ VĂN BẢN GỢI Ý (PLACEHOLDER)
        private const string PLACEHOLDER_KEY = "Hãy nhập một key bí mật để tạo mật khẩu....";
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        public Form2_TrangChu()
        {
            InitializeComponent();
            if (kryptonButton_TaoMatKhau != null) kryptonButton_TaoMatKhau.DialogResult = DialogResult.None;

            // Đăng ký các sự kiện tương tác giao diện
            kryptonDataGridView1.SelectionChanged += kryptonDataGridView1_SelectionChanged;

            if (comboBox1_ChonTaiKhoan != null)
            {
                comboBox1_ChonTaiKhoan.SelectedIndexChanged += comboBox1_ChonTaiKhoan_SelectedIndexChanged;
            }

            toolStripProgressBar1.AutoSize = false;
            toolStripProgressBar1.Size = new System.Drawing.Size(150, 15);
            // 🟢 Đăng ký sự kiện rê chuột hiển thị ToolTip
            kryptonDataGridView1.CellMouseEnter += kryptonDataGridView1_CellMouseEnter;
            kryptonDataGridView1.CellMouseLeave += kryptonDataGridView1_CellMouseLeave;
            // 🟢 ĐĂNG KÝ SỰ KIỆN VẼ ICON VÀO CỘT MẬT KHẨU
            kryptonDataGridView1.CellPainting += kryptonDataGridView1_CellPainting;
        }
        private void Form2_TrangChu_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.AcceptButton = kryptonButton_TaoMatKhau;
            ThietLapGioiHanTextBox(kryptonTextBox_NhapKeyBiMat, 250);
            // 🟢 ĐĂNG KÝ SỰ KIỆN ENTER / LEAVE ĐỂ XỬ LÝ CHUỖI GỢI Ý MỜ
            if (kryptonTextBox_NhapKeyBiMat != null)
            {
                kryptonTextBox_NhapKeyBiMat.Enter += KryptonTextBox_NhapKeyBiMat_Enter;
                kryptonTextBox_NhapKeyBiMat.Leave += KryptonTextBox_NhapKeyBiMat_Leave;

                // Khởi tạo trạng thái Placeholder ban đầu
                DatPlaceholderKeyBiMat();
            }
            XoaToanBoDuLieuBangTaiKhoanGoiY();
            KiemTraVaTaoBang();
            DinhDangDataGridView();
            DinhDangGroupBox3();
            LoadDataTaiKhoanGoiY();
            CapNhatStatusLabelSoLuong();
            NapDanhSachDichVuVaoComboBox();
            label2_ThongBaoLoi.Visible = false;
            InitToolTips();
            kryptonDataGridView1.ShowCellToolTips = true;
            // Chuyển focus ra ngoài để không làm mất Placeholder ngay khi mở Form
            this.ActiveControl = null;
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
        // ===== NHẬP LIỆU & TẠO MẬT KHẨU =====
        { kryptonButton_TaoMatKhau, "Tiến hành sinh mật khẩu tự động cho tất cả các dịch vụ" },
        { kryptonButton1_LamMoi, "Làm sạch bộ đệm tạm và nạp lại toàn bộ dữ liệu từ CSDL" }
    };

            foreach (var tip in tips)
            {
                if (tip.Key != null) // An toàn khi control bị ẩn / đổi tên
                    toolTip1.SetToolTip(tip.Key, tip.Value);
            }
        }
        private void DatPlaceholderKeyBiMat()
        {
            if (kryptonTextBox_NhapKeyBiMat == null) return;

            kryptonTextBox_NhapKeyBiMat.Text = PLACEHOLDER_KEY;
            kryptonTextBox_NhapKeyBiMat.StateCommon.Content.Color1 = Color.Gray; // Màu xám mờ
            kryptonTextBox_NhapKeyBiMat.StateCommon.Content.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic); // In nghiêng
        }
        private void kryptonDataGridView1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            // Bỏ qua nếu rê chuột vào phần Tiêu đề cột (Header) hoặc vùng trống
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                DataGridViewRow row = kryptonDataGridView1.Rows[e.RowIndex];

                // Lấy toàn bộ thông tin chi tiết của dòng đang trỏ chuột
                string dichVu = row.Cells["Ten_DichVu"]?.Value?.ToString() ?? "N/A";
                string taiKhoan = row.Cells["Ten_TaiKhoanTao"]?.Value?.ToString() ?? "N/A";
                string doDai = row.Cells["DoDai_MatKhau"]?.Value?.ToString() ?? "0";
                string sucManh = row.Cells["SucManh_MatKhau"]?.Value?.ToString() ?? "N/A";
                string mayTinh = row.Cells["MayTinh_Tao"]?.Value?.ToString() ?? "N/A";
                string ipMay = row.Cells["IP_MayTinhTao"]?.Value?.ToString() ?? "N/A";
                string ngayTao = row.Cells["Ngay_Tao"]?.Value?.ToString() ?? "N/A";
                string ghiChu = row.Cells["GhiChu"]?.Value?.ToString() ?? "Không có";

                // 🟢 TỰ ĐỘNG XÁC ĐỊNH CÔNG NGHỆ MÃ HÓA/THUẬT TOÁN SỬ DỤNG
                string congNgheMaHoa;
                if (string.Equals(ghiChu, "Khóa ngẫu nhiên", StringComparison.OrdinalIgnoreCase))
                {
                    congNgheMaHoa = "Random PRNG (CSPRNG)";
                }
                else if (string.Equals(ghiChu, "Mật khẩu số", StringComparison.OrdinalIgnoreCase))
                {
                    congNgheMaHoa = "HMAC SHA-256 (Numeric Digest)";
                }
                else
                {
                    // Chế độ tạo khóa một chiều tiêu chuẩn
                    congNgheMaHoa = "PBKDF2 / SHA-256 + AES-256";
                }

                // Soạn chuỗi thông tin trình bày nhiều dòng thoáng mắt
                string info = $"• Người tạo           : {taiKhoan}\n" +
                              $"• Độ dài / Độ mạnh   : {doDai} ký tự ({sucManh})\n" +
                              $"• Công nghệ sinh khóa: {congNgheMaHoa}\n" +
                              $"• Máy khởi tạo       : {mayTinh} ({ipMay})\n" +
                              $"• Thời gian tạo       : {ngayTao}\n" +
                              $"• Ghi chú             : {ghiChu}";

                // Cấu hình giao diện khung ToolTip
                toolTip1.ToolTipTitle = $"📌 Thông tin: {dichVu.ToUpper()}";
                toolTip1.ToolTipIcon = ToolTipIcon.Info; // Hiện Icon chữ (i) xanh
                toolTip1.IsBalloon = true;               // Khung dạng bóng thoại bo tròn hiện đại

                // Tính toán vị trí hiển thị ngay cạnh con trỏ chuột
                Point mousePos = kryptonDataGridView1.PointToClient(Cursor.Position);
                toolTip1.Show(info, kryptonDataGridView1, mousePos.X + 15, mousePos.Y + 15, 4000); // Tự ẩn sau 4 giây
            }
        }
        private void kryptonDataGridView1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            // Tắt ngay ToolTip khi rê chuột ra khỏi ô để giao diện sạch sẻ
            if (toolTip1 != null)
            {
                toolTip1.Hide(kryptonDataGridView1);
            }
        }
        private void kryptonDataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // 1. VALIDATE CƠ BẢN
            if (sender is not DataGridView dgv) return;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = dgv.Columns[e.ColumnIndex].Name;

            // 2. CHỈ CAN THIỆP VÀO CỘT "MatKhau_GoiY" HOẶC "DichVu" 
            // LƯU Ý: Đổi "DichVu" thành đúng thuộc tính (Name) của cột trong phần Edit Columns
            if (columnName != "MatKhau_GoiY" && columnName != "Ten_DichVu") return;

            // =====================================================
            // 3. VẼ NỀN (KHÔNG VẼ BORDER) - KẾ THỪA TỪ FORM 6
            // =====================================================
            e.Paint(
                e.CellBounds,
                DataGridViewPaintParts.Background |
                DataGridViewPaintParts.SelectionBackground |
                DataGridViewPaintParts.Focus);

            // 4. LẤY DỮ LIỆU
            string textToDraw = e.Value?.ToString() ?? "";
            Image iconToDraw = null;

            // 5. CHỌN ICON TÙY THEO CỘT
            // 5. CHỌN ICON TÙY THEO CỘT
            if (columnName == "MatKhau_GoiY")
            {
                string ghiChu = dgv.Rows[e.RowIndex].Cells["GhiChu"]?.Value?.ToString() ?? "";
                iconToDraw = string.Equals(ghiChu, "Mật khẩu số", StringComparison.OrdinalIgnoreCase)
                                    ? Properties.Resources.change_password
                                    : Properties.Resources.key;
            }
            else if (columnName == "Ten_DichVu") // QUAN TRỌNG: Sửa chỗ này từ "DichVu" thành "Ten_DichVu"
            {
                iconToDraw = Properties.Resources.script_go;
            }

            if (iconToDraw != null)
            {
                // =====================================================
                // 6. THÔNG SỐ RENDER 
                // =====================================================
                const int iconSize = 16;
                const int paddingLeft = 6;
                const int paddingText = 6;

                int iconX = e.CellBounds.X + paddingLeft;
                int iconY = e.CellBounds.Y + ((e.CellBounds.Height - iconSize) / 2);

                // Vẽ Icon
                try
                {
                    e.Graphics.DrawImage(iconToDraw, iconX, iconY, iconSize, iconSize);
                }
                catch { return; }

                // =====================================================
                // 7. VẼ TEXT (Bảo vệ đồ họa)
                // =====================================================
                if (!string.IsNullOrWhiteSpace(textToDraw))
                {
                    int textX = iconX + iconSize + paddingText;

                    Rectangle textBounds = new Rectangle(
                        textX,
                        e.CellBounds.Y,
                        e.CellBounds.Right - textX,
                        e.CellBounds.Height);

                    Color textColor = (e.State & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected
                        ? e.CellStyle.SelectionForeColor
                        : e.CellStyle.ForeColor;

                    TextFormatFlags flags = TextFormatFlags.Left |
                                            TextFormatFlags.VerticalCenter |
                                            TextFormatFlags.EndEllipsis |
                                            TextFormatFlags.NoPadding |
                                            TextFormatFlags.PreserveGraphicsClipping |
                                            TextFormatFlags.NoPrefix;

                    TextRenderer.DrawText(
                        e.Graphics,
                        textToDraw,
                        e.CellStyle.Font,
                        textBounds,
                        textColor,
                        flags);
                }

                // 8. BÁO ĐÃ HANDLE XONG
                e.Handled = true;
            }
        }
        private void XoaPlaceholderKeyBiMat()
        {
            if (kryptonTextBox_NhapKeyBiMat == null) return;

            kryptonTextBox_NhapKeyBiMat.Text = string.Empty;
            kryptonTextBox_NhapKeyBiMat.StateCommon.Content.Color1 = Color.Black; // Chữ màu đen bình thường
            kryptonTextBox_NhapKeyBiMat.StateCommon.Content.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular); // Font chuẩn
        }
        private void KryptonTextBox_NhapKeyBiMat_Enter(object? sender, EventArgs e)
        {
            // Khi người dùng đưa con trỏ vào ô -> Xóa chuỗi gợi ý nếu nó đang hiển thị
            if (kryptonTextBox_NhapKeyBiMat != null && kryptonTextBox_NhapKeyBiMat.Text == PLACEHOLDER_KEY)
            {
                XoaPlaceholderKeyBiMat();
            }
        }
        private void KryptonTextBox_NhapKeyBiMat_Leave(object? sender, EventArgs e)
        {
            // Khi đưa con trỏ ra ngoài -> Gán lại chuỗi gợi ý khi và chỉ khi ô bị trống
            if (kryptonTextBox_NhapKeyBiMat != null && string.IsNullOrWhiteSpace(kryptonTextBox_NhapKeyBiMat.Text))
            {
                DatPlaceholderKeyBiMat();
            }
        }
        private void DinhDangGroupBox3()
        {
            if (groupBox3 == null) return;
            groupBox3.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point);
            groupBox3.ForeColor = Color.Red;
        }
        private void comboBox1_ChonTaiKhoan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingSelection) return;

            string tenDichVuChon = comboBox1_ChonTaiKhoan.Text.Trim();
            if (string.IsNullOrEmpty(tenDichVuChon)) return;

            _isUpdatingSelection = true;
            try
            {
                if (label2_TenTaiKhoan != null)
                {
                    label2_TenTaiKhoan.Text = tenDichVuChon;
                }

                if (kryptonDataGridView1 != null && kryptonDataGridView1.DataSource is DataTable dt)
                {
                    if (string.Equals(tenDichVuChon, "Tất cả", StringComparison.OrdinalIgnoreCase))
                    {
                        dt.DefaultView.RowFilter = "";
                    }
                    else
                    {
                        string filterVal = tenDichVuChon.Replace("'", "''");
                        dt.DefaultView.RowFilter = $"Ten_DichVu = '{filterVal}'";
                    }

                    if (kryptonDataGridView1.Rows.Count > 0)
                    {
                        kryptonDataGridView1.Rows[0].Selected = true;
                        string matKhau = kryptonDataGridView1.Rows[0].Cells["MatKhau_GoiY"]?.Value?.ToString() ?? "";

                        if (kryptonTextBox1_MatKhau != null)
                        {
                            kryptonTextBox1_MatKhau.Text = matKhau;
                        }
                    }
                    else
                    {
                        if (kryptonTextBox1_MatKhau != null)
                        {
                            kryptonTextBox1_MatKhau.Clear();
                        }
                    }

                    CapNhatStatusLabelSoLuong();
                }
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }
        private void NapDanhSachDichVuVaoComboBox()
        {
            if (comboBox1_ChonTaiKhoan == null) return;

            string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
            if (!File.Exists(dbPath)) return;

            try
            {
                _isUpdatingSelection = true;
                comboBox1_ChonTaiKhoan.Items.Clear();
                comboBox1_ChonTaiKhoan.Items.Add("Tất cả");

                using (var conn = new SqliteConnection($"Data Source={dbPath};"))
                {
                    conn.Open();
                    string sql = "SELECT Ten_DichVu FROM DanhSach_TenDichVu;";

                    using (var cmd = new SqliteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dbTenDichVu = Module_BaoMatAES.GiaiMa(reader["Ten_DichVu"]?.ToString() ?? "");

                            if (!string.IsNullOrWhiteSpace(dbTenDichVu) && !comboBox1_ChonTaiKhoan.Items.Contains(dbTenDichVu))
                            {
                                comboBox1_ChonTaiKhoan.Items.Add(dbTenDichVu);
                            }
                        }
                    }
                }

                if (comboBox1_ChonTaiKhoan.Items.Count > 0)
                {
                    comboBox1_ChonTaiKhoan.SelectedIndex = 0;
                }
            }
            catch { }
            finally
            {
                _isUpdatingSelection = false;
            }
        }
        private void CapNhatStatusLabelSoLuong()
        {
            if (toolStripStatusLabel1_SoLuongTaiKhoan == null || toolStripStatusLabel1_SoLuongTaiKhoan.IsDisposed)
                return;

            int soLuong = 0;

            if (kryptonDataGridView1 != null && !kryptonDataGridView1.IsDisposed)
            {
                soLuong = kryptonDataGridView1.AllowUserToAddRows
                    ? Math.Max(0, kryptonDataGridView1.Rows.Count - 1)
                    : kryptonDataGridView1.Rows.Count;
            }

            string noiDungMoi;

            if (soLuong == 0)
            {
                noiDungMoi =
                    $"{Module_PhienBan.TEN_PHAN_MEM} | " +
                    $"Phát triển bởi: {Module_PhienBan.NGUOI_PHAT_TRIEN} | " +
                    $"Phiên bản: {Module_PhienBan.PHIEN_BAN} | " +
                    $"Cập nhật lần cuối: {Module_PhienBan.NGAY_CAP_NHAT}";
            }
            else
            {
                string cheDo = Module_PhienBan.LayCheDoPhanMemTuCSDL();
                noiDungMoi = $"Tổng cộng: {soLuong:N0} dịch vụ                                    Chế độ: {cheDo}";
            }

            if (!string.Equals(toolStripStatusLabel1_SoLuongTaiKhoan.Text, noiDungMoi, StringComparison.Ordinal))
            {
                toolStripStatusLabel1_SoLuongTaiKhoan.Text = noiDungMoi;
            }

            if (!toolStripStatusLabel1_SoLuongTaiKhoan.Visible)
            {
                toolStripStatusLabel1_SoLuongTaiKhoan.Visible = true;
            }
        }
        public void ThietLapGioiHanTextBox(KryptonTextBox txtBox, int gioiHanToiDa)
        {
            if (txtBox == null) return;

            txtBox.MaxLength = gioiHanToiDa;
            txtBox.KeyDown -= XuLySuKienDan_KeyDown;
            txtBox.KeyDown += XuLySuKienDan_KeyDown;
        }
        private void XuLySuKienDan_KeyDown(object sender, KeyEventArgs e)
        {
            if (sender is KryptonTextBox txtBox && e.Control && e.KeyCode == Keys.V)
            {
                if (Clipboard.ContainsText())
                {
                    string vanBanDan = Clipboard.GetText();
                    int chieuDaiHienTai = txtBox.Text.Length;
                    int chieuDaiBoiDen = txtBox.SelectionLength;
                    int tongChieuDaiDuKien = (chieuDaiHienTai - chieuDaiBoiDen) + vanBanDan.Length;

                    if (tongChieuDaiDuKien > txtBox.MaxLength)
                    {
                        e.SuppressKeyPress = true;
                        e.Handled = true;

                        int soKyTuChoPhep = txtBox.MaxLength - (chieuDaiHienTai - chieuDaiBoiDen);
                        if (soKyTuChoPhep > 0)
                        {
                            txtBox.SelectedText = vanBanDan.Substring(0, soKyTuChoPhep);
                        }

                        MessageBox.Show($"Nội dung dán quá dài! Hệ thống chỉ cho phép tối đa {txtBox.MaxLength} ký tự. Phần bị thừa đã tự động được cắt bỏ.",
                                        "Cảnh báo giới hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }
        private void DinhDangDataGridView()
        {
            if (kryptonDataGridView1 == null) return;

            typeof(DataGridView).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(kryptonDataGridView1, true, null);

            kryptonDataGridView1.ReadOnly = true;
            kryptonDataGridView1.AllowUserToAddRows = false;
            kryptonDataGridView1.AllowUserToDeleteRows = false;
            kryptonDataGridView1.AllowUserToResizeRows = false;
            kryptonDataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            kryptonDataGridView1.MultiSelect = false;
            kryptonDataGridView1.RowHeadersVisible = false;
            kryptonDataGridView1.BorderStyle = BorderStyle.None;
            kryptonDataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            kryptonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            kryptonDataGridView1.ColumnHeadersHeight = 40;
            kryptonDataGridView1.RowTemplate.Height = 30;

            Font headerFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Font cellFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            kryptonDataGridView1.Font = cellFont;

            kryptonDataGridView1.StateCommon.HeaderColumn.Content.Font = headerFont;
            kryptonDataGridView1.StateCommon.HeaderColumn.Content.Color1 = Color.FromArgb(30, 41, 59);
            kryptonDataGridView1.StateCommon.HeaderColumn.Content.TextH = PaletteRelativeAlign.Center;

            kryptonDataGridView1.StateCommon.DataCell.Content.Font = cellFont;
            kryptonDataGridView1.StateCommon.DataCell.Content.Color1 = Color.FromArgb(51, 65, 85);
            kryptonDataGridView1.StateCommon.DataCell.Content.TextV = PaletteRelativeAlign.Center;

            kryptonDataGridView1.ColumnHeadersDefaultCellStyle.Font = headerFont;
            kryptonDataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            kryptonDataGridView1.DefaultCellStyle.Font = cellFont;

            kryptonDataGridView1.StateCommon.DataCell.Border.Color1 = Color.FromArgb(224, 224, 224);
            kryptonDataGridView1.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            kryptonDataGridView1.StateCommon.DataCell.Border.Width = 1;

            kryptonDataGridView1.StateSelected.DataCell.Back.Color1 = Color.FromArgb(219, 234, 254);
            kryptonDataGridView1.StateSelected.DataCell.Content.Color1 = Color.FromArgb(30, 58, 138);

            kryptonDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CauHinhChiTietCacCot();
        }
        private void CauHinhChiTietCacCot()
        {
            if (kryptonDataGridView1 == null || kryptonDataGridView1.Columns.Count == 0) return;

            kryptonDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (kryptonDataGridView1.Columns.Contains("Ten_KeyBiMat"))
            {
                kryptonDataGridView1.Columns["Ten_KeyBiMat"].Visible = false;
            }

            var colConfigs = new Dictionary<string, (float Weight, DataGridViewContentAlignment Align)>
    {
        { "ID",              (3f,  DataGridViewContentAlignment.MiddleCenter) },
        { "Ten_TaiKhoanTao", (10f, DataGridViewContentAlignment.MiddleCenter) },
        { "Ten_DichVu",      (9f,  DataGridViewContentAlignment.MiddleLeft) },
        { "MatKhau_GoiY",    (35f, DataGridViewContentAlignment.MiddleLeft) },
        { "DoDai_MatKhau",   (4f,  DataGridViewContentAlignment.MiddleCenter) },
        { "SucManh_MatKhau", (6f,  DataGridViewContentAlignment.MiddleCenter) },
        { "MayTinh_Tao",     (6f,  DataGridViewContentAlignment.MiddleCenter) },
        { "IP_MayTinhTao",   (7f,  DataGridViewContentAlignment.MiddleCenter) },
        { "Ngay_Tao",        (11f, DataGridViewContentAlignment.MiddleCenter) },
        { "GhiChu",          (9f,  DataGridViewContentAlignment.MiddleLeft) }
    };

            foreach (var cfg in colConfigs)
            {
                if (kryptonDataGridView1.Columns.Contains(cfg.Key))
                {
                    var col = kryptonDataGridView1.Columns[cfg.Key];

                    col.MinimumWidth = 2;
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    col.FillWeight = cfg.Value.Weight;
                    col.DefaultCellStyle.Alignment = cfg.Value.Align;
                    // 🟢 THÊM LỆNH NÀY: Dành ra 24 pixel bên trái cột Mật khẩu và cột Dịch vụ để chứa Icon
                    if (cfg.Key == "MatKhau_GoiY" || cfg.Key == "Ten_DichVu") // Bổ sung thêm || cfg.Key == "Ten_DichVu"
                    {
                        col.DefaultCellStyle.Padding = new Padding(24, 0, 0, 0);
                    }
                }
            }
        }
        public void LoadDataTaiKhoanGoiY()
        {
            string dbPath = Module_DanDuongGPS.DuongDanCSDL1;

            if (!File.Exists(dbPath)) return;

            string connectionString = $"Data Source={dbPath};";

            try
            {
                using (SqliteConnection conn = new SqliteConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"SELECT 
                                    ID,
                                    Ten_TaiKhoanTao,
                                    Ten_KeyBiMat,
                                    Ten_DichVu,
                                    MatKhau_GoiY,
                                    ""DoDai_ MatKhau"" AS DoDai_MatKhau,
                                    ""SucManh_ MatKhau"" AS SucManh_MatKhau,
                                    MayTinh_Tao,
                                    IP_MayTinhTao,
                                    Ngay_Tao,
                                    GhiChu
                                  FROM TaiKhoan_GoiY";

                    using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dtRaw = new DataTable();
                        dtRaw.Load(reader);

                        DataTable dtDisplay = dtRaw.Clone();

                        dtDisplay.Columns["Ten_KeyBiMat"].DataType = typeof(string);
                        dtDisplay.Columns["MatKhau_GoiY"].DataType = typeof(string);
                        dtDisplay.Columns["GhiChu"].DataType = typeof(string);

                        foreach (DataRow row in dtRaw.Rows)
                        {
                            DataRow newRow = dtDisplay.NewRow();
                            newRow.ItemArray = row.ItemArray;

                            string keyBiMat = row["Ten_KeyBiMat"]?.ToString() ?? string.Empty;
                            string matKhau = row["MatKhau_GoiY"]?.ToString() ?? string.Empty;
                            string ghiChu = row["GhiChu"]?.ToString() ?? string.Empty;

                            newRow["Ten_KeyBiMat"] = Module_BaoMatAES.GiaiMa(keyBiMat);
                            newRow["MatKhau_GoiY"] = Module_BaoMatAES.GiaiMa(matKhau);
                            newRow["GhiChu"] = string.IsNullOrEmpty(ghiChu) ? string.Empty : Module_BaoMatAES.GiaiMa(ghiChu);

                            dtDisplay.Rows.Add(newRow);
                        }

                        kryptonDataGridView1.DataSource = dtDisplay;
                        DatTenTieuDeCot();
                        CauHinhChiTietCacCot();
                        CapNhatStatusLabelSoLuong();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu từ CSDL: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DatTenTieuDeCot()
        {
            if (kryptonDataGridView1.Columns.Count == 0) return;

            if (kryptonDataGridView1.Columns["ID"] != null) kryptonDataGridView1.Columns["ID"].HeaderText = "STT";
            if (kryptonDataGridView1.Columns["Ten_TaiKhoanTao"] != null) kryptonDataGridView1.Columns["Ten_TaiKhoanTao"].HeaderText = "Tài khoản tạo";
            if (kryptonDataGridView1.Columns["Ten_KeyBiMat"] != null) kryptonDataGridView1.Columns["Ten_KeyBiMat"].HeaderText = "Key bí mật";
            if (kryptonDataGridView1.Columns["Ten_DichVu"] != null) kryptonDataGridView1.Columns["Ten_DichVu"].HeaderText = "Dịch vụ";
            if (kryptonDataGridView1.Columns["MatKhau_GoiY"] != null) kryptonDataGridView1.Columns["MatKhau_GoiY"].HeaderText = "Mật khẩu gợi ý";
            if (kryptonDataGridView1.Columns["DoDai_MatKhau"] != null) kryptonDataGridView1.Columns["DoDai_MatKhau"].HeaderText = "Độ dài";
            if (kryptonDataGridView1.Columns["SucManh_MatKhau"] != null) kryptonDataGridView1.Columns["SucManh_MatKhau"].HeaderText = "Độ mạnh";
            if (kryptonDataGridView1.Columns["MayTinh_Tao"] != null) kryptonDataGridView1.Columns["MayTinh_Tao"].HeaderText = "Máy tính";
            if (kryptonDataGridView1.Columns["IP_MayTinhTao"] != null) kryptonDataGridView1.Columns["IP_MayTinhTao"].HeaderText = "IP Máy tính";
            if (kryptonDataGridView1.Columns["Ngay_Tao"] != null) kryptonDataGridView1.Columns["Ngay_Tao"].HeaderText = "Ngày tạo";
            if (kryptonDataGridView1.Columns["GhiChu"] != null) kryptonDataGridView1.Columns["GhiChu"].HeaderText = "Ghi chú";
        }
        private void KiemTraVaTaoBang()
        {
            try
            {
                string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
                string dirPath = Path.GetDirectoryName(dbPath) ?? string.Empty;
                if (!string.IsNullOrEmpty(dirPath) && !Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }

                using (SqliteConnection conn = new SqliteConnection($"Data Source={dbPath};"))
                {
                    conn.Open();
                    string createTableSql = @"
                CREATE TABLE IF NOT EXISTS ""TaiKhoan_GoiY"" (
                    ""ID""              INTEGER,
                    ""Ten_TaiKhoanTao"" TEXT,
                    ""Ten_KeyBiMat""    TEXT,
                    ""Ten_DichVu""      TEXT,
                    ""MatKhau_GoiY""    TEXT,
                    ""DoDai_ MatKhau""  INTEGER,
                    ""SucManh_ MatKhau"" TEXT,
                    ""MayTinh_Tao""     TEXT,
                    ""IP_MayTinhTao""   TEXT,
                    ""Ngay_Tao""        TEXT,
                    ""GhiChu""          TEXT,
                    PRIMARY KEY(""ID"" AUTOINCREMENT)
                );";

                    using (SqliteCommand cmd = new SqliteCommand(createTableSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }
        private async void toolStripMenuItem_LamMoi_Click(object sender, EventArgs e)
        {
            kryptonButton1_LamMoi.PerformClick();
        }
        private async Task TangTienTrinhToi(int targetValue)
        {
            while (toolStripProgressBar1.Value < targetValue)
            {
                toolStripProgressBar1.Value++;
                await Task.Delay(5);
            }
        }
        private void toolStripMenuItem_XoaTimKiem_Click(object sender, EventArgs e)
        {
            if (comboBox1_ChonTaiKhoan != null && comboBox1_ChonTaiKhoan.Items.Count > 0)
            {
                comboBox1_ChonTaiKhoan.SelectedIndex = 0;
            }
        }
        private void toolStripMenuItem_CaiDat_Click(object sender, EventArgs e) { }
        private void toolStripMenuItem_DoiMatKhau_Click(object sender, EventArgs e) { }
        private void toolStripMenuItem_LuuTru_Click(object sender, EventArgs e) { }
        private void kryptonButton1_GoiFormKyTuDacBiet_Click(object sender, EventArgs e) { }
        private void toolStripMenuItem_QuanLyDichVu_Click(object sender, EventArgs e) { }
        private string SinhMatKhauSoCoKey(string khoaBiMat, string tenDichVu, int doDai)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(khoaBiMat + tenDichVu));

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("D3"));
                }

                string matKhauSo = sb.ToString();

                while (matKhauSo.Length < doDai)
                {
                    matKhauSo += matKhauSo;
                }

                return matKhauSo.Substring(0, doDai);
            }
        }
        private void kryptonButton_TaoMatKhau_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.None;
            if (sender is KryptonButton btn) btn.DialogResult = DialogResult.None;

            string tenNutBanDau = kryptonButton_TaoMatKhau.Text;

            try
            {
                kryptonButton_TaoMatKhau.Text = "Đang xử lý...";
                kryptonButton_TaoMatKhau.Enabled = false;
                Application.DoEvents();

                // 🟢 1. LẤY RAW KEY BÍ MẬT & KIỂM TRA BỎ QUA CHUỖI GỢI Ý (PLACEHOLDER)
                string keyBiMat = kryptonTextBox_NhapKeyBiMat?.Text ?? string.Empty;

                // Nếu là chuỗi gợi ý hoặc rỗng -> Bắt buộc nhập
                if (string.IsNullOrEmpty(keyBiMat) || keyBiMat == PLACEHOLDER_KEY)
                {
                    MessageBox.Show("Vui lòng nhập Key bí mật trước khi tạo mật khẩu!",
                                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    // Xóa chuỗi gợi ý mờ và focus con trỏ vào ô nhập
                    XoaPlaceholderKeyBiMat();
                    kryptonTextBox_NhapKeyBiMat?.Focus();
                    return;
                }

                string dbPath = Module_DanDuongGPS.DuongDanCSDL1;

                if (!File.Exists(dbPath))
                {
                    MessageBox.Show("Chưa có cơ sở dữ liệu. Vui lòng thêm dịch vụ trước!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 🟢 2. ĐỌC CHẾ ĐỘ PHẦN MỀM TỪ CSDL (Một chiều hay Ngẫu nhiên)
                string cheDoPhanMem = Module_PhienBan.LayCheDoPhanMemTuCSDL();
                bool laCheDoNgauNhien = string.Equals(cheDoPhanMem, "Tạo khóa ngẫu nhiên", StringComparison.OrdinalIgnoreCase);

                var danhSachDichVuTongHop = new List<(string TenDichVu, int SoLuong, bool LaDichVuSo)>();

                using (var conn = new SqliteConnection($"Data Source={dbPath};"))
                {
                    conn.Open();

                    // Đọc bảng DỊCH VỤ CHUẨN
                    string sqlChuoi = "SELECT Ten_DichVu, SoLuong_KyTu FROM DanhSach_TenDichVu;";
                    try
                    {
                        using (var cmd = new SqliteCommand(sqlChuoi, conn))
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string dbTenDichVu = Module_BaoMatAES.GiaiMa(reader["Ten_DichVu"]?.ToString() ?? "");
                                string strSoLuong = Module_BaoMatAES.GiaiMa(reader["SoLuong_KyTu"]?.ToString() ?? "");

                                if (string.IsNullOrEmpty(dbTenDichVu)) continue;

                                int doDai = 16;
                                if (int.TryParse(strSoLuong, out int val) && val >= 1 && val <= 150)
                                {
                                    doDai = val;
                                }

                                danhSachDichVuTongHop.Add((dbTenDichVu, doDai, false));
                            }
                        }
                    }
                    catch { }

                    // Đọc bảng DỊCH VỤ SỐ
                    string sqlSo = "SELECT Ten_DichVuSo, SoLuong_KyTuSo FROM DanhSach_TenDichVuSo;";
                    try
                    {
                        using (var cmdSo = new SqliteCommand(sqlSo, conn))
                        using (var readerSo = cmdSo.ExecuteReader())
                        {
                            while (readerSo.Read())
                            {
                                string dbTenDichVuSo = Module_BaoMatAES.GiaiMa(readerSo["Ten_DichVuSo"]?.ToString() ?? "");
                                string strSoLuongSo = Module_BaoMatAES.GiaiMa(readerSo["SoLuong_KyTuSo"]?.ToString() ?? "");

                                if (string.IsNullOrEmpty(dbTenDichVuSo)) continue;

                                int doDai = 6;
                                if (int.TryParse(strSoLuongSo, out int val) && val >= 1 && val <= 150)
                                {
                                    doDai = val;
                                }

                                danhSachDichVuTongHop.Add((dbTenDichVuSo, doDai, true));
                            }
                        }
                    }
                    catch { }
                }

                if (danhSachDichVuTongHop.Count == 0)
                {
                    MessageBox.Show("Danh sách dịch vụ đang trống. Vui lòng thêm dịch vụ vào bảng trước khi tạo mật khẩu!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 🟢 3. LẤY TÊN TÀI KHOẢN HIỆN TẠI
                string tenTaiKhoanTao = Module_PhienLamViec.TenTaiKhoanHienTai;
                if (string.IsNullOrWhiteSpace(tenTaiKhoanTao))
                {
                    Module_PhienLamViec.CapNhatThongTinTuCSDL();
                    tenTaiKhoanTao = Module_PhienLamViec.TenTaiKhoanHienTai;
                }

                // 🟢 4. LÀM SẠCH BẢNG DỮ LIỆU CŨ VÀ TIẾN HÀNH LƯU TỰ ĐỘNG
                using (var conn = new SqliteConnection($"Data Source={dbPath};"))
                {
                    conn.Open();
                    using (var cmdDelete = new SqliteCommand("DELETE FROM TaiKhoan_GoiY;", conn))
                    {
                        cmdDelete.ExecuteNonQuery();
                    }
                    try
                    {
                        using (var cmdResetID = new SqliteCommand("UPDATE sqlite_sequence SET seq = 0 WHERE name = 'TaiKhoan_GoiY';", conn))
                        {
                            cmdResetID.ExecuteNonQuery();
                        }
                    }
                    catch { }
                }

                foreach (var dichVu in danhSachDichVuTongHop)
                {
                    string matKhauGoiY = "";

                    if (dichVu.LaDichVuSo)
                    {
                        matKhauGoiY = laCheDoNgauNhien ? Module_TaoMatKhauNgauNhien.SinhMatKhauSoNgauNhien(dichVu.SoLuong) : SinhMatKhauSoCoKey(keyBiMat, dichVu.TenDichVu, dichVu.SoLuong);
                    }
                    else
                    {
                        if (laCheDoNgauNhien)
                        {
                            matKhauGoiY = Module_TaoMatKhauNgauNhien.SinhMatKhauNgauNhien(dichVu.SoLuong);
                        }
                        else
                        {
                            matKhauGoiY = Module_TaoMatKhau.SinhMatKhauCoKey(keyBiMat, dichVu.TenDichVu, dichVu.SoLuong);
                        }
                    }

                    string sucManh = DanhGiaSucManhMatKhau(matKhauGoiY);

                    LuuVaoCSDLTaiKhoanGoiY(
                        tenTaiKhoanTao: tenTaiKhoanTao,
                        keyBiMat: keyBiMat,
                        khoaBiMat: "",
                        tenDichVu: dichVu.TenDichVu,
                        matKhauGoiY: matKhauGoiY,
                        doDai: dichVu.SoLuong,
                        sucManh: sucManh,
                        ghiChu: dichVu.LaDichVuSo ? "Mật khẩu số" : (laCheDoNgauNhien ? "Khóa ngẫu nhiên" : "")
                    );
                }

                LoadDataTaiKhoanGoiY();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo mật khẩu:\n{ex.Message}",
                                "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                kryptonButton_TaoMatKhau.Text = tenNutBanDau;
                kryptonButton_TaoMatKhau.Enabled = true;
            }
        }
        private void XoaToanBoDuLieuBangTaiKhoanGoiY()
        {
            try
            {
                string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
                if (!File.Exists(dbPath)) return;

                using (var conn = new SqliteConnection($"Data Source={dbPath};"))
                {
                    conn.Open();

                    using (var cmdDelete = new SqliteCommand("DELETE FROM TaiKhoan_GoiY;", conn))
                    {
                        cmdDelete.ExecuteNonQuery();
                    }

                    try
                    {
                        using (var cmdResetID = new SqliteCommand("UPDATE sqlite_sequence SET seq = 0 WHERE name = 'TaiKhoan_GoiY';", conn))
                        {
                            cmdResetID.ExecuteNonQuery();
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }
        private void kryptonDataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (_isUpdatingSelection) return;

            if (kryptonDataGridView1 != null && kryptonDataGridView1.SelectedRows.Count > 0)
            {
                _isUpdatingSelection = true;
                try
                {
                    DataGridViewRow row = kryptonDataGridView1.SelectedRows[0];

                    string tenDichVu = row.Cells["Ten_DichVu"]?.Value?.ToString() ?? "";
                    string matKhau = row.Cells["MatKhau_GoiY"]?.Value?.ToString() ?? "";

                    if (label2_TenTaiKhoan != null)
                    {
                        label2_TenTaiKhoan.Text = tenDichVu;
                    }

                    if (kryptonTextBox1_MatKhau != null)
                    {
                        kryptonTextBox1_MatKhau.Text = matKhau;
                    }

                    if (comboBox1_ChonTaiKhoan != null)
                    {
                        comboBox1_ChonTaiKhoan.Text = tenDichVu;
                    }
                }
                finally
                {
                    _isUpdatingSelection = false;
                }
            }
        }
        private void LuuVaoCSDLTaiKhoanGoiY(string tenTaiKhoanTao, string keyBiMat, string khoaBiMat,
                                            string tenDichVu, string matKhauGoiY, int doDai,
                                            string sucManh, string ghiChu)
        {
            string dbPath = Module_DanDuongGPS.DuongDanCSDL1;
            using (var conn = new SqliteConnection($"Data Source={dbPath};"))
            {
                conn.Open();
                string sqlInsert = @"
                    INSERT INTO TaiKhoan_GoiY (
                        Ten_TaiKhoanTao, Ten_KeyBiMat, Ten_DichVu,
                        MatKhau_GoiY, ""DoDai_ MatKhau"", ""SucManh_ MatKhau"",
                        MayTinh_Tao, IP_MayTinhTao, Ngay_Tao, GhiChu
                    ) VALUES (
                        @Ten_TaiKhoanTao, @Ten_KeyBiMat, @Ten_DichVu,
                        @MatKhau_GoiY, @DoDai_MatKhau, @SucManh_MatKhau,
                        @MayTinh_Tao, @IP_MayTinhTao, @Ngay_Tao, @GhiChu
                    );";

                using (var cmd = new SqliteCommand(sqlInsert, conn))
                {
                    cmd.Parameters.AddWithValue("@Ten_TaiKhoanTao", tenTaiKhoanTao);
                    cmd.Parameters.AddWithValue("@Ten_KeyBiMat", Module_BaoMatAES.MaHoa(keyBiMat));
                    cmd.Parameters.AddWithValue("@Ten_DichVu", tenDichVu);
                    cmd.Parameters.AddWithValue("@MatKhau_GoiY", Module_BaoMatAES.MaHoa(matKhauGoiY));

                    cmd.Parameters.AddWithValue("@DoDai_MatKhau", doDai);
                    cmd.Parameters.AddWithValue("@SucManh_MatKhau", sucManh);
                    cmd.Parameters.AddWithValue("@MayTinh_Tao", Environment.MachineName);
                    cmd.Parameters.AddWithValue("@IP_MayTinhTao", LayDiaChiIPLocal());
                    cmd.Parameters.AddWithValue("@Ngay_Tao", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@GhiChu", Module_BaoMatAES.MaHoa(ghiChu));

                    cmd.ExecuteNonQuery();
                }
            }
        }
        private string LayDiaChiIPLocal()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
            }
            catch { }
            return "127.0.0.1";
        }
        private string DanhGiaSucManhMatKhau(string matKhau)
        {
            if (string.IsNullOrEmpty(matKhau)) return "Yếu";
            if (matKhau.Length >= 16) return "Rất mạnh";
            if (matKhau.Length >= 10) return "Mạnh";
            if (matKhau.Length >= 6) return "Trung bình";
            return "Yếu";
        }
        private void toolStripMenuItem_XuatMatKhauRaTxt_Click(object sender, EventArgs e)
        {
            if (kryptonDataGridView1 == null || kryptonDataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu mật khẩu nào để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string thuMucDesktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string tenFileMacDinh = $"MatKhau_{DateTime.Now.ToString("ddMMyyyy-HHmmss")}.txt";

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.InitialDirectory = thuMucDesktop;
                    sfd.FileName = tenFileMacDinh;
                    sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                    sfd.Title = "Xuất danh sách mật khẩu";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        int tongSoLuong = 0;
                        foreach (DataGridViewRow r in kryptonDataGridView1.Rows)
                        {
                            if (!r.IsNewRow) tongSoLuong++;
                        }

                        using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine("=========================================================================");
                            sw.WriteLine("                       DANH SÁCH MẬT KHẨU BẢO MẬT                        ");
                            sw.WriteLine("=========================================================================");
                            sw.WriteLine($"  ◾ Ngày trích xuất : {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                            sw.WriteLine($"  ◾ Tổng số lượng   : {tongSoLuong} dịch vụ");
                            sw.WriteLine("=========================================================================");
                            sw.WriteLine();

                            int stt = 1;
                            foreach (DataGridViewRow row in kryptonDataGridView1.Rows)
                            {
                                if (row.IsNewRow) continue;

                                string dichVu = row.Cells["Ten_DichVu"]?.Value?.ToString() ?? "Trống";
                                string matKhau = row.Cells["MatKhau_GoiY"]?.Value?.ToString() ?? "Trống";

                                string sttFormat = stt.ToString("D2");

                                sw.WriteLine($"[{sttFormat}] DỊCH VỤ   : {dichVu.ToUpper()}");
                                sw.WriteLine($"     Mật khẩu  : {matKhau}");
                                stt++;
                            }

                            sw.WriteLine();
                            sw.WriteLine("=========================================================================");
                            sw.WriteLine("      Phần mềm Quản lý mật khẩu 2026 - Phiên bản 1.0.12 - TrungKien      ");
                            sw.WriteLine("=========================================================================");
                        }

                        bool thuMucDaMo = false;
                        try
                        {
                            string thuMucDich = System.IO.Path.GetDirectoryName(sfd.FileName);

                            Type shellAppType = Type.GetTypeFromProgID("Shell.Application");
                            dynamic shell = Activator.CreateInstance(shellAppType);

                            foreach (dynamic window in shell.Windows())
                            {
                                string duongDanDangMo = window.Document?.Folder?.Self?.Path;
                                if (!string.IsNullOrEmpty(duongDanDangMo))
                                {
                                    string localPath = new Uri(duongDanDangMo).LocalPath;

                                    if (string.Equals(localPath, thuMucDich, StringComparison.OrdinalIgnoreCase))
                                    {
                                        thuMucDaMo = true;

                                        IntPtr hWnd = new IntPtr((long)window.HWND);
                                        ShowWindow(hWnd, 9);
                                        SetForegroundWindow(hWnd);

                                        try
                                        {
                                            string tenTepVuaTao = System.IO.Path.GetFileName(sfd.FileName);
                                            var tepMucTieu = window.Document.Folder.ParseName(tenTepVuaTao);

                                            if (tepMucTieu != null)
                                            {
                                                window.Document.SelectItem(tepMucTieu, 29);
                                            }
                                        }
                                        catch { }

                                        break;
                                    }
                                }
                            }
                        }
                        catch { }

                        if (!thuMucDaMo)
                        {
                            System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{sfd.FileName}\"");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra trong quá trình xuất file:\n{ex.Message}",
                                "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void kryptonButton1_LamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                toolStripMenuItem_LamMoi.Enabled = false;

                toolStripProgressBar1.Value = 0;
                toolStripProgressBar1.Visible = true;

                // 🟢 THIẾT LẬP LẠI PLACEHOLDER CHO KEY BÍ MẬT KHI BẤM LÀM MỚI
                DatPlaceholderKeyBiMat();

                if (kryptonTextBox1_MatKhau != null) kryptonTextBox1_MatKhau.Clear();
                if (label2_TenTaiKhoan != null) label2_TenTaiKhoan.Text = string.Empty;
                await TangTienTrinhToi(20);

                XoaToanBoDuLieuBangTaiKhoanGoiY();
                await TangTienTrinhToi(50);

                NapDanhSachDichVuVaoComboBox();
                await TangTienTrinhToi(70);

                LoadDataTaiKhoanGoiY();
                await TangTienTrinhToi(90);

                CapNhatStatusLabelSoLuong();
                await TangTienTrinhToi(100);

                await Task.Delay(200);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi trong quá trình làm mới: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                toolStripProgressBar1.Visible = false;
                toolStripProgressBar1.Value = 0;
                toolStripMenuItem_LamMoi.Enabled = true;
            }
        }
        // Thêm vào trong class Form2_TrangChu
        public void ReloadDuLieuTuRam()
        {
            try
            {
                // 1. Nạp lại danh sách dịch vụ (đề phòng có thêm từ form cài đặt)
                NapDanhSachDichVuVaoComboBox();

                // 2. Nạp lại dữ liệu trên lưới
                LoadDataTaiKhoanGoiY();

                // 3. Cập nhật lại số lượng
                CapNhatStatusLabelSoLuong();

                System.Diagnostics.Debug.WriteLine("Form2: Đã nạp lại dữ liệu từ RAM thành công!");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi Reload Form2: {ex.Message}");
            }
        }
        private async Task HienThongBaoTamtThoiAsync(string noiDung, Color mauChu, int delayMs = 2000)
        {
            if (label2_ThongBaoLoi == null || label2_ThongBaoLoi.IsDisposed) return;

            label2_ThongBaoLoi.Text = noiDung;
            label2_ThongBaoLoi.ForeColor = mauChu;
            label2_ThongBaoLoi.Visible = true;

            // Chờ theo khoảng thời gian chỉ định (2000ms = 2 giây cho dễ đọc)
            await Task.Delay(delayMs);

            label2_ThongBaoLoi.Visible = false;
        }

        private async void kryptonButton1_SaoChep_Click(object sender, EventArgs e)
        {
            // Lấy mật khẩu hiện tại
            string password = kryptonTextBox1_MatKhau?.Text?.Trim() ?? string.Empty;

            // 1. Không có dữ liệu để sao chép
            if (password.Length == 0)
            {
                // Hiện thông báo lỗi màu đỏ lên label2_ThongBaoLoi
                await HienThongBaoTamtThoiAsync("Chưa có mật khẩu để sao chép!", Color.Crimson, 2000);

                kryptonTextBox_NhapKeyBiMat?.Focus();
                return;
            }

            try
            {
                // 2. Sao chép vào Clipboard của Windows
                Clipboard.SetText(password);

                // Lấy tên tài khoản/dịch vụ hiện tại
                string tenTaiKhoan = label2_TenTaiKhoan?.Text?.Trim() ?? "dịch vụ";

                // 3. Hiện thông báo thành công màu xanh lá
                await HienThongBaoTamtThoiAsync($"Đã sao chép mật khẩu: {tenTaiKhoan}", Color.DarkGreen, 2000);
            }
            catch (System.Runtime.InteropServices.ExternalException ex)
            {
                // 4. Báo lỗi Clipboard bị ứng dụng khác khóa
                await HienThongBaoTamtThoiAsync($"Không thể truy cập Clipboard! ({ex.Message})", Color.Crimson, 2500);

                // Đặt con trỏ về ô nhập Key bí mật và bôi đen
                if (kryptonTextBox_NhapKeyBiMat != null)
                {
                    kryptonTextBox_NhapKeyBiMat.Focus();
                    kryptonTextBox_NhapKeyBiMat.SelectAll();
                }
            }
        }

    }
}