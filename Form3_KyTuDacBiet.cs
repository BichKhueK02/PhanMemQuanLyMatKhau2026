
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyMatKhau2026
{
    public partial class Form3_KyTuDacBiet : Form
    {
        public Form3_KyTuDacBiet()
        {
            InitializeComponent();

            // CẤU HÌNH GIAO DIỆN CƠ BẢN
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AutoScaleMode = AutoScaleMode.Dpi;
        }

        private void Form3_KyTuDacBiet_Load(object sender, EventArgs e)
        {
            // LÀM ĐẸP DANH SÁCH BẰNG THUỘC TÍNH CHUẨN CỦA WINFORMS
            if (checkedListBox1 != null)
            {
                checkedListBox1.ForeColor = Color.Blue; // Đổi màu chữ sang xanh dương
                checkedListBox1.Font = new Font("Segoe UI", 11F, FontStyle.Italic); // Phông nghiêng, cỡ 11

                // Thuộc tính này giúp click vào bất kỳ đâu trên dòng cũng tự động Tích/Bỏ tích
                checkedListBox1.CheckOnClick = true;

                // ĐĂNG KÝ SỰ KIỆN: Xóa bôi đen xanh ngay khi người dùng click
                checkedListBox1.SelectedIndexChanged += checkedListBox1_SelectedIndexChanged;

                // CHIA THÀNH 2 CỘT HIỂN THỊ CÂN ĐỐI
                checkedListBox1.MultiColumn = true;
                checkedListBox1.ColumnWidth = (checkedListBox1.Width / 2) - 10;
            }

            try
            {
                Module_CaiDat.KiemTraVaKhoiTaoBangKyTuDacBiet();
                NapDanhSachKyTuLenCheckedListBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách ký tự đặc biệt:\n{ex.Message}",
                                "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Gán nút Enter mặc định cho phím Lưu
            if (kryptonButton_LuuKyTuDacBietChoPhep != null)
            {
                kryptonButton_LuuKyTuDacBietChoPhep.Focus();
                this.AcceptButton = kryptonButton_LuuKyTuDacBietChoPhep;
            }
        }

        // HÀM XỬ LÝ: TRIỆT TIÊU VỆT XANH BÔI ĐEN KHI CLICK
        private void checkedListBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (checkedListBox1 != null && checkedListBox1.SelectedIndex != -1)
            {
                // Ngay lập tức hủy trạng thái "đang chọn" (bôi đen)
                checkedListBox1.ClearSelected();
            }
        }

        private void NapDanhSachKyTuLenCheckedListBox()
        {
            if (checkedListBox1 == null) return;

            try
            {
                checkedListBox1.Items.Clear();
                List<string> kyTuTrongDb = Module_CaiDat.LayDanhSachKyTuTrongCSDL();

                for (int i = 0; i < Module_CaiDat.DANH_SACH_KY_TU_GOI_Y.Length; i++)
                {
                    string kytu = Module_CaiDat.DANH_SACH_KY_TU_GOI_Y[i];
                    bool isChecked = kyTuTrongDb.Contains(kytu);

                    // Trình bày chuỗi gọn gàng
                    string itemDisplay = $"Ký tự [  {kytu}  ]";

                    // Thêm vào danh sách và set trạng thái tích
                    checkedListBox1.Items.Add(itemDisplay, isChecked);
                }

                // Xóa bôi đen ban đầu nếu có
                checkedListBox1.ClearSelected();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi nạp danh sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void kryptonButton_LuuKyTuDacBietChoPhep_Click(object sender, EventArgs e)
        {
            if (checkedListBox1 == null || kryptonButton_LuuKyTuDacBietChoPhep == null) return;

            // 1. Lưu lại Text và Image ban đầu của nút
            string tenGoc = kryptonButton_LuuKyTuDacBietChoPhep.Values.Text;
            Image hinhGoc = kryptonButton_LuuKyTuDacBietChoPhep.Values.Image;

            try
            {
                // 2. Vô hiệu hóa nút để tránh người dùng bấm liên tiếp & Cập nhật trạng thái "Đang lưu..."
                kryptonButton_LuuKyTuDacBietChoPhep.Enabled = false;
                kryptonButton_LuuKyTuDacBietChoPhep.Values.Text = "Đang lưu...";
                kryptonButton_LuuKyTuDacBietChoPhep.Values.Image = null; // Tạm thời ẩn icon đi cho gọn

                // Ép giao diện vẽ lại ngay lập tức
                kryptonButton_LuuKyTuDacBietChoPhep.Refresh();

                // 3. Thực thi tác vụ chính
                List<string> dsDuocChon = new List<string>();

                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    if (checkedListBox1.GetItemChecked(i))
                    {
                        if (i < Module_CaiDat.DANH_SACH_KY_TU_GOI_Y.Length)
                        {
                            dsDuocChon.Add(Module_CaiDat.DANH_SACH_KY_TU_GOI_Y[i]);
                        }
                    }
                }

                // Chạy lưu dữ liệu CSDL trên luồng bất đồng bộ (giúp UI luôn mượt mà)
                await Task.Run(() => Module_CaiDat.LuuDanhSachKyTuVaoCSDL(dsDuocChon));

                // Tạm hoãn 200ms để tạo hiệu ứng chuyển đổi mượt mà cho mắt nhìn
                await Task.Delay(200);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // 4. Khôi phục lại trạng thái ban đầu của nút (luôn chạy kể cả khi thành công hay bị lỗi)
                kryptonButton_LuuKyTuDacBietChoPhep.Values.Text = tenGoc;
                kryptonButton_LuuKyTuDacBietChoPhep.Values.Image = hinhGoc;
                kryptonButton_LuuKyTuDacBietChoPhep.Enabled = true;
            }
        }
    }
}
