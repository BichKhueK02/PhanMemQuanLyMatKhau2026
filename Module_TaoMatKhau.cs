using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyMatKhau2026
{
    internal static class Module_TaoMatKhau
    {
        private const string CHU_HOA = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string CHU_THUONG = "abcdefghijklmnopqrstuvwxyz";
        private const string CHU_SO = "0123456789";

        #region HÀM BỔ TRỢ

        private static string LoaiBoDauTiengViet(string str)
        {
            if (string.IsNullOrEmpty(str)) return string.Empty;

            string[] sign = new string[] {
                "aAeEoOuUiIdDyY", "áàạảãâấầẫẩăắằẵẳ", "ÁÀẠẢÃÂẤẦẪẨĂẮẰẴẲ",
                "éèẹẻẽêếềệểễ", "ÉÈẸẺẼẾỀỆỂỄ", "óòọỏõôốồộổỗơớờợởỡ",
                "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ", "úùụủũưứừựửữ", "ÚÙỤỦŨƯỨỪỰỬỮ",
                "íìịỉĩ", "ÍÌỊỈĨ", "đ", "Đ", "ýỳỵỷỹ", "ÝỲỴỶỸ"
            };

            for (int i = 1; i < sign.Length; i++)
            {
                for (int j = 0; j < sign[i].Length; j++)
                {
                    str = str.Replace(sign[i][j], sign[0][i - 1]);
                }
            }

            return str.Replace(" ", "");
        }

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
        /// Sinh mật khẩu ngẫu nhiên hoàn toàn (khi không dùng Key) - Có gia cố đủ bộ ký tự
        /// </summary>
        public static string SinhMatKhauKhongKey(int doDai = 16)
        {
            string kyTuDacBiet = LayChuoiKyTuDacBietChoPhep();
            string tapKyTu = CHU_HOA + CHU_THUONG + CHU_SO + kyTuDacBiet;

            StringBuilder sb = new StringBuilder(doDai);
            byte[] data = new byte[4];

            // 1. Tạo chuỗi nền ngẫu nhiên
            using (var rng = RandomNumberGenerator.Create())
            {
                for (int i = 0; i < doDai; i++)
                {
                    rng.GetBytes(data);
                    uint val = BitConverter.ToUInt32(data, 0);
                    int index = (int)(val % (uint)tapKyTu.Length);
                    sb.Append(tapKyTu[index]);
                }

                // 2. GIA CỐ: Chèn bắt buộc ít nhất 1 Hoa, 1 Thường, 1 Số, và 2 Ký tự đặc biệt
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

                        // Đảm bảo không chèn đè vào cùng một vị trí
                        while (Array.IndexOf(pos, attempt, 0, k) != -1)
                        {
                            attempt = (attempt + 1) % doDai;
                        }
                        pos[k] = attempt;
                    }

                    // Hàm cục bộ lấy ký tự ngẫu nhiên
                    char GetRandomChar(string charset)
                    {
                        rng.GetBytes(data);
                        return charset[(int)(BitConverter.ToUInt32(data, 0) % (uint)charset.Length)];
                    }

                    // Thực hiện chèn đè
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
        /// 🟢 THUẬT TOÁN SINH MẬT KHẨU TỪ CHUỖI MASTER CÓ GIA CỐ (GUARANTEED INJECTION)
        /// Bảo đảm 100% tài khoản luôn có Số, Chữ Hoa, Chữ Thường và 2 Ký tự đặc biệt (nếu được chọn)
        /// </summary>
        public static string SinhMatKhauCoKey(
            string khoaBiMat,       // Key thô nguyên bản từ TextBox
            string tenDichVu,       // Tên dịch vụ quyết định điểm bắt đầu cắt
            int doDai = 16,         // Số lượng ký tự cắt
            string maBamTuyChon = "")
        {
            if (string.IsNullOrEmpty(khoaBiMat))
            {
                return SinhMatKhauKhongKey(doDai);
            }

            if (string.IsNullOrEmpty(maBamTuyChon))
            {
                maBamTuyChon = Module_PhienLamViec.MaBamTuyChonHienTai;
            }

            string kyTuDacBiet = LayChuoiKyTuDacBietChoPhep();
            string tapKyTu = CHU_HOA + CHU_THUONG + CHU_SO + kyTuDacBiet;

            // 🟢 STEP 1: TẠO MẢNG BĂM MASTER 2000 BYTES TỪ KEY + MÃ BĂM TÙY CHỌN
            byte[] masterBytes = new byte[2000];
            byte[] rawKeyBytes = Encoding.UTF8.GetBytes(khoaBiMat);
            byte[] inputBytes = Encoding.UTF8.GetBytes($"{khoaBiMat}:{maBamTuyChon}");

            using (var hmac = new HMACSHA512(rawKeyBytes))
            {
                byte[] currentHash = hmac.ComputeHash(inputBytes);
                int bytesCopied = 0;
                int counter = 0;

                while (bytesCopied < 2000)
                {
                    byte[] counterBytes = BitConverter.GetBytes(counter++);
                    byte[] buffer = new byte[currentHash.Length + counterBytes.Length];
                    Buffer.BlockCopy(currentHash, 0, buffer, 0, currentHash.Length);
                    Buffer.BlockCopy(counterBytes, 0, buffer, currentHash.Length, counterBytes.Length);

                    currentHash = hmac.ComputeHash(buffer);

                    int lengthToCopy = Math.Min(currentHash.Length, 2000 - bytesCopied);
                    Buffer.BlockCopy(currentHash, 0, masterBytes, bytesCopied, lengthToCopy);
                    bytesCopied += lengthToCopy;
                }
            }

            // 🟢 STEP 2: TÍNH VỊ TRÍ BẮT ĐẦU CẮT (OFFSET) DỰA TRÊN TÊN DỊCH VỤ
            string dichVuSach = LoaiBoDauTiengViet(tenDichVu).ToLower();
            int startOffset = 0;

            if (!string.IsNullOrEmpty(dichVuSach))
            {
                using (var sha256 = SHA256.Create())
                {
                    byte[] dvBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(dichVuSach));
                    uint seed = BitConverter.ToUInt32(dvBytes, 0);
                    startOffset = (int)(seed % 2000);
                }
            }

            // 🟢 STEP 3: TRÍCH XUẤT NỀN MẬT KHẨU TỪ MẢNG MASTER
            StringBuilder sb = new StringBuilder(doDai);
            for (int i = 0; i < doDai; i++)
            {
                int indexInMaster = (startOffset + i) % 2000;
                byte b = masterBytes[indexInMaster];

                int charIndex = (b + i * 31) % tapKyTu.Length;
                if (charIndex < 0) charIndex = -charIndex;

                sb.Append(tapKyTu[charIndex]);
            }

            // 🟢 STEP 4: GIA CỐ CHÈN ĐÈ BẢO ĐẢM KÝ TỰ (GUARANTEED INJECTION)
            char[] passArray = sb.ToString().ToCharArray();
            bool hasSpecial = !string.IsNullOrEmpty(kyTuDacBiet);

            // Cần 5 vị trí nếu có ký tự đặc biệt (Hoa, Thường, Số, Đặc biệt x2)
            int reqCount = hasSpecial ? 5 : 3;

            if (doDai >= reqCount)
            {
                int[] pos = new int[reqCount];
                int hashPointer = startOffset + 800; // Dùng một phân vùng xa trong mảng để lấy seed vị trí

                // Tìm các vị trí chèn không trùng lặp
                for (int k = 0; k < reqCount; k++)
                {
                    int attempt = masterBytes[hashPointer % 2000] % doDai;
                    hashPointer++;

                    while (Array.IndexOf(pos, attempt, 0, k) != -1)
                    {
                        attempt = (attempt + 1) % doDai;
                    }
                    pos[k] = attempt;
                }

                // Gieo ký tự từ các phân vùng khác nhau của Master Bytes
                passArray[pos[0]] = CHU_HOA[masterBytes[(startOffset + 900) % 2000] % CHU_HOA.Length];
                passArray[pos[1]] = CHU_THUONG[masterBytes[(startOffset + 901) % 2000] % CHU_THUONG.Length];
                passArray[pos[2]] = CHU_SO[masterBytes[(startOffset + 902) % 2000] % CHU_SO.Length];

                if (hasSpecial)
                {
                    // Chèn 2 ký tự đặc biệt bảo đảm
                    passArray[pos[3]] = kyTuDacBiet[masterBytes[(startOffset + 903) % 2000] % kyTuDacBiet.Length];
                    passArray[pos[4]] = kyTuDacBiet[masterBytes[(startOffset + 904) % 2000] % kyTuDacBiet.Length];
                }
            }

            return new string(passArray);
        }
        // 🟢 HÀM MỚI: TẠO MẬT KHẨU CHỈ CÓ SỐ (MÃ PIN, OTP...)


    }
}