using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyMatKhau2026
{
    internal static class Module_TaoMatKhauNgauNhien
    {
        private const string CHU_HOA = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string CHU_THUONG = "abcdefghijklmnopqrstuvwxyz";
        private const string CHU_SO = "0123456789";

        #region HÀM BỔ TRỢ

        private static string LayChuoiKyTuDacBietChoPhep()
        {
            try
            {
                List<string> listKyTu = Module_CaiDat.LayDanhSachKyTuTrongCSDL();
                if (listKyTu != null && listKyTu.Count > 0)
                {
                    return string.Join("", listKyTu);
                }
            }
            catch { }
            return string.Join("", Module_CaiDat.DANH_SACH_KY_TU_GOI_Y);
        }

        #endregion

        /// <summary>
        /// 🟢 SINH MẬT KHẨU NGẪU NHIÊN HOÀN TOÀN (CÓ GIA CỐ BẢO ĐẢM ĐỦ KÝ TỰ)
        /// </summary>
        /// <param name="doDai">Độ dài mật khẩu (Mặc định 16 ký tự)</param>
        /// <returns>Chuỗi mật khẩu ngẫu nhiên đạt chuẩn an toàn</returns>
        public static string SinhMatKhauNgauNhien(int doDai = 16)
        {
            if (doDai < 4) doDai = 4; // Giới hạn độ dài tối thiểu để đảm bảo chứa đủ các thành phần

            string kyTuDacBiet = LayChuoiKyTuDacBietChoPhep();
            string tapKyTu = CHU_HOA + CHU_THUONG + CHU_SO + kyTuDacBiet;

            StringBuilder sb = new StringBuilder(doDai);
            byte[] data = new byte[4];

            using (var rng = RandomNumberGenerator.Create())
            {
                // 1. Tạo chuỗi nền ngẫu nhiên từ tập ký tự
                for (int i = 0; i < doDai; i++)
                {
                    rng.GetBytes(data);
                    uint val = BitConverter.ToUInt32(data, 0);
                    int index = (int)(val % (uint)tapKyTu.Length);
                    sb.Append(tapKyTu[index]);
                }

                // 2. GIA CỐ (GUARANTEED INJECTION): Chèn bắt buộc 1 Hoa, 1 Thường, 1 Số và 2 Đặc biệt
                char[] passArray = sb.ToString().ToCharArray();
                bool hasSpecial = !string.IsNullOrEmpty(kyTuDacBiet);
                int reqCount = hasSpecial ? 5 : 3;

                if (doDai >= reqCount)
                {
                    int[] pos = new int[reqCount];
                    for (int k = 0; k < reqCount; k++)
                    {
                        rng.GetBytes(data);
                        int attempt = (int)(BitConverter.ToUInt32(data, 0) % (uint)doDai);

                        // Đảm bảo không chọn trùng vị trí chèn
                        while (Array.IndexOf(pos, attempt, 0, k) != -1)
                        {
                            attempt = (attempt + 1) % doDai;
                        }
                        pos[k] = attempt;
                    }

                    // Hàm cục bộ bốc ngẫu nhiên một ký tự từ tập cho trước
                    char GetRandomChar(string charset)
                    {
                        rng.GetBytes(data);
                        return charset[(int)(BitConverter.ToUInt32(data, 0) % (uint)charset.Length)];
                    }

                    // Thực hiện chèn đè các nhóm ký tự bắt buộc
                    passArray[pos[0]] = GetRandomChar(CHU_HOA);
                    passArray[pos[1]] = GetRandomChar(CHU_THUONG);
                    passArray[pos[2]] = GetRandomChar(CHU_SO);

                    if (hasSpecial)
                    {
                        passArray[pos[3]] = GetRandomChar(kyTuDacBiet);
                        passArray[pos[4]] = GetRandomChar(kyTuDacBiet);
                    }
                }

                return new string(passArray);
            }
        }

        /// <summary>
        /// 🟢 SINH MẬT KHẨU NGẪU NHIÊN CHỈ CÓ SỐ (DÙNG CHO MÃ PIN, OTP...)
        /// </summary>
        /// <param name="doDai">Số lượng chữ số cần tạo (Mặc định 6)</param>
        /// <returns>Chuỗi số ngẫu nhiên</returns>
        public static string SinhMatKhauSoNgauNhien(int doDai = 6)
        {
            if (doDai < 1) doDai = 6;

            StringBuilder sb = new StringBuilder(doDai);
            byte[] data = new byte[4];

            using (var rng = RandomNumberGenerator.Create())
            {
                for (int i = 0; i < doDai; i++)
                {
                    rng.GetBytes(data);
                    uint val = BitConverter.ToUInt32(data, 0);
                    int digit = (int)(val % 10); // Lấy số ngẫu nhiên từ 0 đến 9
                    sb.Append(digit);
                }
            }

            return sb.ToString();
        }
    }
}