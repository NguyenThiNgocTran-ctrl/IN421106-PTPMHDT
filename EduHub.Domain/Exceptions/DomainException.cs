namespace EduHub.Domain.Exceptions;

/// <summary>Vi phạm quy tắc nghiệp vụ (hết chỗ, đăng ký trùng, chuyển trạng thái sai...). API đổi thành 409.</summary>
public class DomainException(string message) : Exception(message);

/// <summary>Người dùng không có quyền trên đối tượng cụ thể (vd: huỷ đăng ký của người khác). API đổi thành 403.</summary>
public class ForbiddenException(string message) : DomainException(message);
