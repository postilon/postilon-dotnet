using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Postilon;

/// <summary>Checks that a webhook request comes from Postilon.</summary>
public static class Webhook
{
    /// <summary>Checks the <c>X-Postilon-Signature</c> header of a webhook request, <c>t=&lt;unix&gt;,v1=&lt;hex&gt;</c>,
    /// where <c>v1</c> is the HMAC-SHA256 of <c>"&lt;t&gt;.&lt;raw body&gt;"</c> keyed with the endpoint's signing
    /// secret. Pass the body exactly as received, before any JSON parsing. Returns false, never throws, for a
    /// missing or malformed header, a wrong signature or a timestamp further than <paramref name="tolerance"/>
    /// (5 minutes) from now.</summary>
    public static bool VerifySignature(byte[]? rawBody, string? header, string? secret, TimeSpan? tolerance = null)
    {
        if (rawBody is null || header is null || string.IsNullOrEmpty(secret))
        {
            return false;
        }
        var parts = header.Split(',', StringSplitOptions.TrimEntries);
        var timestamp = parts.LastOrDefault(p => p.StartsWith("t=", StringComparison.Ordinal))?[2..];
        if (!uint.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
            || Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - seconds) > (tolerance ?? TimeSpan.FromMinutes(5)).TotalSeconds)
        {
            return false;
        }
        byte[] signed = [.. Encoding.ASCII.GetBytes(timestamp + "."), .. rawBody];
        var expected = Encoding.ASCII.GetBytes(Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), signed)));
        var valid = false;
        foreach (var part in parts.Where(p => p.StartsWith("v1=", StringComparison.Ordinal)))
        {
            valid |= CryptographicOperations.FixedTimeEquals(expected, Encoding.UTF8.GetBytes(part[3..].ToUpperInvariant()));
        }
        return valid;
    }
}
