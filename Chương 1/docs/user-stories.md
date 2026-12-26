# User Stories — EduHub

## Sinh viên

### US-01 · Đăng ký tham gia CLB

Là sinh viên, tôi muốn gửi yêu cầu tham gia một CLB, để trở thành thành viên và tham gia các hoạt động của CLB.

- Tiêu chí 1: Given CLB đang nhận thành viên và thông tin đăng ký hợp lệ When tôi gửi yêu cầu tham gia Then yêu cầu được tạo với trạng thái "Chờ duyệt".
- Tiêu chí 2: Given tôi đã có yêu cầu đang chờ duyệt hoặc đã là thành viên của CLB When tôi gửi thêm yêu cầu tham gia Then hệ thống từ chối và không tạo yêu cầu trùng.

### US-02 · Đăng ký và check-in sự kiện

Là sinh viên, tôi muốn đăng ký sự kiện và check-in bằng mã QR, để giữ chỗ và xác nhận mình có mặt tại sự kiện.

- Tiêu chí 1: Given sự kiện còn chỗ và đang mở đăng ký When tôi đăng ký Then hệ thống ghi nhận đăng ký với trạng thái "Đã đăng ký".
- Tiêu chí 2: Given tôi đã đăng ký và sự kiện đang trong thời gian check-in When tôi quét mã QR hợp lệ Then lượt tham dự của tôi được ghi nhận.
- Tiêu chí 3: Given sự kiện đã hết chỗ When tôi đăng ký Then hệ thống từ chối, thông báo sự kiện đã đủ người và không ghi nhận đăng ký.
- Tiêu chí 4: Given tôi chưa đăng ký sự kiện When tôi quét mã QR để check-in Then hệ thống từ chối và không ghi nhận lượt tham dự.

## Ban CLB

### US-03 · Tạo sự kiện

Là thành viên Ban CLB, tôi muốn tạo sự kiện với thời gian và số lượng chỗ cụ thể, để sinh viên có thể xem và đăng ký tham gia.

- Tiêu chí 1: Given tôi nhập tên sự kiện, thời gian trong tương lai và sức chứa lớn hơn 0 When tôi lưu sự kiện Then sự kiện được tạo và hiển thị trong danh sách sự kiện của CLB.
- Tiêu chí 2: Given tên sự kiện bị bỏ trống hoặc sức chứa không lớn hơn 0 When tôi lưu sự kiện Then hệ thống báo trường không hợp lệ và không tạo sự kiện.

### US-04 · Xem thành viên và xuất báo cáo

Là thành viên Ban CLB, tôi muốn xem danh sách thành viên và xuất báo cáo theo khoảng thời gian, để theo dõi tình hình tham gia của CLB.

- Tiêu chí 1: Given tôi có quyền Ban CLB đối với CLB When tôi mở danh sách thành viên Then hệ thống hiển thị tên và trạng thái tham gia của các thành viên CLB.
- Tiêu chí 2: Given tôi có quyền với CLB và khoảng thời gian hợp lệ When tôi yêu cầu xuất báo cáo Then hệ thống tải xuống tệp CSV chứa dữ liệu của CLB trong khoảng thời gian đó.
- Tiêu chí 3: Given tôi không có quyền với CLB When tôi yêu cầu xem danh sách hoặc xuất báo cáo Then hệ thống từ chối và không hiển thị hoặc tải xuống dữ liệu.
- Tiêu chí 4: Given ngày bắt đầu muộn hơn ngày kết thúc When tôi yêu cầu xuất báo cáo Then hệ thống báo khoảng thời gian không hợp lệ và không tạo tệp.

## Admin

### US-05 · Quản lý CLB và phê duyệt thành viên

Là Admin, tôi muốn quản lý thông tin CLB và phê duyệt yêu cầu tham gia đang chờ, để duy trì danh sách CLB và thành viên chính xác.

- Tiêu chí 1: Given tên CLB hợp lệ và chưa được sử dụng When tôi tạo hoặc cập nhật CLB Then thông tin được lưu và hiển thị trong danh sách CLB.
- Tiêu chí 2: Given yêu cầu tham gia có trạng thái "Chờ duyệt" When tôi phê duyệt yêu cầu Then trạng thái chuyển thành "Đã duyệt" và sinh viên được ghi nhận là thành viên CLB.
- Tiêu chí 3: Given tên CLB bị bỏ trống hoặc trùng với CLB khác When tôi lưu thông tin CLB Then hệ thống báo lỗi và không lưu thay đổi.
- Tiêu chí 4: Given yêu cầu tham gia không còn ở trạng thái "Chờ duyệt" When tôi phê duyệt yêu cầu Then hệ thống từ chối thao tác và giữ nguyên trạng thái hiện tại.
