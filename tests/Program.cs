// The library's tests, which need nothing but the .NET SDK: `dotnet run --project tests` runs them
// against a handler that records each request and gives the answer the test sets.
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Postilon;
using Postilon.Resources;

var (ran, failed) = (0, 0);
foreach (var test in typeof(Checks).GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.DeclaredOnly))
{
    ran++;
    try
    {
        await (Task)test.Invoke(null, [new Api()])!;
    }
    catch (Exception e)
    {
        failed++;
        Console.Error.WriteLine($"FAILED {test.Name}\n{(e as TargetInvocationException)?.InnerException ?? e}");
    }
}
Console.WriteLine($"{ran} tests, {failed} failed");
return failed == 0 && ran > 0 ? 0 : 1;

sealed record Call(string Verb, string Path, HttpRequestMessage Request, string? ContentType, string Body)
{
    public string? Header(string name) => Request.Headers.TryGetValues(name, out var values) ? string.Join(",", values) : null;
}

sealed class Api : HttpMessageHandler
{
    public readonly List<Call> Calls = [];
    public readonly PostilonClient Client;
    public HttpStatusCode Status = HttpStatusCode.OK;
    public byte[] Answer = "{}"u8.ToArray();
    public string? RateLimitReset;
    public Exception? Failure;

    public Api() => Client = new PostilonClient("ps_test_abc123", new HttpClient(this), "http://api.test/");

    public Call Last => Calls[^1];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var body = request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);
        Calls.Add(new(request.Method.Method, request.RequestUri!.PathAndQuery, request, request.Content?.Headers.ContentType?.ToString(), body));
        if (Failure is not null)
        {
            throw Failure;
        }
        var response = new HttpResponseMessage(Status) { Content = new ByteArrayContent(Answer) };
        if (RateLimitReset is not null)
        {
            response.Headers.Add("X-RateLimit-Reset", RateLimitReset);
        }
        return response;
    }
}

static class Checks
{
    static void Equal<T>(T want, T got)
    {
        if (!EqualityComparer<T>.Default.Equals(want, got))
        {
            throw new InvalidOperationException($"\nwant {want}\ngot  {got}");
        }
    }

    static async Task<T> Fails<T>(Func<Task> action) where T : Exception
    {
        try
        {
            await action();
        }
        catch (T e)
        {
            return e;
        }
        throw new InvalidOperationException($"no {typeof(T).Name}");
    }

    /// <summary>Calls every method with its parameters' names as the values, and compares the requests with requests.txt.</summary>
    public static async Task EveryMethodMakesItsRequest(Api api)
    {
        var got = new List<string>();
        foreach (var resource in typeof(PostilonClient).GetProperties().Where(p => p.PropertyType.IsSubclassOf(typeof(Resource))))
        {
            foreach (var method in resource.PropertyType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                var values = method.GetParameters().Select(p => p switch
                {
                    { Name: "filter" } => new { limit = 5 },
                    { ParameterType.Name: "Int32" } => 2,
                    { ParameterType.Name: "Byte[]" } => "a"u8.ToArray(),
                    { ParameterType.Name: "CancellationToken" } => CancellationToken.None,
                    { ParameterType.Name: "IEnumerable`1" } => new[] { "a@example.com" },
                    { ParameterType.Name: "Object" } => new { x = 1 },
                    _ => (object)p.Name!,
                }).ToArray();
                await (Task)method.Invoke(resource.GetValue(api.Client), values)!;
                var body = api.Last.ContentType?.StartsWith("multipart/", StringComparison.Ordinal) == true ? "(form)" : api.Last.Body;
                got.Add($"{resource.Name}.{method.Name}: {api.Last.Verb} {api.Last.Path} {body}".TrimEnd());
            }
        }
        var want = await File.ReadAllLinesAsync(Path.Combine(AppContext.BaseDirectory, "requests.txt"));
        Equal(string.Join("\n", want), string.Join("\n", got.Order(StringComparer.Ordinal)));
    }

    public static async Task SendMakesAJsonRequest(Api api)
    {
        api.Status = HttpStatusCode.Accepted;
        api.Answer = """{"id":"msg_1","status":"queued"}"""u8.ToArray();
        var email = await api.Client.Emails.SendAsync(
            new { from = "Acme <a@acme.com>", to = new[] { "b@example.com" }, subject = "Grüße 🎉", template_id = "tmpl_1" }, "order-1");

        Equal("msg_1", (string?)email["id"]);
        Equal("POST /v1/emails", $"{api.Last.Verb} {api.Last.Path}");
        Equal("Bearer ps_test_abc123", api.Last.Header("Authorization"));
        Equal("application/json; charset=utf-8", api.Last.ContentType);
        Equal("postilon-dotnet/" + PostilonClient.Version, api.Last.Header("User-Agent"));
        Equal("order-1", api.Last.Header("Idempotency-Key"));
        // The API's own text is compared as JSON: an emoji may be sent as an escape.
        Equal("""{"from":"Acme <a@acme.com>","to":["b@example.com"],"subject":"Grüße 🎉","template_id":"tmpl_1"}""", Plain(api.Last.Body));
    }

    static string Plain(string json) => json.Replace("\\uD83C\\uDF89", "🎉", StringComparison.Ordinal);

    sealed record Message(string From, string ReplyTo, DateTimeOffset ScheduledAt, byte[] Content);

    public static async Task FieldsCanBeAClassADictionaryOrJson(Api api)
    {
        await api.Client.Emails.SendAsync(new Message("a@acme.com", "b@acme.com", new(2026, 12, 24, 9, 0, 0, TimeSpan.FromHours(7)), [1, 2, 3]));
        Equal("""{"from":"a@acme.com","reply_to":"b@acme.com","scheduled_at":"2026-12-24T09:00:00+07:00","content":"AQID"}""", api.Last.Body);
        await api.Client.Contacts.UpdateAsync("con_1", new { properties = new Dictionary<string, object?> { ["PlanName"] = "pro", ["old"] = null } });
        Equal("""{"properties":{"PlanName":"pro","old":null}}""", api.Last.Body);
        await api.Client.Emails.SendAsync(new JsonObject { ["replyTo"] = "x" });
        Equal("""{"replyTo":"x"}""", api.Last.Body);
    }

    public static async Task HeadersAreSentOnlyWhenGiven(Api api)
    {
        await api.Client.Emails.SendBatchAsync(new[] { new { to = "b@example.com" } }, "batch-1", "permissive");
        Equal("""[{"to":"b@example.com"}]""", api.Last.Body);
        Equal("batch-1", api.Last.Header("Idempotency-Key"));
        Equal("permissive", api.Last.Header("X-Batch-Validation"));
        await api.Client.Emails.SendBatchAsync(new { batch = new[] { new { to = "b@example.com" } } }, "");
        Equal(null, api.Last.Header("Idempotency-Key"));
        Equal(null, api.Last.Header("X-Batch-Validation"));
        foreach (var send in new Func<string, Task>[]
        {
            key => api.Client.Events.SendAsync(new { }, key),
            key => api.Client.Inbound.ForwardAsync("inb_1", new { }, key),
            key => api.Client.Inboxes.SendAsync("ibx_1", new { }, key),
            key => api.Client.Inboxes.ReplyAsync("ibx_1", "thr_1", "inb_1", new { }, key),
            key => api.Client.Inboxes.ForwardAsync("ibx_1", "thr_1", "inb_1", new { }, key),
        })
        {
            await send("k1");
            Equal("k1", api.Last.Header("Idempotency-Key"));
        }
    }

    public static async Task FiltersAreEscapedAndNullIsLeftOut(Api api)
    {
        await api.Client.Emails.ListAsync(new { status = "bounced", q = "jane doe&x", stream = (string?)null, limit = 50, read = true });
        Equal("/v1/emails?status=bounced&q=jane%20doe%26x&limit=50&read=true", api.Last.Path);
        Equal(null, api.Last.ContentType);
    }

    public static async Task IdsAreEscapedAndRequired(Api api)
    {
        await api.Client.Contacts.GetAsync("jane+a/b c@example.com");
        Equal("/v1/contacts/jane%2Ba%2Fb%20c%40example.com", api.Last.Path);
        await Fails<ArgumentException>(() => api.Client.Contacts.DeleteAsync(null!));
        await Fails<ArgumentException>(() => api.Client.Contacts.DeleteAsync(""));
        Equal(1, api.Calls.Count);
    }

    public static async Task TextAndBytesComeAsTheyAre(Api api)
    {
        api.Answer = [0, 0xFF, (byte)'%', (byte)'P'];
        Equal("00FF2550", Convert.ToHexString(await api.Client.Inbound.RawAsync("inb_1")));
        api.Answer = Encoding.UTF8.GetBytes("id,subject\nmsg_1,Grüße\n");
        Equal("id,subject\nmsg_1,Grüße\n", await api.Client.Emails.ExportCsvAsync());
    }

    public static async Task ImportSendsTheCsvAsAFile(Api api)
    {
        await api.Client.Contacts.ImportCsvAsync(
            "Email\njané@example.com\n"u8.ToArray(), new { column_map = new { email = "Email" }, on_conflict = "skip", segments = (object?)null });
        Equal(true, api.Last.ContentType!.StartsWith("multipart/form-data; boundary=", StringComparison.Ordinal));
        Equal(true, api.Last.Body.Contains("name=on_conflict\r\n\r\nskip\r\n", StringComparison.Ordinal));
        Equal(true, api.Last.Body.Contains("name=file; filename=contacts.csv", StringComparison.Ordinal));
        Equal(true, api.Last.Body.Contains("\r\n\r\nEmail\njané@example.com\n\r\n--", StringComparison.Ordinal));
        Equal(false, api.Last.Body.Contains("segments", StringComparison.Ordinal));
    }

    public static async Task ErrorsHaveACode(Api api)
    {
        api.Status = HttpStatusCode.Forbidden;
        api.Answer = """{"error":{"code":"domain_not_verified","message":"Verify acme.com first."}}"""u8.ToArray();
        var error = await Fails<PostilonException>(() => api.Client.Emails.SendAsync(new { }));
        Equal((403, "domain_not_verified", "Verify acme.com first."), (error.Status, error.Code, error.Message));
        Equal(null, error.RateLimitReset);

        api.Status = HttpStatusCode.TooManyRequests;
        api.RateLimitReset = "1798067830";
        api.Answer = """{"error":{"code":"rate_limit_exceeded","message":"Slow down."}}"""u8.ToArray();
        error = await Fails<PostilonException>(() => api.Client.Emails.ListAsync());
        Equal(DateTimeOffset.FromUnixTimeSeconds(1798067830), error.RateLimitReset);

        foreach (var page in new[] { "<html>", "[]", "{}", """{"error":"no"}""", """{"error":{"code":1}}""", "" })
        {
            api.Status = HttpStatusCode.BadGateway;
            api.Answer = Encoding.UTF8.GetBytes(page);
            error = await Fails<PostilonException>(() => api.Client.Emails.ListAsync());
            Equal((502, "http_error", "HTTP 502"), (error.Status, error.Code, error.Message));
        }
        api.Status = HttpStatusCode.OK;
        api.Answer = "<html>"u8.ToArray();
        Equal("http_error", (await Fails<PostilonException>(() => api.Client.Emails.ListAsync())).Code);
    }

    public static async Task NetworkFailuresAndCancellationPassThrough(Api api)
    {
        api.Failure = new HttpRequestException("refused");
        await Fails<HttpRequestException>(() => api.Client.Emails.ListAsync());
        await Fails<OperationCanceledException>(() => api.Client.Emails.ListAsync(cancellationToken: new CancellationToken(true)));
        Equal(1, api.Calls.Count); // never sent again by itself
    }

    public static async Task TheKeyIsRequired(Api api)
    {
        await Fails<ArgumentException>(() => Task.FromResult(new PostilonClient("")));
        await Fails<ArgumentException>(() => Task.FromResult(new PostilonClient(null!)));
    }

    public static Task TheVersionIsThePackages(Api api)
    {
        Equal(PostilonClient.Version, typeof(PostilonClient).Assembly.GetName().Version!.ToString(3));
        return Task.CompletedTask;
    }

    public static Task SignaturesAreVerified(Api api)
    {
        const string secret = "whsec_test";
        var body = """{"type":"email.bounced","data":{"subject":"Grüße"}}"""u8.ToArray();
        string Sign(long t, string key = secret) =>
            Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(key), Encoding.ASCII.GetBytes($"{t}.").Concat(body).ToArray())).ToLowerInvariant();
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var good = $"t={now},v1={Sign(now)}";

        Equal(true, Webhook.VerifySignature(body, good, secret));
        Equal(true, Webhook.VerifySignature(body, $"t={now}, v1={Sign(now, "old")}, v1={Sign(now)}", secret));
        Equal(false, Webhook.VerifySignature("{}"u8.ToArray(), good, secret));
        Equal(false, Webhook.VerifySignature(body, good, "whsec_other"));
        Equal(false, Webhook.VerifySignature(body, $"t={now - 400},v1={Sign(now - 400)}", secret));
        Equal(true, Webhook.VerifySignature(body, $"t={now - 400},v1={Sign(now - 400)}", secret, TimeSpan.FromMinutes(10)));
        foreach (var bad in new[] { null, "", "t=", "v1=abc", $"t={now}", $"t=-1,v1={Sign(now)}", $"t=99999999999999999999,v1={Sign(now)}", $"t={now},v1=é" })
        {
            Equal(false, Webhook.VerifySignature(body, bad, secret));
        }
        Equal(false, Webhook.VerifySignature(null, good, secret));
        Equal(false, Webhook.VerifySignature(body, good, ""));
        return Task.CompletedTask;
    }
}
