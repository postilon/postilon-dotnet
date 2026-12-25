using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Postilon.Resources;

namespace Postilon;

/// <summary>Client for the Postilon API. Fields have the API's own names, given as an anonymous object, a
/// dictionary or a class of yours (<c>ReplyTo</c> is sent as <c>reply_to</c>), and methods return the JSON
/// answer as a <see cref="JsonObject"/>. An error answered by the API is thrown as a
/// <see cref="PostilonException"/>, a network failure as an <see cref="HttpRequestException"/>. Make one
/// client and share it between threads.</summary>
/// <example><code>
/// var postilon = new PostilonClient(Environment.GetEnvironmentVariable("POSTILON_API_KEY")!);
/// await postilon.Emails.SendAsync(new
/// {
///     from = "hello@acme.com", to = "jane@example.com", subject = "Hi", text = "Hello",
/// });
/// </code></example>
public sealed class PostilonClient
{
    /// <summary>This library's version.</summary>
    public const string Version = "1.2.0";

    /// <summary>The API's address.</summary>
    public const string DefaultBaseUrl = "https://api.postilon.com";

    private static readonly HttpClient Shared = new(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) })
    {
        Timeout = TimeSpan.FromSeconds(30),
    };

    // JSON is sent as UTF-8 and never put in a page, so only what JSON itself needs is escaped.
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly string apiKey;
    private readonly string baseUrl;
    private readonly HttpClient http;

    /// <summary>A client with a <c>ps_live_…</c> or <c>ps_test_…</c> key. Without <paramref name="httpClient"/>,
    /// all clients share one with a timeout of 30 seconds.</summary>
    public PostilonClient(string apiKey, HttpClient? httpClient = null, string baseUrl = DefaultBaseUrl)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new ArgumentException("An API key is required (ps_live_… or ps_test_…).", nameof(apiKey));
        }
        this.apiKey = apiKey;
        this.baseUrl = baseUrl.TrimEnd('/');
        http = httpClient ?? Shared;
        Analytics = new Analytics(this);
        ApiKeys = new ApiKeys(this);
        Automations = new Automations(this);
        Broadcasts = new Broadcasts(this);
        ContactProperties = new ContactProperties(this);
        Contacts = new Contacts(this);
        Credits = new Credits(this);
        Domains = new Domains(this);
        Emails = new Emails(this);
        Events = new Events(this);
        Forms = new Forms(this);
        ForwardingRules = new ForwardingRules(this);
        Inbound = new Inbound(this);
        Inboxes = new Inboxes(this);
        Marketing = new Marketing(this);
        Segments = new Segments(this);
        Streams = new Streams(this);
        Suppressions = new Suppressions(this);
        Templates = new Templates(this);
        Topics = new Topics(this);
        Files = new UploadedFiles(this);
        Webhooks = new Webhooks(this);
        Workspaces = new Workspaces(this);
    }

    /// <summary>The workspace's sending numbers.</summary>
    public Analytics Analytics { get; }

    /// <summary>API keys of the workspace. A key cannot create one that may do more than itself.</summary>
    public ApiKeys ApiKeys { get; }

    /// <summary>Emails sent on their own when an event, segment or property change starts a run
    /// (<see href="https://postilon.com/docs/automations"/>).</summary>
    public Automations Automations { get; }

    /// <summary>Marketing email to a segment of contacts
    /// (<see href="https://postilon.com/docs/broadcasts"/>).</summary>
    public Broadcasts Broadcasts { get; }

    /// <summary>The workspace's own contact fields
    /// (<see href="https://postilon.com/docs/audience#properties"/>).</summary>
    public ContactProperties ContactProperties { get; }

    /// <summary>The people broadcasts go to (<see href="https://postilon.com/docs/audience"/>). A contact is
    /// named by its ID or its email address.</summary>
    public Contacts Contacts { get; }

    /// <summary>The workspace's credits. Credits are bought in the dashboard.</summary>
    public Credits Credits { get; }

    /// <summary>The domains email is sent from.</summary>
    public Domains Domains { get; }

    /// <summary>Sending email, and the emails sent.</summary>
    public Emails Emails { get; }

    /// <summary>Custom events that start automations (<see href="https://postilon.com/docs/automations"/>). An
    /// event is named by its ID or name.</summary>
    public Events Events { get; }

    /// <summary>Signup forms that add people to the Audience
    /// (<see href="https://postilon.com/docs/forms"/>).</summary>
    public Forms Forms { get; }

    /// <summary>Rules that forward received email (<see href="https://postilon.com/docs/inbound#forwarding"/>).
    /// Changing them needs a live key.</summary>
    public ForwardingRules ForwardingRules { get; }

    /// <summary>Email received on an inbound domain
    /// (<see href="https://postilon.com/docs/inbound"/>).</summary>
    public Inbound Inbound { get; }

    /// <summary>Mailboxes on an inbound domain, with threads to read, label and answer
    /// (<see href="https://postilon.com/docs/inboxes"/>). <c>inboxId</c> is the inbox's ID (<c>ibx_…</c>) or
    /// its address.</summary>
    public Inboxes Inboxes { get; }

    /// <summary>The marketing plan's usage, and the settings broadcasts share.</summary>
    public Marketing Marketing { get; }

    /// <summary>Groups of contacts that broadcasts go to
    /// (<see href="https://postilon.com/docs/audience#segments"/>).</summary>
    public Segments Segments { get; }

    /// <summary>Sending streams keep kinds of email apart, such as receipts and password resets, each with its
    /// own suppressions. <c>transactional</c> is the default stream and cannot be changed or deleted.</summary>
    public Streams Streams { get; }

    /// <summary>Addresses that are not sent to, such as after a bounce.</summary>
    public Suppressions Suppressions { get; }

    /// <summary>Templates with a draft and published versions.</summary>
    public Templates Templates { get; }

    /// <summary>The kinds of email contacts subscribe to or leave
    /// (<see href="https://postilon.com/docs/audience#topics"/>).</summary>
    public Topics Topics { get; }

    /// <summary>Files to attach to many emails.</summary>
    public UploadedFiles Files { get; }

    /// <summary>Endpoints that events are sent to, and their deliveries.</summary>
    public Webhooks Webhooks { get; }

    /// <summary>The workspace of the API key.</summary>
    public Workspaces Workspaces { get; }

    internal async Task<JsonObject> JsonAsync(
        HttpMethod verb, string path, object? body, IEnumerable<KeyValuePair<string, string?>>? headers, CancellationToken cancellationToken)
    {
        using var request = Request(verb, path, null);
        if (body is HttpContent content)
        {
            request.Content = content;
        }
        else if (body is not null)
        {
            request.Content = new StringContent(ToJson(body), Encoding.UTF8, "application/json");
        }
        foreach (var (name, value) in headers ?? [])
        {
            if (!string.IsNullOrEmpty(value))
            {
                request.Headers.Add(name, value);
            }
        }
        return ToObject(await SendAsync(request, cancellationToken).ConfigureAwait(false));
    }

    internal async Task<JsonObject> FetchAsync(string path, object? filter, CancellationToken cancellationToken) =>
        ToObject(await DownloadAsync(path, filter, cancellationToken).ConfigureAwait(false));

    internal async Task<byte[]> DownloadAsync(string path, object? filter, CancellationToken cancellationToken)
    {
        using var request = Request(HttpMethod.Get, path, filter);
        return await SendAsync(request, cancellationToken).ConfigureAwait(false);
    }

    internal static string ToJson(object value) => JsonSerializer.Serialize(value, Json);

    private HttpRequestMessage Request(HttpMethod verb, string path, object? filter)
    {
        var query = new StringBuilder();
        if (filter is not null)
        {
            foreach (var (name, value) in JsonSerializer.SerializeToNode(filter, Json)!.AsObject())
            {
                if (value is not null) // text, a number, or true and false
                {
                    query.Append(query.Length == 0 ? '?' : '&').Append(Uri.EscapeDataString(name)).Append('=').Append(Uri.EscapeDataString(value.ToString()));
                }
            }
        }
        var request = new HttpRequestMessage(verb, baseUrl + path + query);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Headers.Accept.ParseAdd("application/json");
        request.Headers.UserAgent.ParseAdd("postilon-dotnet/" + Version);
        return request;
    }

    private async Task<byte[]> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var response = await http.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var body = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
        return response.IsSuccessStatusCode ? body : throw PostilonException.From(response, body);
    }

    private static JsonObject ToObject(byte[] body)
    {
        try
        {
            if (JsonNode.Parse(body) is JsonObject answer)
            {
                return answer;
            }
        }
        catch (JsonException)
        {
            // Not JSON, such as a proxy's page.
        }
        throw new PostilonException(200, "http_error", "The answer is not a JSON object", null);
    }
}
