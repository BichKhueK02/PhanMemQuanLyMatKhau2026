using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace QuanLyMatKhau2026
{
    /// MODULE BẢO MẬT AES-256 (V2) - TỰ QUẢN LÝ KHÓA TRONG MODULE
    /// Tối ưu hiệu năng cho GridView/Database với Cache giải mã và ThreadLocal AES.
    internal static class Module_BaoMatAES
    {
        private const string PREFIX_V2 = "v2|";
        private const int MAX_STRING_LENGTH = 256;
        private const int MAX_CACHE_SIZE = 10000;
        // Khóa mã hóa tĩnh được mã hóa Base64 giấu trực tiếp trong Module
        private static readonly string RAW_KEY_BASE64 = "eWVLZGV4aUZfNjIwMmF1RGlpaFRtZU1uYWhQ"; // Khóa 256-bit gốc
        private static readonly string RAW_IV_BASE64 = "VklkZXhpRl82MjAyYXVEaWloVG1lTW5haFA="; // IV gốc
        // Cache giải mã giúp hiển thị danh sách/grid siêu tốc mà không phải tính toán lại
        private static readonly ConcurrentDictionary<string, string> _giaiMaCache = new(StringComparer.Ordinal);
        //region 1. KHỞI TẠO AES THREAD-SAFE VÀ BẢO VỆ BỘ NHỚ
        private static readonly ThreadLocal<Aes> _aesLocal = new(() =>
        {
            try
            {
                // Giải mã Key và IV tĩnh từ Base64
                string keyStr = Encoding.UTF8.GetString(Convert.FromBase64String(RAW_KEY_BASE64));
                string ivStr = Encoding.UTF8.GetString(Convert.FromBase64String(RAW_IV_BASE64));

                // Băm SHA256 / MD5 để đảm bảo độ dài byte chuẩn xác cho AES-256 (32 bytes Key, 16 bytes IV)
                byte[] keyBytes;
                byte[] ivBytes;

                using (SHA256 sha256 = SHA256.Create())
                    keyBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(keyStr));

                using (MD5 md5 = MD5.Create())
                    ivBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(ivStr));

                Aes aes = Aes.Create();
                aes.Key = keyBytes;
                aes.IV = (byte[])ivBytes.Clone();
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                // Xóa sạch mảng byte nhạy cảm trên RAM ngay sau khi gán vào AES
                CryptographicOperations.ZeroMemory(keyBytes);
                CryptographicOperations.ZeroMemory(ivBytes);

                return aes;
            }
            catch
            {
                return Aes.Create();
            }
        }, trackAllValues: true);
        public static string MaHoa(string chuoiGoc)
        {
            if (string.IsNullOrEmpty(chuoiGoc)) return string.Empty;

            try
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(chuoiGoc);
                Aes aes = _aesLocal.Value!;

                // Tạo IV ngẫu nhiên riêng cho lượt mã hóa này
                byte[] randomIv = new byte[16];
                RandomNumberGenerator.Fill(randomIv);

                // Thực hiện mã hóa CBC
                byte[] cipherBytes = aes.EncryptCbc(inputBytes, randomIv, PaddingMode.PKCS7);

                // Đóng gói: [IV (16 bytes)] + [Ciphertext (N bytes)]
                byte[] payload = new byte[16 + cipherBytes.Length];
                Buffer.BlockCopy(randomIv, 0, payload, 0, 16);
                Buffer.BlockCopy(cipherBytes, 0, payload, 16, cipherBytes.Length);

                return PREFIX_V2 + Convert.ToBase64String(payload);
            }
            catch
            {
                return string.Empty;
            }
        }
        //endregion
        //region 3. HÀM GIẢI MÃ (DECRYPT)
        /// <summary>
        /// Giải mã chuỗi "v2|...". Đã tích hợp Cache tự động giúp xử lý hàng nghìn dòng dữ liệu siêu tốc.
        /// </summary>
        public static string GiaiMa(string chuoiMaHoa)
        {
            if (string.IsNullOrEmpty(chuoiMaHoa)) return string.Empty;

            // Kiểm tra Cache giải mã trước
            if (_giaiMaCache.TryGetValue(chuoiMaHoa, out string cached)) return cached;

            try
            {
                Aes aes = _aesLocal.Value!;
                string finalResult;

                if (chuoiMaHoa.StartsWith(PREFIX_V2, StringComparison.Ordinal))
                {
                    string b64 = chuoiMaHoa.Substring(PREFIX_V2.Length);
                    byte[] payload = Convert.FromBase64String(b64);

                    // Tách IV ngẫu nhiên và dữ liệu mã hóa từ payload
                    byte[] iv = new byte[16];
                    Buffer.BlockCopy(payload, 0, iv, 0, 16);

                    byte[] cipher = new byte[payload.Length - 16];
                    Buffer.BlockCopy(payload, 16, cipher, 0, cipher.Length);

                    // Giải mã với IV đi kèm
                    byte[] decrypted = aes.DecryptCbc(cipher, iv, PaddingMode.PKCS7);
                    finalResult = Encoding.UTF8.GetString(decrypted).Trim('\0').Trim();
                }
                else
                {
                    // Tương thích ngược: Chuỗi mã hóa hệ cũ không có IV ngẫu nhiên đi kèm
                    byte[] cipher = Convert.FromBase64String(chuoiMaHoa);
                    byte[] decrypted = aes.DecryptCbc(cipher, aes.IV, PaddingMode.PKCS7);
                    finalResult = Encoding.UTF8.GetString(decrypted).Trim('\0').Trim();
                }

                // Lưu kết quả vào Cache để tái sử dụng
                if (chuoiMaHoa.Length <= MAX_STRING_LENGTH * 2)
                {
                    if (_giaiMaCache.Count >= MAX_CACHE_SIZE) DonNheCache(1000);
                    _giaiMaCache.TryAdd(chuoiMaHoa, finalResult);
                }

                return finalResult;
            }
            catch
            {
                return string.Empty;
            }
        }
        // Hàm dọn dẹp bớt Cache khi đầy
        private static void DonNheCache(int soLuong)
        {
            int count = 0;
            foreach (var key in _giaiMaCache.Keys)
            {
                if (_giaiMaCache.TryRemove(key, out _)) count++;
                if (count >= soLuong) break;
            }
        }
        //endregion
        // 🟢 Danh sách câu hỏi 1 (Ưu tiên thông tin cá nhân/ký ức)
        public static readonly string[] DanhSachCauHoi1 = new string[]
        {
            "Họ và tên đầy đủ của bạn là gì?",
            "Tên người bạn thân thời thơ ấu của bạn là gì?",
            "Tên giáo viên chủ nhiệm đầu tiên của bạn là gì?",
            "Biệt danh thời nhỏ của bạn là gì?",
            "Tên con vật nuôi đầu tiên của bạn là gì?",
            "Tên người mà bạn ngưỡng mộ nhất là gì?",
            "Tên quê quán của bố bạn là gì?",
            "Tên quê quán của mẹ bạn là gì?",
            "Món ăn yêu thích nhất của bạn là gì?",
            "Thành phố bạn muốn đến nhất là gì?"
        };

        // 🟢 Danh sách câu hỏi 2 (Ưu tiên sở thích/thói quen)
        public static readonly string[] DanhSachCauHoi2 = new string[]
        {
            "Con vật bạn yêu thích nhất là gì?",
            "Màu sắc yêu thích của bạn là gì?",
            "Loài hoa bạn thích nhất là gì?",
            "Bộ phim bạn thích nhất là gì?",
            "Ca sĩ bạn yêu thích nhất là ai?",
            "Môn thể thao bạn thích nhất là gì?",
            "Loại trái cây bạn thích nhất là gì?",
            "Tháng bạn yêu thích nhất là tháng mấy?",
            "Tên cuốn sách bạn thích nhất là gì?",
            "Ước mơ lớn nhất của bạn là gì?"
        };

        /// <summary>
        /// Nạp danh sách câu hỏi bảo mật vào 2 ComboBox chỉ định
        /// </summary>
        public static void NapDanhSachCauHoiBaoMat(ComboBox? cbo1, ComboBox? cbo2)
        {
            // Nạp ComboBox 1
            if (cbo1 != null && cbo1.Items.Count == 0)
            {
                cbo1.Items.AddRange(DanhSachCauHoi1);
                if (cbo1.Items.Count > 0) cbo1.SelectedIndex = 0;
            }

            // Nạp ComboBox 2
            if (cbo2 != null && cbo2.Items.Count == 0)
            {
                cbo2.Items.AddRange(DanhSachCauHoi2);
                if (cbo2.Items.Count > 0) cbo2.SelectedIndex = 0;
            }
        }
    }
}