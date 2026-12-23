using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Postilon;

/// <summary>An error answered by the Postilon API: a code and a message with an HTTP status. The codes are
/// at <see href="https://postilon.com/docs/errors"/>.</summary>
public sealed class PostilonException : Exception
{
    internal PostilonException(int status, string code, string message, DateTimeOffset? rateLimitReset) : base(message)
    {
        Status = status;
        Code = code;
        RateLimitReset = rateLimitReset;
    }

    /// <summary>The HTTP status, such as 403.</summary>
    public int Status { get; }

    /// <summary>The error's code, such as <c>domain_not_verified</c>; <c>http_error</c> when the answer was
    /// not a Postilon error.</summary>
    public string Code { get; }

    /// <summary>For <c>429 rate_limit_exceeded</c>: when the rate limit window resets, to try again after.
    /// Null otherwise.</summary>
    public DateTimeOffset? RateLimitReset { get; }

    internal static PostilonException From(HttpResponseMessage response, byte[] body)
    {
        var status = (int)response.StatusCode;
        var (code, message) = ("http_error", $"HTTP {status}");
        try
        {
            if (JsonNode.Parse(body) is JsonObject answer && answer["error"] is JsonObject error
                && error["code"] is JsonValue c && c.TryGetValue(out string? text))
            {
                code = text;
                if (error["message"] is JsonValue m && m.TryGetValue(out string? words) && words.Length > 0)
                {
                    message = words;
                }
            }
        }
        catch (JsonException)
        {
            // Not JSON, such as a proxy's error page.
        }
        DateTimeOffset? reset = null;
        if (code == "rate_limit_exceeded" && response.Headers.TryGetValues("X-RateLimit-Reset", out var values)
            && uint.TryParse(values.First(), NumberStyles.None, CultureInfo.InvariantCulture, out var seconds))
        {
            reset = DateTimeOffset.FromUnixTimeSeconds(seconds);
        }
        return new PostilonException(status, code, message, reset);
    }
}
