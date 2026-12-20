using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using EduHub.Application.CheckIns;
using Microsoft.Extensions.Configuration;

namespace EduHub.Infrastructure.Auth;

/// <summary>
/// Payload QR = base64url(json{eventId, issuedAt}) + "." + base64url(HMAC-SHA256).
/// Sống 15 phút. Ký bằng QrSettings:Secret (nếu không có thì dùng JwtSettings:Secret).
/// </summary>
public class QrTokenService(IConfiguration config, TimeProvider clock) : IQrTokenService
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);

    private byte[] GetSecretBytes()
    {
        var secret = config["QrSettings:Secret"];
        if (string.IsNullOrWhiteSpace(secret))
            secret = config["JwtSettings:Secret"];

        if (string.IsNullOrWhiteSpace(secret))
            throw new InvalidOperationException("Missing QrSettings:Secret or JwtSettings:Secret configuration.");

        return Encoding.UTF8.GetBytes(secret);
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');

    private static byte[] Base64UrlDecode(string input)
    {
        var s = input.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
        }
        return Convert.FromBase64String(s);
    }

    public QrPayload Generate(Guid eventId)
    {
        // TODO 4.1: issued = clock.GetUtcNow(); tạo JSON { eventId, issuedAt (giây Unix) }
        var issued = clock.GetUtcNow();
        var data = new QrData(eventId, issued.ToUnixTimeSeconds());
        var jsonBytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(data));

        // TODO 4.2: body = base64url(JSON); chữ ký = HMACSHA256(secret, body); payload = body + "." + chữ ký
        var body = Base64UrlEncode(jsonBytes);
        var signatureBytes = HMACSHA256.HashData(GetSecretBytes(), Encoding.UTF8.GetBytes(body));
        var signature = Base64UrlEncode(signatureBytes);
        var payload = $"{body}.{signature}";

        // TODO 4.3: trả QrPayload(payload, issued + Lifetime)
        return new QrPayload(payload, (issued + Lifetime).UtcDateTime);
    }

    public QrValidation Validate(string payload, out Guid eventId)
    {
        eventId = Guid.Empty;

        // TODO 4.4: tách payload thành 2 phần; sai định dạng => QrValidation.Invalid
        if (string.IsNullOrWhiteSpace(payload))
            return QrValidation.Invalid;

        var parts = payload.Split('.');
        if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
            return QrValidation.Invalid;

        var body = parts[0];
        var providedSigStr = parts[1];

        try
        {
            // TODO 4.5: kiểm tra CHỮ KÝ trước (CryptographicOperations.FixedTimeEquals); sai => Invalid
            var expectedSig = HMACSHA256.HashData(GetSecretBytes(), Encoding.UTF8.GetBytes(body));
            var providedSig = Base64UrlDecode(providedSigStr);

            if (!CryptographicOperations.FixedTimeEquals(expectedSig, providedSig))
                return QrValidation.Invalid;

            // TODO 4.6: đọc eventId + issuedAt; quá 15 phút => QrValidation.Expired; còn hạn => Valid
            var jsonBytes = Base64UrlDecode(body);
            var data = JsonSerializer.Deserialize<QrData>(jsonBytes);
            if (data is null || data.EventId == Guid.Empty)
                return QrValidation.Invalid;

            eventId = data.EventId;
            var issuedAt = DateTimeOffset.FromUnixTimeSeconds(data.IssuedAt);
            var now = clock.GetUtcNow();

            if (now > issuedAt + Lifetime)
                return QrValidation.Expired;

            return QrValidation.Valid;
        }
        catch (Exception ex) when (ex is FormatException or JsonException or ArgumentOutOfRangeException)
        {
            return QrValidation.Invalid;
        }
    }

    private sealed record QrData(Guid EventId, long IssuedAt);
}