using System.Net;
using System.Reflection;
using System.Text.Json;
using Sendly.Exceptions;
using Sendly.Resources;
using Sendly.Tests.Fixtures;
using Xunit;

namespace Sendly.Tests;

/// <summary>
/// Tests for call notes and the agent handover to a person (preview).
/// </summary>
public class CallNotesTests : IDisposable
{
    private const string CallId = "6f1c2d3e-4a5b-4c6d-8e9f-0a1b2c3d4e5f";

    private const string NotesJson = @"{
        ""object"": ""call_summary"",
        ""callId"": ""6f1c2d3e-4a5b-4c6d-8e9f-0a1b2c3d4e5f"",
        ""status"": ""ready"",
        ""summary"": ""The caller asked to move their cleaning to Friday."",
        ""callerIntent"": ""Reschedule a cleaning."",
        ""outcome"": ""Request taken."",
        ""nextSteps"": [""Move the booking"", ""Text the caller""],
        ""sentiment"": ""positive"",
        ""followUpAt"": null,
        ""failureReason"": null,
        ""completedAt"": ""2026-12-01T15:04:05.000Z""
    }";

    private readonly MockHttpMessageHandler _mockHandler;
    private readonly HttpClient _httpClient;
    private readonly SendlyClient _client;

    public CallNotesTests()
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

    private async Task<JsonElement> JsonBodyOfLastRequest()
    {
        using var doc = JsonDocument.Parse(await _mockHandler.LastRequest!.Content!.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }

    [Fact]
    public async Task SummaryAsync_ReadsTheNotes()
    {
        _mockHandler.QueueSuccessResponse(NotesJson);

        var notes = await _client.Calls.SummaryAsync(CallId);

        Assert.Equal(HttpMethod.Get, _mockHandler.LastRequest!.Method);
        Assert.Equal($"https://api.test.com/calls/{CallId}/summary", _mockHandler.LastRequest!.RequestUri!.AbsoluteUri);
        Assert.Equal("ready", notes.Status);
        Assert.Equal("Reschedule a cleaning.", notes.CallerIntent);
        Assert.Equal(2, notes.NextSteps.Count);
    }

    [Fact]
    public async Task SummaryAsync_RequiresAnId()
    {
        await Assert.ThrowsAsync<ValidationException>(() => _client.Calls.SummaryAsync(""));
    }

    [Fact]
    public async Task SummaryAsync_SurfacesNotEnabled()
    {
        _mockHandler.QueueResponse(HttpStatusCode.NotFound,
            @"{""error"":""call_summaries_not_enabled"",""message"":""Call summaries aren't switched on for this workspace yet.""}");

        var ex = await Assert.ThrowsAsync<NotFoundException>(() => _client.Calls.SummaryAsync(CallId));
        Assert.Equal("call_summaries_not_enabled", ex.ApiErrorCode);
    }

    [Fact]
    public async Task GetAsync_ReadsSummaryAndHandover()
    {
        _mockHandler.QueueSuccessResponse($@"{{
            ""id"": ""{CallId}"", ""object"": ""call"", ""startedAt"": ""2026-12-01T15:00:00.000Z"",
            ""summary"": {NotesJson},
            ""handover"": {{ ""to"": ""+15555550142"", ""status"": ""connected"", ""reason"": ""Asked for a person"",
                ""briefing"": ""Wants to reschedule"", ""failureReason"": null, ""acceptedBy"": ""keypad"",
                ""startedAt"": ""2026-12-01T15:00:00.000Z"", ""connectedAt"": ""2026-12-01T15:00:20.000Z"" }}
        }}");

        var call = await _client.Calls.GetAsync(CallId);

        Assert.Equal("positive", call.Summary!.Sentiment);
        Assert.Equal("connected", call.Handover!.Status);
        Assert.Equal("keypad", call.Handover!.AcceptedBy);
    }

    [Fact]
    public async Task CallSummaries_GetAndUpdate()
    {
        _mockHandler.QueueSuccessResponse(@"{""object"":""voice_call_summary_settings"",""enabled"":false}");
        var current = await _client.Voice.CallSummaries.GetAsync();
        Assert.False(current.Enabled);

        _mockHandler.QueueSuccessResponse(@"{""object"":""voice_call_summary_settings"",""enabled"":true}");
        var saved = await _client.Voice.CallSummaries.UpdateAsync(true);

        Assert.True(saved.Enabled);
        Assert.Equal(HttpMethod.Patch, _mockHandler.LastRequest!.Method);
        var body = await JsonBodyOfLastRequest();
        Assert.True(body.GetProperty("enabled").GetBoolean());
    }

    [Fact]
    public async Task AgentsUpdateAsync_SendsHandover()
    {
        _mockHandler.QueueSuccessResponse(@"{
            ""id"": ""agent_1"", ""object"": ""voice_agent"", ""name"": ""Front desk"",
            ""handover"": { ""enabled"": true, ""number"": ""+15555550142"", ""whenToHandOver"": ""billing"" },
            ""createdAt"": ""2026-12-01T15:00:00.000Z"", ""updatedAt"": ""2026-12-01T15:00:00.000Z""
        }");

        var agent = await _client.Voice.Agents.UpdateAsync("agent_1", new UpdateVoiceAgentRequest
        {
            Handover = new VoiceAgentHandoverInput { Enabled = true, Number = "+15555550142", WhenToHandOver = "billing" },
        });

        var body = await JsonBodyOfLastRequest();
        var handover = body.GetProperty("handover");
        Assert.True(handover.GetProperty("enabled").GetBoolean());
        Assert.Equal("+15555550142", handover.GetProperty("number").GetString());
        Assert.Equal("billing", handover.GetProperty("whenToHandOver").GetString());
        Assert.True(agent.Handover!.Enabled);
        Assert.Equal("billing", agent.Handover!.WhenToHandOver);
    }
}
