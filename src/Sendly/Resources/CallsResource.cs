using System.Text.Json;
using Sendly.Exceptions;
using Sendly.Models;

namespace Sendly.Resources;

/// <summary>
/// Calls Resource: place phone calls handled by your AI agents, list and
/// inspect calls, end or transfer a call, and download recordings.
///
/// A workspace phone number with voice enabled can take and place phone
/// calls. Over the API a call is always handled by one of your AI agents (a
/// receptionist you create with <c>client.Voice.Agents</c> or in the dashboard
/// under Calls → Agents); the agent speaks first and follows any
/// <c>Context</c> you attach. Switch voice on for a number, choose how it
/// answers and register its emergency address with <c>client.Voice.Numbers</c>,
/// which also lists your numbers with their voice settings.
///
/// Calls are prepaid from the workspace balance per started minute: an
/// agent-handled outbound call costs 10 credits a minute ($0.10). Unanswered
/// calls cost nothing. Destinations are US and Canada.
///
/// Reads need an API key with the <c>calls:read</c> scope and writes
/// <c>calls:write</c>. Writes need a live key and accept an optional
/// <see cref="IdempotentRequestOptions"/>; POST requests get an idempotency
/// key automatically. Every call answers 404 (<see cref="NotFoundException"/>,
/// <c>voice_not_enabled</c>) until voice is enabled for your workspace.
/// </summary>
/// <example>
/// <code>
/// // Place a call
/// var call = await client.Calls.CreateAsync(new CreateCallRequest
/// {
///     To = "+15555550123",
///     AgentId = "3c4d5e6f-7081-4293-a4b5-c6d7e8f90a1b",
///     Context = "You are calling Jordan to confirm the 3pm appointment on Tuesday.",
///     Metadata = new() { ["crmId"] = "lead_8812" },
/// });
///
/// // Follow it
/// call = await client.Calls.GetAsync(call.Id);
/// Console.WriteLine($"{call.Status} {call.HangupClass}");
///
/// // Download the recording once it is ready
/// var recording = await client.Calls.RecordingAsync(call.Id);
/// if (recording.Status == CallRecordingStatus.Ready)
///     Console.WriteLine(recording.Url);
/// </code>
/// </example>
public class CallsResource
{
    private readonly SendlyClient _client;

    public CallsResource(SendlyClient client)
    {
        _client = client;
    }

    /// <summary>
    /// Place a phone call handled by one of your AI agents. Requires the
    /// <c>calls:write</c> scope and a live API key.
    ///
    /// The call is returned while it rings (<c>Status</c> <c>ringing</c>,
    /// <c>CreditsCharged</c> 0); poll <see cref="GetAsync"/> or subscribe to
    /// <c>call.started</c> / <c>call.completed</c> webhooks to follow it. At
    /// least one minute at the agent-outbound rate must be in the balance. An
    /// idempotency key is generated automatically; pass
    /// <paramref name="options"/> to supply your own.
    /// </summary>
    /// <param name="request">Who to call, which agent talks, and optionally which number to call from, call context and metadata</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The new call, ringing</returns>
    /// <exception cref="ValidationException">Before any request when <c>to</c>, <c>agentId</c> or <c>consent</c> is missing; 400 <c>consent_required</c>, <c>agent_required</c>, <c>from_number_required</c>, <c>from_number_not_supported</c>, <c>invalid_number</c>, <c>destination_not_supported</c> or <c>invalid_metadata</c></exception>
    /// <exception cref="NotFoundException">404 <c>voice_not_enabled</c>, <c>outbound_calls_not_enabled</c>, <c>agent_not_found</c> or <c>number_not_found</c></exception>
    /// <exception cref="InsufficientCreditsException">402 <c>insufficient_credits</c> when the balance cannot cover one minute</exception>
    /// <exception cref="RateLimitException">429 <c>daily_call_limit</c> or <c>rate_limit_exceeded</c></exception>
    /// <exception cref="SendlyException">403 <c>live_key_required</c>, 409 <c>agent_disabled</c> / <c>no_voice_number</c> / <c>lines_busy</c> / <c>agent_kind_unsupported</c> (a <c>sip</c> or <c>websocket</c> agent, which answers incoming calls only; <c>custom_llm</c> agents can place calls), 428 <c>e911_required</c>, 503 <c>voice_unavailable</c> (see <see cref="SendlyException.ApiErrorCode"/>)</exception>
    public async Task<Call> CreateAsync(
        CreateCallRequest request,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(request?.To))
            throw new ValidationException("A destination 'to' is required");
        if (string.IsNullOrEmpty(request.AgentId))
            throw new ValidationException("An 'agentId' is required");
        if (request.Consent == null || string.IsNullOrEmpty(request.Consent.Type) || string.IsNullOrEmpty(request.Consent.CapturedAt))
            throw new ValidationException("A 'consent' with type and capturedAt is required: an AI agent handles every call placed over the API");

        using var doc = await _client.PostAsync("/calls", request, options?.IdempotencyKey, true, cancellationToken);
        return JsonSerializer.Deserialize<Call>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Place a call that a person takes instead of an AI agent. Requires the
    /// <c>calls:write</c> scope, a live API key and click-to-call switched on
    /// for the workspace.
    ///
    /// With connect type <c>browser</c> the call comes back with
    /// <see cref="HumanCall.Join"/>, a ten-minute token for the Sendly calling
    /// client in your own web app. With <c>phone</c>, Sendly rings
    /// <c>Connect.Number</c> first and dials <c>To</c> once it picks up. The
    /// same calling hours (8am to 9pm in the recipient's local time),
    /// do-not-call list, lines and daily minutes apply as for any call, and it
    /// is charged at the phone call rate.
    /// Ringing your phone first uses two lines, so that call costs twice
    /// the rate from the moment the lead answers, and counts as two lines
    /// and twice its minutes toward the daily limit.
    /// An idempotency key is generated
    /// automatically; pass <paramref name="options"/> to supply your own.
    /// </summary>
    /// <param name="request">Who to call and how you join</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The new call, ringing</returns>
    /// <exception cref="ValidationException">Before any request when <c>to</c> or <c>connect</c> is missing or malformed</exception>
    /// <exception cref="NotFoundException">404 <c>human_calls_not_enabled</c> until click-to-call is switched on</exception>
    /// <exception cref="SendlyException">409 <c>do_not_call</c> / <c>lines_busy</c>, 422 <c>outside_calling_hours</c>, 428 <c>e911_required</c> (see <see cref="SendlyException.ApiErrorCode"/>)</exception>
    public async Task<HumanCall> ClickToCallAsync(
        ClickToCallRequest request,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(request?.To))
            throw new ValidationException("A destination 'to' is required");
        var type = request.Connect?.Type;
        if (type != CallConnectType.Browser && type != CallConnectType.Phone)
            throw new ValidationException("A 'connect' with type browser or phone is required");
        if (type == CallConnectType.Phone && string.IsNullOrWhiteSpace(request.Connect!.Number))
            throw new ValidationException("A connect number is required for a phone connect");

        using var doc = await _client.PostAsync("/calls", request, options?.IdempotencyKey, true, cancellationToken);
        return JsonSerializer.Deserialize<HumanCall>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Get a new join token for a call placed with connect type
    /// <c>browser</c> for a browser that didn't join before its token expired. Once a browser has joined, leaving ends the call.
    /// Each token lets one browser join this call only and stops working
    /// after ten minutes. Requires the <c>calls:write</c> scope and a live key.
    /// </summary>
    /// <param name="id">Call identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The call, with a new <see cref="HumanCall.Join"/></returns>
    /// <exception cref="NotFoundException">404 <c>call_not_found</c> when the call isn't in this workspace</exception>
    /// <exception cref="SendlyException">409 <c>call_not_joinable</c> / <c>call_ended</c></exception>
    public async Task<HumanCall> JoinTokenAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            throw new ValidationException("Call ID is required");

        using var doc = await _client.PostAsync($"/calls/{Uri.EscapeDataString(id)}/token", new { }, null, false, cancellationToken);
        return JsonSerializer.Deserialize<HumanCall>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Schedule a call that rings your phone first, then dials <c>To</c> once
    /// you pick up, at <c>ScheduledAt</c> (2 minutes to 30 days ahead).
    /// Requires the <c>calls:write</c> scope, a live API key and click-to-call
    /// switched on for the workspace.
    ///
    /// The call comes back with status <c>scheduled</c> and nothing is
    /// dialled until then. At that time every check runs again (calling
    /// hours, do-not-call list, credits, lines and daily minutes); one that
    /// fails ends the call <c>failed</c> or <c>cancelled</c> with a
    /// <see cref="Call.HangupClass"/> naming it, and it is not retried. Like
    /// any call that rings your phone first, it uses two lines and costs
    /// twice the phone call rate from the moment <c>To</c> answers. An
    /// idempotency key is generated automatically; pass
    /// <paramref name="options"/> to supply your own.
    /// </summary>
    /// <param name="request">Who to call, your phone, and when</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The scheduled call, with <see cref="Call.ScheduledAt"/></returns>
    /// <exception cref="ValidationException">Before any request when <c>to</c>, a <c>phone</c> connect number or <c>scheduledAt</c> is missing; 400 <c>invalid_request</c> when <c>scheduledAt</c> is not 2 minutes to 30 days ahead</exception>
    /// <exception cref="NotFoundException">404 <c>human_calls_not_enabled</c> until click-to-call is switched on</exception>
    /// <exception cref="SendlyException">422 <c>outside_calling_hours</c> when either number is outside calling hours at <c>scheduledAt</c> (see <see cref="SendlyException.ApiErrorCode"/>)</exception>
    public async Task<HumanCall> ScheduleAsync(
        ScheduleCallRequest request,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(request?.To))
            throw new ValidationException("A destination 'to' is required");
        if (request.Connect?.Type != CallConnectType.Phone || string.IsNullOrWhiteSpace(request.Connect.Number))
            throw new ValidationException("A 'connect' with type phone and a number is required for a scheduled call");
        if (string.IsNullOrWhiteSpace(request.ScheduledAt))
            throw new ValidationException("'scheduledAt' is required");

        using var doc = await _client.PostAsync("/calls", request, options?.IdempotencyKey, true, cancellationToken);
        return JsonSerializer.Deserialize<HumanCall>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Cancel a scheduled call before it rings. It becomes <c>cancelled</c>
    /// with <see cref="Call.HangupClass"/> <c>schedule_cancelled</c>;
    /// cancelling it again returns it as it is. Requires the
    /// <c>calls:write</c> scope and a live API key. An idempotency key is
    /// generated automatically; pass <paramref name="options"/> to supply
    /// your own.
    /// </summary>
    /// <param name="id">Call identifier</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The cancelled call</returns>
    /// <exception cref="NotFoundException">404 <c>call_not_found</c> when the call isn't in this workspace</exception>
    /// <exception cref="SendlyException">409 <c>call_not_scheduled</c> when the call has already rung or ended</exception>
    public async Task<Call> CancelAsync(
        string id,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            throw new ValidationException("Call ID is required");

        using var doc = await _client.PostAsync($"/calls/{Uri.EscapeDataString(id)}/cancel", new { }, options?.IdempotencyKey, true, cancellationToken);
        return JsonSerializer.Deserialize<Call>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Move a scheduled call to a new time, while it is still
    /// <c>scheduled</c>. Requires the <c>calls:write</c> scope and a live API
    /// key.
    /// </summary>
    /// <param name="id">Call identifier</param>
    /// <param name="scheduledAt">The new time (ISO 8601 with a time zone), 2 minutes to 30 days ahead</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The call, still scheduled, with the new <see cref="Call.ScheduledAt"/></returns>
    /// <exception cref="ValidationException">Before any request when <c>id</c> or <c>scheduledAt</c> is missing; 400 <c>invalid_request</c> for a bad time</exception>
    /// <exception cref="NotFoundException">404 <c>call_not_found</c> when the call isn't in this workspace</exception>
    /// <exception cref="SendlyException">409 <c>call_not_scheduled</c> when the call has already rung or ended, 422 <c>outside_calling_hours</c> when either number is outside calling hours at the new time</exception>
    public async Task<Call> RescheduleAsync(
        string id,
        string scheduledAt,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            throw new ValidationException("Call ID is required");
        if (string.IsNullOrWhiteSpace(scheduledAt))
            throw new ValidationException("'scheduledAt' is required");

        using var doc = await _client.PatchAsync($"/calls/{Uri.EscapeDataString(id)}", new Dictionary<string, object?> { ["scheduledAt"] = scheduledAt }, options?.IdempotencyKey, cancellationToken);
        return JsonSerializer.Deserialize<Call>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// List your workspace's calls, newest first. Requires the
    /// <c>calls:read</c> scope.
    ///
    /// Live calls are brought up to date before they are returned, so a ring
    /// past its deadline shows as <c>no_answer</c>.
    /// </summary>
    /// <param name="options">Filters (status, direction, kind, agent, agent kind, to, from) and pagination (limit 1-100, offset)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The calls on this page and where the page sits in the full list</returns>
    /// <exception cref="ValidationException">400 <c>invalid_request</c> when a filter value is not one the API accepts</exception>
    public async Task<CallListResponse> ListAsync(
        ListCallsOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        using var doc = await _client.GetAsync("/calls", options?.ToQueryParams(), cancellationToken);
        return JsonSerializer.Deserialize<CallListResponse>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Fetch one call. Requires the <c>calls:read</c> scope.
    ///
    /// For agent-handled calls the response also carries
    /// <see cref="Call.Transcript"/>; for other calls it is null.
    /// </summary>
    /// <param name="id">Call identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The call, brought up to date if it is live</returns>
    /// <exception cref="NotFoundException">404 <c>call_not_found</c> when the call isn't in this workspace</exception>
    public async Task<Call> GetAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            throw new ValidationException("Call ID is required");

        using var doc = await _client.GetAsync($"/calls/{Uri.EscapeDataString(id)}", null, cancellationToken);
        return JsonSerializer.Deserialize<Call>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// End a call. Requires the <c>calls:write</c> scope and a live API key.
    ///
    /// A ringing call becomes <c>cancelled</c> (<c>HangupClass</c>
    /// <c>caller_cancelled</c>) and the callee stops ringing; an active call
    /// becomes <c>completed</c> (<c>normal</c>). A call that has already ended
    /// is returned unchanged. An idempotency key is generated automatically;
    /// pass <paramref name="options"/> to supply your own.
    /// </summary>
    /// <param name="id">Call identifier</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The call after the hangup</returns>
    /// <exception cref="NotFoundException">404 <c>call_not_found</c> when the call isn't in this workspace</exception>
    /// <exception cref="SendlyException">403 <c>live_key_required</c> with a test key</exception>
    public async Task<Call> HangupAsync(
        string id,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            throw new ValidationException("Call ID is required");

        using var doc = await _client.PostAsync($"/calls/{Uri.EscapeDataString(id)}/hangup", new { }, options?.IdempotencyKey, true, cancellationToken);
        return JsonSerializer.Deserialize<Call>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Transfer the caller on an incoming phone call to another number.
    /// Requires the <c>calls:write</c> scope and a live API key.
    ///
    /// Works whatever kind of agent is on the call. With no <c>To</c>, the
    /// caller goes to the agent's transfer number
    /// (<see cref="VoiceAgentTools.TransferTo"/>); any other US or Canadian
    /// number needs calling out switched on for the workspace. The workspace
    /// needs credits left. The API answers 202 at once with
    /// <see cref="Call.Transfer"/> <c>pending</c>; follow the outcome with
    /// <see cref="GetAsync"/> (<c>Transfer.Status</c>). Once the caller is
    /// handed over the call ends <c>completed</c> with <c>HangupClass</c>
    /// <c>transferred</c>; a failed transfer leaves the caller on the call. An
    /// idempotency key is generated automatically; pass
    /// <paramref name="options"/> to supply your own.
    /// </summary>
    /// <param name="id">Call identifier</param>
    /// <param name="request">Where to transfer the caller; null or a null <c>To</c> sends an empty body and uses the agent's transfer number</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The call, with <see cref="Call.Transfer"/> <c>pending</c></returns>
    /// <exception cref="ValidationException">When <paramref name="id"/> is empty; 400 <c>invalid_request</c> when <c>To</c> is malformed, outside the US and Canada, premium-rate, the number the caller dialled or a number the agent answers; 400 <c>transfer_to_required</c> when no <c>To</c> is given and the agent has no transfer number</exception>
    /// <exception cref="InsufficientCreditsException">402 <c>insufficient_credits</c> when the workspace has no credits left</exception>
    /// <exception cref="NotFoundException">404 <c>call_not_found</c> when the call isn't in this workspace</exception>
    /// <exception cref="SendlyException">403 <c>live_key_required</c> / <c>outbound_not_enabled</c> (<c>To</c> is not the agent's transfer number and calling out is not switched on), 409 <c>call_not_active</c> / <c>call_not_transferable</c> (not an incoming phone call) / <c>transfer_in_progress</c> (a transfer is under way, or the call has had 3 transfer attempts), 500 <c>voice_internal_error</c> (see <see cref="SendlyException.ApiErrorCode"/>)</exception>
    public async Task<Call> TransferAsync(
        string id,
        TransferCallRequest? request = null,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            throw new ValidationException("Call ID is required");

        using var doc = await _client.PostAsync($"/calls/{Uri.EscapeDataString(id)}/transfer", request ?? new TransferCallRequest(), options?.IdempotencyKey, true, cancellationToken);
        return JsonSerializer.Deserialize<Call>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Fetch a call's recording. Requires the <c>calls:read</c> scope.
    ///
    /// <see cref="CallRecording.Url"/> is a signed download link valid for
    /// five minutes (<see cref="CallRecording.ExpiresAt"/>) and is null unless
    /// <see cref="CallRecording.Status"/> is <c>ready</c>. Recordings are
    /// Ogg/Opus; agent calls are dual-channel, with the agent on the left
    /// channel and the other party on the right.
    /// Recording is switched on per workspace in the dashboard under
    /// Calls → Settings.
    /// </summary>
    /// <param name="id">Call identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The recording's status and, when ready, its download URL</returns>
    /// <exception cref="NotFoundException">404 <c>call_not_found</c> when the call isn't in this workspace</exception>
    public async Task<CallRecording> RecordingAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            throw new ValidationException("Call ID is required");

        using var doc = await _client.GetAsync($"/calls/{Uri.EscapeDataString(id)}/recording", null, cancellationToken);
        return JsonSerializer.Deserialize<CallRecording>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Fetch a call's AI notes (preview): summary, what the caller wanted,
    /// outcome, next steps, sentiment and any follow-up time. Notes are
    /// written shortly after an answered agent call ends, once call summaries
    /// are switched on with <see cref="VoiceCallSummariesResource.UpdateAsync"/>.
    /// Requires the <c>calls:read</c> scope.
    /// </summary>
    /// <param name="id">Call identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The notes, or their state while they are not ready</returns>
    /// <exception cref="NotFoundException">404 <c>call_not_found</c> or <c>call_summaries_not_enabled</c></exception>
    public async Task<CallSummary> SummaryAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            throw new ValidationException("Call ID is required");

        using var doc = await _client.GetAsync($"/calls/{Uri.EscapeDataString(id)}/summary", null, cancellationToken);
        return JsonSerializer.Deserialize<CallSummary>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }
}
