using System.Net;
using System.Reflection;
using System.Text.Json;
using Sendly.Exceptions;
using Sendly.Models;
using Sendly.Resources;
using Sendly.Tests.Fixtures;
using Xunit;

namespace Sendly.Tests;

/// <summary>
/// Tests for call forwarding on voice numbers.
/// </summary>
public class VoiceForwardingTests : IDisposable
{
    private const string NumberId = "5f0c1c2e-2a44-4d4b-9d51-0a9b0f6f4a11";
    private const string PhoneNumber = "+15555550188";
    private const string EncodedPhoneNumber = "%2B15555550188";

    private const string ForwardingJson = @"{
        ""object"": ""voice_forwarding"",
        ""numberId"": ""5f0c1c2e-2a44-4d4b-9d51-0a9b0f6f4a11"",
        ""phoneNumber"": ""+15555550188"",
        ""active"": true,
        ""forwardTo"": ""+15555550199"",
        ""ringTimeoutSecs"": 20,
        ""callerId"": ""caller"",
        ""voicemail"": { ""enabled"": true, ""greeting"": null },
        ""missedCallText"": { ""enabled"": true, ""body"": null },
        ""createdAt"": ""2026-12-01T10:00:00.000Z"",
        ""updatedAt"": ""2026-12-01T10:00:00.000Z""
    }";

    private const string RingingNumberJson = @"{
        ""id"": ""5f0c1c2e-2a44-4d4b-9d51-0a9b0f6f4a11"",
        ""object"": ""voice_number"",
        ""phoneNumber"": ""+15555550188"",
        ""phoneNumberType"": ""local"",
        ""countryCode"": ""US"",
        ""isDefault"": true,
        ""voiceEnabled"": true,
        ""voiceMode"": ""ring_dashboard"",
        ""agentId"": null,
        ""emergencyAddress"": null,
        ""ratePerMinute"": { ""inbound"": 2, ""outbound"": 2, ""agent"": 10 }
    }";

    private readonly MockHttpMessageHandler _mockHandler;
    private readonly HttpClient _httpClient;
    private readonly SendlyClient _client;

    public VoiceForwardingTests()
    {
        _mockHandler = new MockHttpMessageHandler();
        _httpClient = new HttpClient(_mockHandler) { BaseAddress = new Uri("https://api.test.com") };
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
    public async Task GetForwardingAsync_ReadsTheSettings()
    {
        _mockHandler.QueueSuccessResponse(ForwardingJson);

        var fwd = await _client.Voice.Numbers.GetForwardingAsync(PhoneNumber);

        var request = _mockHandler.LastRequest!;
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal($"https://api.test.com/voice/numbers/{EncodedPhoneNumber}/forwarding", request.RequestUri!.AbsoluteUri);
        Assert.Equal("+15555550199", fwd.ForwardTo);
        Assert.True(fwd.Active);
        Assert.Equal(20, fwd.RingTimeoutSecs);
        Assert.True(fwd.Voicemail.Enabled);
        Assert.Null(fwd.Voicemail.Greeting);
        Assert.True(fwd.MissedCallText.Enabled);
    }

    [Fact]
    public async Task SetForwardingAsync_PutsOnlyTheFieldsSet()
    {
        _mockHandler.QueueSuccessResponse(ForwardingJson);

        await _client.Voice.Numbers.SetForwardingAsync(NumberId, new SetVoiceForwardingRequest
        {
            ForwardTo = "+15555550199",
            RingTimeoutSecs = 20,
            MissedCallText = new VoiceForwardingMissedCallText { Enabled = true },
        }, new IdempotentRequestOptions { IdempotencyKey = "fwd-1" });

        var request = _mockHandler.LastRequest!;
        Assert.Equal(HttpMethod.Put, request.Method);
        Assert.Equal($"https://api.test.com/voice/numbers/{NumberId}/forwarding", request.RequestUri!.AbsoluteUri);
        Assert.True(request.Headers.TryGetValues("Idempotency-Key", out var keys));
        Assert.Equal("fwd-1", keys!.Single());
        var body = JsonDocument.Parse(await request.Content!.ReadAsStringAsync()).RootElement;
        Assert.Equal(
            new List<string> { "forwardTo", "missedCallText", "ringTimeoutSecs" },
            body.EnumerateObject().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ToList());
        Assert.True(body.GetProperty("missedCallText").GetProperty("enabled").GetBoolean());
        Assert.False(body.GetProperty("missedCallText").TryGetProperty("body", out _));
    }

    [Fact]
    public async Task SetForwardingAsync_RequiresForwardTo()
    {
        await Assert.ThrowsAsync<ValidationException>(
            () => _client.Voice.Numbers.SetForwardingAsync(NumberId, new SetVoiceForwardingRequest { ForwardTo = " " }));
        await Assert.ThrowsAsync<ValidationException>(
            () => _client.Voice.Numbers.SetForwardingAsync("", new SetVoiceForwardingRequest { ForwardTo = "+15555550199" }));
        Assert.Empty(_mockHandler.Requests);
    }

    [Fact]
    public async Task DeleteForwardingAsync_ReturnsTheNumber()
    {
        _mockHandler.QueueSuccessResponse(RingingNumberJson);

        var number = await _client.Voice.Numbers.DeleteForwardingAsync(PhoneNumber);

        Assert.Equal(HttpMethod.Delete, _mockHandler.LastRequest!.Method);
        Assert.Equal(VoiceMode.RingDashboard, number.VoiceMode);
        Assert.Equal("forward", VoiceMode.Forward);
    }

    [Fact]
    public async Task GetForwardingAsync_NotEnabled_ThrowsNotFound()
    {
        _mockHandler.QueueResponse(HttpStatusCode.NotFound,
            @"{""error"":""forwarding_not_enabled"",""message"":""Call forwarding isn't switched on for this workspace.""}");

        var ex = await Assert.ThrowsAsync<NotFoundException>(() => _client.Voice.Numbers.GetForwardingAsync(PhoneNumber));

        Assert.Equal("forwarding_not_enabled", ex.ApiErrorCode);
    }

    [Fact]
    public void Call_DeserializesForwarding()
    {
        var call = JsonSerializer.Deserialize<Call>(
            @"{""id"":""c1"",""forwarding"":{""to"":""+15555550199"",""outcome"":""no_answer"",""voicemailTaken"":true,""missedCallText"":{""status"":""skipped"",""reason"":""opted_out"",""messageId"":null}}}")!;

        Assert.NotNull(call.Forwarding);
        Assert.True(call.Forwarding!.VoicemailTaken);
        Assert.Equal("opted_out", call.Forwarding.MissedCallText!.Reason);
    }
}
