using System.Buffers.Text;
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

    private record QrBody(Guid EventId, long IssuedAt);

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public QrPayload Generate(Guid eventId)
    {
        var issued = clock.GetUtcNow();
        var bodyObj = new QrBody(eventId, issued.ToUnixTimeSeconds());
        var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(bodyObj, JsonOptions);
        var body = Base64Url.EncodeToString(jsonBytes);
        var signature = Base64Url.EncodeToString(Sign(body));
        return new QrPayload($"{body}.{signature}", issued.UtcDateTime + Lifetime);
    }

    public QrValidation Validate(string payload, out Guid eventId)
    {
        eventId = Guid.Empty;
        if (string.IsNullOrWhiteSpace(payload))
            return QrValidation.Invalid;

        var parts = payload.Split('.');
        if (parts.Length != 2 || string.IsNullOrEmpty(parts[0]) || string.IsNullOrEmpty(parts[1]))
            return QrValidation.Invalid;

        try
        {
            var body = parts[0];
            var providedSig = Base64Url.DecodeFromChars(parts[1]);
            var expectedSig = Sign(body);

            // Kiểm tra CHỮ KÝ trước khi đọc payload và hạn dùng
            if (!CryptographicOperations.FixedTimeEquals(providedSig, expectedSig))
                return QrValidation.Invalid;

            var jsonBytes = Base64Url.DecodeFromChars(body);
            var bodyObj = JsonSerializer.Deserialize<QrBody>(jsonBytes, JsonOptions);
            if (bodyObj is null || bodyObj.EventId == Guid.Empty)
                return QrValidation.Invalid;

            var issuedAt = DateTimeOffset.FromUnixTimeSeconds(bodyObj.IssuedAt);
            if (clock.GetUtcNow() - issuedAt > Lifetime)
                return QrValidation.Expired;

            eventId = bodyObj.EventId;
            return QrValidation.Valid;
        }
        catch (Exception ex) when (ex is FormatException or JsonException or ArgumentOutOfRangeException)
        {
            return QrValidation.Invalid;
        }
    }

    private byte[] Sign(string body)
    {
        var secret = config["QrSettings:Secret"];
        if (string.IsNullOrEmpty(secret))
            secret = config["JwtSettings:Secret"];

        if (string.IsNullOrEmpty(secret))
            throw new InvalidOperationException("Thiếu QrSettings:Secret hoặc JwtSettings:Secret.");

        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var bodyBytes = Encoding.UTF8.GetBytes(body);
        return HMACSHA256.HashData(keyBytes, bodyBytes);
    }
}
