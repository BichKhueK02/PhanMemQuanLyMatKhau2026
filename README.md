Quản Lý Mật Khẩu 2026
Tài liệu Hướng dẫn sử dụng & Bảo mật thông tin Hệ thống

1. Giới thiệu tổng quan
Phần mềm Quản lý mật khẩu 2026 là giải pháp bảo mật dữ liệu tối ưu, được phát triển nhằm mục đích quản lý, lưu trữ và bảo vệ các thông tin đăng nhập của bạn một cách an toàn nhất[cite: 13]. Hệ thống hoạt động độc lập và Offline hoàn toàn.

Mã hóa AES-256 (V2): Toàn bộ dữ liệu được mã hóa đa tầng bằng thuật toán AES-256 Thread-Safe kết hợp Vector khởi tạo (IV) ngẫu nhiên, chống lại mọi hình thức dò quét[cite: 19].
Kiến trúc Portable: Cơ sở dữ liệu csdl1.db được tự động tạo và lưu trữ an toàn ngay trong thư mục Database cạnh file thực thi gốc, giúp bạn dễ dàng mang theo trong USB[cite: 20].
2. Đăng nhập và Khôi phục Tài khoản
Đăng nhập hệ thống
Sử dụng tài khoản Admin mặc định (Mật khẩu: 0000) cho lần đăng nhập đầu tiên[cite: 8].
Hệ thống lưu trữ phiên làm việc của bạn vào bộ nhớ đệm an toàn, cho phép hiển thị gợi ý điền tên đăng nhập nếu được bật trong cấu hình[cite: 8, 14].
Câu hỏi bảo mật & Quên mật khẩu
Khi tạo tài khoản mới, hệ thống bắt buộc thiết lập 2 bộ câu hỏi bảo mật[cite: 9]. Các câu hỏi tập trung vào thông tin cá nhân (Họ tên đầy đủ, Quê quán) và Sở thích (Bộ phim yêu thích, Màu sắc)[cite: 19].
Nếu quên mật khẩu, sử dụng tính năng  Quên mật khẩu. Chỉ cần trả lời chính xác 2 câu hỏi bảo mật (không phân biệt hoa/thường), hệ thống sẽ cấp quyền truy cập thẳng vào trang chủ[cite: 10].
3. Quản lý và Thuật toán sinh Mật khẩu
Hệ thống hỗ trợ sinh khóa mạnh mẽ, đáp ứng các tiêu chuẩn bảo mật khắt khe nhất:

Cơ chế Gia cố mật khẩu (Guaranteed Injection)
Bất kể độ dài mật khẩu bạn chọn, phần mềm cam kết 100% mật khẩu tạo ra luôn chứa đầy đủ các thành phần bắt buộc[cite: 16, 18]:

Ít nhất 1 chữ cái in Hoa (A-Z)[cite: 16, 18].
Ít nhất 1 chữ cái in Thường (a-z)[cite: 16, 18].
Ít nhất 1 chữ số (0-9)[cite: 16, 18].
Ít nhất 2 ký tự đặc biệt (Ví dụ: @, #, $, %...) nếu bạn cho phép sử dụng ký tự đặc biệt trong Cài đặt[cite: 16, 18].
Chế độ tạo Mật khẩu
Khóa một chiều (HMACSHA512): Sử dụng Key bí mật của bạn kết hợp với tên Dịch vụ để tạo ra một mảng băm khổng lồ (2000 bytes). Từ đó, hệ thống trích xuất ra mật khẩu[cite: 18]. Chỉ cần nhập đúng Key bí mật, mật khẩu tạo ra luôn giống hệt nhau[cite: 18].
Khóa ngẫu nhiên (CSPRNG): Hệ thống tự động bốc ngẫu nhiên các ký tự. Chế độ này bảo mật tuyệt đối nhưng yêu cầu bạn phải sao lưu dữ liệu vì không thể tự nhớ lại[cite: 16].
Mật khẩu số (Mã PIN): Hỗ trợ sinh chuỗi chỉ bao gồm các con số (0-9) ngẫu nhiên hoặc theo Key, phục vụ bảo mật thẻ ngân hàng, ví điện tử[cite: 16].
4. Tính năng Tự động Khóa (Auto-Lock)
Để chống lại việc rò rỉ dữ liệu khi bạn vắng mặt, hệ thống được tích hợp bộ lọc hoạt động (Activity Filter) bảo vệ màn hình[cite: 17].

Hệ thống liên tục theo dõi thao tác chuột (Di chuyển, Click) và bàn phím (Nhấn phím)[cite: 17].
Nếu không phát hiện hoạt động trong khoảng thời gian đã cài đặt (30 giây, 1 phút, 3 phút, 5 phút), hệ thống lập tức phủ màn hình khóa Form Khai Báo Mật Mã[cite: 17].
Màn hình khóa sử dụng thuộc tính TopMost để che khuất toàn bộ giao diện phần mềm cho đến khi bạn xác thực lại[cite: 17].
5. Tùy chỉnh Cài đặt
Duyệt ký tự đặc biệt: Bạn có thể bật/tắt các ký tự đặc biệt mong muốn. Hệ thống mặc định gợi ý 30 ký tự phổ biến nhất. Các cấu hình này được mã hóa và lưu vào bảng KyTuDacBiet_DuocChoPhep[cite: 15].
Thêm Dịch vụ / Dịch vụ số: Phân tách quản lý giữa các tài khoản Website (cần chữ và số) và tài khoản ngân hàng (chỉ cần số)[cite: 2].
Gỡ cài đặt an toàn: Giao tiếp thông qua chuỗi Token mã hóa AES với ứng dụng Uninstall. Chức năng này yêu cầu xác thực Admin và tự động vô hiệu hóa nếu phát hiện đang chạy trong môi trường Debug của lập trình viên[cite: 3].
6. Khuyến cáo An toàn Dữ liệu
Cảnh báo quan trọng:
Phần mềm mã hóa 2 chiều AES-256 hoàn toàn khép kín. Nếu bạn làm mất Mật khẩu đăng nhập và quên luôn Câu trả lời bảo mật, dữ liệu trong tệp csdl1.db sẽ vĩnh viễn không thể khôi phục[cite: 5, 19].
Tuyệt đối không chia sẻ thư mục Database cho người khác[cite: 20]. Đảm bảo sao lưu tệp cơ sở dữ liệu định kỳ vào USB cá nhân hoặc thiết bị an toàn.
 Phát triển bởi: LeTrungKien[cite: 13]

Phiên bản: 1.0.12 | Cập nhật: 26/07/2026[cite: 13]
