# User Stories — EduHub

## US-01 · Sinh viên: Đăng ký tham gia sự kiện

Là **Sinh viên**, tôi muốn đăng ký tham gia một sự kiện do câu lạc bộ tổ chức, để giữ chỗ và nhận thông tin tham dự trước khi sự kiện diễn ra.

- Tiêu chí 1: **Given** sinh viên là thành viên hợp lệ và sự kiện vẫn còn chỗ trống (số đăng ký < sức chứa), **When** sinh viên gửi yêu cầu đăng ký sự kiện, **Then** hệ thống tạo bản ghi đăng ký ở trạng thái chờ xác nhận (`Pending`) và thông báo đăng ký thành công.
- Tiêu chí 2: **Given** sự kiện đã đủ sức chứa hoặc sinh viên đã đăng ký sự kiện đó trước đó, **When** sinh viên gửi yêu cầu đăng ký, **Then** hệ thống từ chối và hiển thị thông báo lỗi tương ứng.

## US-02 · Sinh viên: Check-in khi tham dự sự kiện

Là **Sinh viên**, tôi muốn thực hiện check-in tại sự kiện đã đăng ký, để hệ thống ghi nhận sự có mặt của tôi và tính điểm/minh chứng tham gia.

- Tiêu chí 1: **Given** sinh viên đã có bản ghi đăng ký ở trạng thái đã xác nhận (`Confirmed`), **When** sinh viên thực hiện check-in trong thời gian diễn ra sự kiện, **Then** hệ thống tạo bản ghi check-in kèm thời gian ghi nhận và cập nhật trạng thái tham dự.
- Tiêu chí 2: **Given** sinh viên chưa đăng ký, đăng ký chưa được xác nhận, hoặc đã check-in trước đó, **When** sinh viên thực hiện check-in, **Then** hệ thống từ chối check-in và thông báo lý do.

## US-03 · Ban CLB: Tạo sự kiện mới

Là **Ban CLB**, tôi muốn tạo sự kiện mới cho câu lạc bộ với đầy đủ thông tin (tên sự kiện, thời gian, địa điểm, sức chứa tối đa), để sinh viên có thể xem và đăng ký tham gia.

- Tiêu chí 1: **Given** thông tin sự kiện hợp lệ (tên không rỗng, sức chứa > 0, thuộc về một CLB tồn tại), **When** Ban CLB tạo sự kiện, **Then** hệ thống lưu sự kiện mới và hiển thị số lượng đăng ký ban đầu là `0 / sức chứa`.
- Tiêu chí 2: **Given** Ban CLB nhập sức chứa ≤ 0 hoặc bỏ trống tên sự kiện, **When** Ban CLB xác nhận tạo, **Then** hệ thống không lưu sự kiện và yêu cầu nhập lại dữ liệu hợp lệ.

## US-04 · Ban CLB: Xác nhận đăng ký của sinh viên

Là **Ban CLB**, tôi muốn duyệt và xác nhận các lượt đăng ký sự kiện của sinh viên, để đảm bảo danh sách tham dự chính xác trước giờ tổ chức.

- Tiêu chí 1: **Given** có lượt đăng ký đang ở trạng thái chờ xác nhận (`Pending`), **When** Ban CLB chọn xác nhận đăng ký, **Then** trạng thái đăng ký chuyển sang `Confirmed` và sinh viên đủ điều kiện check-in.
- Tiêu chí 2: **Given** lượt đăng ký đã ở trạng thái `Confirmed` hoặc đã bị hủy, **When** Ban CLB thực hiện xác nhận lại, **Then** hệ thống giữ nguyên trạng thái và thông báo lượt đăng ký không ở trạng thái chờ duyệt.

## US-05 · Ban CLB: Xem báo cáo tham dự sự kiện

Là **Ban CLB**, tôi muốn xem báo cáo tổng hợp số lượng đăng ký so với số lượng đã check-in thực tế của sự kiện, để đánh giá mức độ tham gia của sinh viên.

- Tiêu chí 1: **Given** sự kiện đã có dữ liệu đăng ký và check-in, **When** Ban CLB yêu cầu xem báo cáo tham dự, **Then** hệ thống hiển thị tên sự kiện, tổng số đăng ký / sức chứa, số lượt đã xác nhận và số lượt đã check-in thực tế.
- Tiêu chí 2: **Given** sự kiện chưa có sinh viên nào đăng ký hoặc check-in, **When** Ban CLB xem báo cáo, **Then** hệ thống vẫn hiển thị báo cáo bình thường với các số liệu bằng `0` và không phát sinh lỗi.

## US-06 · Admin: Tạo câu lạc bộ và thêm thành viên

Là **Admin**, tôi muốn tạo câu lạc bộ mới và thêm thành viên (sinh viên) vào hệ thống, để quản lý tập trung các đơn vị tổ chức sự kiện trên EduHub.

- Tiêu chí 1: **Given** thông tin câu lạc bộ và thành viên hợp lệ (mã/tên/email không rỗng và không trùng lặp), **When** Admin thêm mới CLB hoặc thành viên, **Then** hệ thống khởi tạo đối tượng hợp lệ và lưu vào danh sách quản lý.
- Tiêu chí 2: **Given** Admin nhập thiếu thông tin bắt buộc hoặc email/mã bị trùng, **When** Admin xác nhận lưu, **Then** hệ thống từ chối tạo và báo lỗi rõ ràng.