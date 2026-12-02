using System.Net;
using System.Reflection;
using System.Text.Json;
using Sendly.Exceptions;
using Sendly.Resources;
using Sendly.Tests.Fixtures;
using Xunit;

namespace Sendly.Tests;

public class EmbedResourceTests : IDisposable
{
    private const string SessionJson = @"{
        ""object"": ""embed_session"",
        ""id"": ""embs_0123456789abcdef0123456789abcdef"",
        ""token"": ""emb_payload.signature"",
        ""workspaceId"": ""ws_1"",
        ""components"": [""conversation""],
        ""allowedOrigins"": [""https://crm.example.com""],
        ""contactPhone"": ""+15555550123"",
        ""readOnly"": false,
        ""theme"": { ""accentColor"": ""#2563eb"", ""appearance"": ""system"", ""radius"": ""md"" },
        ""urls"": { ""conversation"": ""https://sendly.live/embed/conversation?token=emb_payload.signature"" },
        ""testMode"": false,
        ""expiresAt"": ""2026-12-01T18:15:00.000Z"",
        ""createdAt"": ""2026-12-01T18:00:00.000Z""
    }";

    private readonly MockHttpMessageHandler _mockHandler;
    private readonly HttpClient _httpClient;
    private readonly SendlyClient _client;

    public EmbedResourceTests()
    {
        _mockHandler = new MockHttpMessageHandler();
        _httpClient = new HttpClient(_mockHandler)
        {
            BaseAddress = new Uri("https://api.test.com")
        };

        _client = new SendlyClient("test_api_key", new SendlyClientOptions { MaxRetries = 0 });
        var httpClientField = typeof(SendlyClient).GetField("_httpClient", BindingFlags.NonPublic | BindingFlags.Instance);
        httpClientField?.SetValue(_client, _httpClient);
    }

    public void Dispose()
    {
        _client?.Dispose();
        _httpClient?.Dispose();
        _mockHandler?.Dispose();
    }

    [Fact]
    public async Task CreateSessionAsync_PostsCamelCaseBodyAndMapsTheSession()
    {
        _mockHandler.QueueResponse(HttpStatusCode.Created, SessionJson);

        var session = await _client.Embed.CreateSessionAsync(new CreateEmbedSessionRequest
        {
            Components = { EmbedComponent.Conversation },
            AllowedOrigins = { "https://crm.example.com" },
            ContactPhone = "+15555550123",
            ExpiresInMinutes = 30,
            Theme = new EmbedThemeInput { AccentColor = "#2563eb" },
        });

        var request = _mockHandler.LastRequest!;
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("https://api.test.com/embed/sessions", request.RequestUri!.ToString());

        using var doc = JsonDocument.Parse(await request.Content!.ReadAsStringAsync());
        var body = doc.RootElement;
        Assert.Equal("conversation", body.GetProperty("components")[0].GetString());
        Assert.Equal("https://crm.example.com", body.GetProperty("allowedOrigins")[0].GetString());
        Assert.Equal("+15555550123", body.GetProperty("contactPhone").GetString());
        Assert.Equal(30, body.GetProperty("expiresInMinutes").GetInt32());
        Assert.Equal("#2563eb", body.GetProperty("theme").GetProperty("accentColor").GetString());
        Assert.False(body.GetProperty("theme").TryGetProperty("appearance", out _));
        Assert.False(body.TryGetProperty("workspaceId", out _));
        Assert.False(body.TryGetProperty("readOnly", out _));

        Assert.Equal("embs_0123456789abcdef0123456789abcdef", session.Id);
        Assert.Equal("emb_payload.signature", session.Token);
        Assert.Equal("ws_1", session.WorkspaceId);
        Assert.Equal("#2563eb", session.Theme.AccentColor);
        Assert.EndsWith("token=emb_payload.signature", session.Urls[EmbedComponent.Conversation]);
        Assert.False(session.ReadOnly);
        Assert.False(session.TestMode);
    }

    [Fact]
    public async Task CreateSessionAsync_ValidatesBeforeCallingTheApi()
    {
        await Assert.ThrowsAsync<ValidationException>(() => _client.Embed.CreateSessionAsync(null!));
        await Assert.ThrowsAsync<ValidationException>(() => _client.Embed.CreateSessionAsync(
            new CreateEmbedSessionRequest { AllowedOrigins = { "https://crm.example.com" } }));
        await Assert.ThrowsAsync<ValidationException>(() => _client.Embed.CreateSessionAsync(
            new CreateEmbedSessionRequest { Components = { EmbedComponent.Inbox } }));
        await Assert.ThrowsAsync<ValidationException>(() => _client.Embed.CreateSessionAsync(
            new CreateEmbedSessionRequest
            {
                Components = { EmbedComponent.Conversation },
                AllowedOrigins = { "https://crm.example.com" },
            }));
        Assert.Null(_mockHandler.LastRequest);
    }

    [Fact]
    public async Task CreateSessionAsync_On404EmbedNotEnabled_ThrowsNotFoundExceptionWithCode()
    {
        _mockHandler.QueueResponse(HttpStatusCode.NotFound,
            @"{""error"": ""embed_not_enabled"", ""message"": ""Embedded components are not enabled for your account.""}");

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _client.Embed.CreateSessionAsync(
            new CreateEmbedSessionRequest
            {
                Components = { EmbedComponent.Inbox },
                AllowedOrigins = { "https://crm.example.com" },
                ReadOnly = true,
            }));

        Assert.Equal(EmbedErrorCode.EmbedNotEnabled, exception.ApiErrorCode);
    }
}
