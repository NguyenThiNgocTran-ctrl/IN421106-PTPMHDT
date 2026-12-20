namespace EduHub.Ch01.Domain;

/// <summary>Ghi nhận sự hiện diện thực tế của một Registration (quan hệ 1–1).</summary>
public class CheckIn
{
    public static class Methods
    {
        public const string Manual = "Manual";
        public const string QrCode = "QrCode";
    }

    public Guid Id { get; private set; }
    public Guid RegistrationId { get; private set; }
    public DateTime CheckedInAt { get; private set; }
    public string Method { get; private set; }

    private CheckIn(Guid registrationId, string method)
    {
        Id = Guid.NewGuid();
        RegistrationId = registrationId;
        CheckedInAt = DateTime.UtcNow;
        Method = method;
    }

    public static CheckIn Create(Registration registration, string method)
    {
        if (registration is null)
            throw new ArgumentNullException(nameof(registration), "Phiếu đăng ký không được null.");

        if (registration.Status != Registration.Statuses.Confirmed)
            throw new InvalidOperationException($"Chỉ cho phép check-in khi phiếu ở trạng thái '{Registration.Statuses.Confirmed}' (hiện tại: '{registration.Status}').");

        if (method != Methods.Manual && method != Methods.QrCode)
            throw new ArgumentException($"Phương thức check-in phải là '{Methods.Manual}' hoặc '{Methods.QrCode}'.", nameof(method));

        return new CheckIn(registration.Id, method);
    }

    public string Summary() =>
        $"CheckIn {Id} | Registration: {RegistrationId} | Method: {Method} | At: {CheckedInAt:yyyy-MM-dd HH:mm:ss} UTC";
}