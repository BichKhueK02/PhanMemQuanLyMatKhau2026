using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyMatKhau2026
{
    public static class BaoMatDong_Uninstall
    {
        // Khóa bí mật 256-bit cố định dùng chung cho 2 ứng dụng
        private static readonly string SECRET_KEY = "MEOCAM-KEY-256BIT-BATTALION2-2026";

        // Chuỗi thông điệp gốc chuẩn dùng để cấp quyền
        public const string NOI_DUNG_CAP_QUYEN =
            "Phần mềm Quản lý mật khẩu 2026 cấp quyền cho phần mềm Uninstall_PhanMemQuanLyMatKhau được phép gỡ cài đặt phần mềm mẹ Phần mềm Quản lý mật khẩu 2026";

        /// <summary>
        /// Tạo byte array Key 256-bit từ chuỗi khóa bí mật
        /// </summary>
        private static byte[] TaoKey256(string key)
        {
            using (SHA256 sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(key));
            }
        }

        /// <summary>
        /// 🟢 HÀM MÃ HÓA ĐỘNG: Mỗi lần gọi sẽ ra một chuỗi mã hóa hoàn toàn KHÁC NHAU
        /// </summary>
        public static string MaHoa(string chuoiGoc)
        {
            if (string.IsNullOrEmpty(chuoiGoc)) return string.Empty;

            byte[] keyBytes = TaoKey256(SECRET_KEY);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                // 🌟 SINH IV NGẪU NHIÊN CHO MỖI LẦN MÃ HÓA
                aes.GenerateIV();
                byte[] ivBytes = aes.IV; // 16 bytes IV ngẫu nhiên

                using (MemoryStream ms = new MemoryStream())
                {
                    // 1. Ghi 16 bytes IV vào đầu Stream
                    ms.Write(ivBytes, 0, ivBytes.Length);

                    using (ICryptoTransform encryptor = aes.CreateEncryptor())
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        byte[] inputBytes = Encoding.UTF8.GetBytes(chuoiGoc);
                        cs.Write(inputBytes, 0, inputBytes.Length);
                        cs.FlushFinalBlock();
                    }

                    // 2. Trả về chuỗi mã hóa bao gồm cả IV ngẫu nhiên + Dữ liệu đã mã hóa
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        /// <summary>
        /// 🟢 HÀM GIẢI MÃ: Đọc 16 bytes IV từ đầu chuỗi để giải mã chính xác nội dung gốc
        /// </summary>
        public static string GiaiMa(string chuoiMaHoa)
        {
            if (string.IsNullOrEmpty(chuoiMaHoa)) return string.Empty;

            try
            {
                byte[] fullBytes = Convert.FromBase64String(chuoiMaHoa);
                if (fullBytes.Length < 16) return string.Empty; // Chuỗi không đủ độ dài chứa IV

                byte[] keyBytes = TaoKey256(SECRET_KEY);

                // 🌟 BÓC TÁCH 16 BYTES IV ĐẦU TIÊN
                byte[] ivBytes = new byte[16];
                Array.Copy(fullBytes, 0, ivBytes, 0, 16);

                // Lấy phần dữ liệu mã hóa còn lại (sau 16 bytes IV)
                int cipherLength = fullBytes.Length - 16;
                byte[] cipherBytes = new byte[cipherLength];
                Array.Copy(fullBytes, 16, cipherBytes, 0, cipherLength);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = keyBytes;
                    aes.IV = ivBytes; // Nạp IV bóc tách được vào Aes
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (MemoryStream ms = new MemoryStream())
                    using (ICryptoTransform decryptor = aes.CreateDecryptor())
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.FlushFinalBlock();
                        return Encoding.UTF8.GetString(ms.ToArray());
                    }
                }
            }
            catch
            {
                return string.Empty; // Giải mã thất bại (nếu bị sửa đổi dữ liệu)
            }
        }
    }
}