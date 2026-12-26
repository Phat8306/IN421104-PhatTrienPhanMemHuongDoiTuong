# Phân tích vi phạm SOLID trong `ClubManager`

Các dòng dưới đây tham chiếu `Ch02.Refactor/ClubManager.cs` ở trạng thái starter, trước khi refactor.

1. **`CreateClub` (method bắt đầu ở dòng 35; các thao tác ở dòng 37–63) — SRP:** Method vừa kiểm tra tên (dòng 37–40), tạo và lưu CLB (dòng 43–44), ghi log (dòng 48), vừa chọn và gửi thông báo (dòng 52–63). Những phần này có các lý do thay đổi khác nhau. **Hậu quả:** Sửa luật tên, cách lưu, logging hoặc thông báo đều tác động cùng một method, làm tăng rủi ro và khó kiểm thử riêng. **Đề xuất:** Để `ClubService` điều phối; chuyển kiểm tra dữ liệu vào domain, còn lưu trữ, log và thông báo dùng các dependency riêng.

2. **`CreateClub` (dòng 52–63) — OCP:** Kênh gửi được chọn bằng chuỗi `if/else` theo email Gmail/Yahoo và phần còn lại được gửi theo nhánh mặc định. **Hậu quả:** Thêm hoặc thay đổi kênh như SMS buộc phải sửa logic hiện có, dễ ảnh hưởng các nhánh cũ. **Đề xuất:** Dùng `NotificationChannel` cùng factory tạo `INotificationService`, để bổ sung implementation mà không sửa phần điều phối.

3. **Ghi log trong `CreateClub`, `AddMemberToClub`, `CreateEvent` và `PrintClubReport` (dòng 48, 79, 94, 111) — DIP:** Logic nghiệp vụ gọi trực tiếp `File.AppendAllText` và phụ thuộc vào đường dẫn `_logFilePath`. **Hậu quả:** Khó thay nơi ghi log và khó kiểm thử mà không tạo/đọc file thật; chi tiết I/O bị gắn vào logic cấp cao. **Đề xuất:** Inject abstraction như `IAppLogger`; có thể bọc `IClubRepository` bằng `LoggingClubRepository` để log thao tác repository.

4. **`AddMemberToClub` (method bắt đầu ở dòng 67; ghi log ở dòng 79 và thông báo ở dòng 82–83) — SRP và DIP:** Method tìm CLB, kiểm tra giới hạn thành viên, tạo/lưu thành viên, ghi file, rồi gửi thông báo bằng `Console.WriteLine`. **Hậu quả:** Quy tắc thành viên và cách gửi thông báo bị ràng buộc; đổi từ console sang dịch vụ gửi thật hoặc thêm kênh mới sẽ buộc sửa nghiệp vụ. **Đề xuất:** Để `ClubService` xử lý nghiệp vụ, dùng repository/logger qua interface và gửi thông báo qua `INotificationService`.

5. **`CreateEvent` (method bắt đầu ở dòng 88; ghi log ở dòng 94 và gửi thông báo ở dòng 96–97) — SRP và OCP:** Method vừa tạo sự kiện, ghi log, tìm từng thành viên của CLB, vừa gửi thông báo cho họ bằng console. **Hậu quả:** Thêm loại observer hoặc thay đổi cách thông báo đòi hỏi sửa logic tạo sự kiện; lỗi thông báo cũng gắn với luồng tạo. **Đề xuất:** Để `EventService` tạo sự kiện rồi phát sự kiện `EventCreated` cho các `IEventObserver` như `EmailNotifier` và `LogNotifier`.

6. **`PrintClubReport` (method bắt đầu ở dòng 103; in báo cáo ở dòng 108 và ghi log ở dòng 111) — SRP và OCP:** Method vừa tổng hợp số thành viên, định dạng/in báo cáo ra console, vừa ghi log vào file. **Hậu quả:** Thêm định dạng CSV hoặc thay cách xuất báo cáo buộc phải sửa method đang có; không thể kiểm thử phần tính báo cáo độc lập với đầu ra. **Đề xuất:** Tách `ReportService` và dùng `IReportStrategy` với các strategy console/CSV; logging đi qua abstraction riêng.
