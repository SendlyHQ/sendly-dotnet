using System.Text.Json.Serialization;

namespace Sendly.Resources;

/// <summary>
/// Where a call is in its lifecycle. Reported as <see cref="Call.Status"/>.
/// <c>scheduled</c> is waiting for its <see cref="Call.ScheduledAt"/>;
/// <c>ringing</c> and <c>active</c> are live; every other value is terminal.
/// Values are plain strings so a status added later still deserializes.
/// </summary>
public static class CallStatus
{
    /// <summary>Waiting for its <see cref="Call.ScheduledAt"/>; nothing has been dialled yet.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>The far end is being rung; nobody has answered yet.</summary>
    public const string Ringing = "ringing";

    /// <summary>Answered and in progress.</summary>
    public const string Active = "active";

    /// <summary>Answered, then ended normally.</summary>
    public const string Completed = "completed";

    /// <summary>Rang until the deadline; nobody answered.</summary>
    public const string NoAnswer = "no_answer";

    /// <summary>The far end was busy.</summary>
    public const string Busy = "busy";

    /// <summary>Hung up by the caller before it was answered.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The far end declined the call.</summary>
    public const string Declined = "declined";

    /// <summary>The call could not be set up or was cut short by a fault.</summary>
    public const string Failed = "failed";

    /// <summary>An internal call whose media dropped and may recover.</summary>
    public const string Suspended = "suspended";
}

/// <summary>Who dialled. Reported as <see cref="Call.Direction"/>.</summary>
public static class CallDirection
{
    /// <summary>Someone called one of your numbers.</summary>
    public const string Inbound = "inbound";

    /// <summary>Your workspace placed the call.</summary>
    public const string Outbound = "outbound";
}

/// <summary>What kind of call it is. Reported as <see cref="Call.Kind"/>.</summary>
public static class CallKind
{
    /// <summary>A phone call to or from a phone number.</summary>
    public const string Pstn = "pstn";

    /// <summary>A browser-to-browser call between teammates.</summary>
    public const string Internal = "internal";
}

/// <summary>
/// How the call reached Sendly. Reported as <see cref="Call.Channel"/>.
/// Values are plain strings, so a channel added later still deserializes.
/// </summary>
public static class CallChannel
{
    /// <summary>A call over the phone network.</summary>
    public const string Phone = "phone";

    /// <summary>
    /// A WhatsApp call to or from one of your WhatsApp senders. An inbound
    /// WhatsApp call can read <c>phone</c> until WhatsApp calls are labelled
    /// on the inbound line.
    /// </summary>
    public const string WhatsApp = "whatsapp";

    /// <summary>A browser-to-browser call between teammates.</summary>
    public const string Browser = "browser";
}

/// <summary>Who is on your side of the call. Reported as <see cref="Call.HandledBy"/>.</summary>
public static class CallHandledBy
{
    /// <summary>One of your AI agents.</summary>
    public const string Agent = "agent";

    /// <summary>A teammate in the dashboard.</summary>
    public const string Dashboard = "dashboard";
}

/// <summary>How the call is being charged. Reported as <see cref="Call.Billing"/>.</summary>
public static class CallBilling
{
    /// <summary>A phone call in progress, charged per started minute.</summary>
    public const string Metered = "metered";

    /// <summary>Ended; <see cref="Call.CreditsCharged"/> is final.</summary>
    public const string Settled = "settled";

    /// <summary>Never charged (internal calls, and calls from before metering).</summary>
    public const string Unbilled = "unbilled";
}

/// <summary>
/// State of a call's recording. Reported as <see cref="Call.RecordingStatus"/>
/// (null when there is no recording) and <see cref="CallRecording.Status"/>
/// (<c>none</c> when there is no recording).
/// </summary>
public static class CallRecordingStatus
{
    /// <summary>No recording for this call: recording is off, or the call was never answered.</summary>
    public const string None = "none";

    /// <summary>Still recording.</summary>
    public const string Recording = "recording";

    /// <summary>Ready to download.</summary>
    public const string Ready = "ready";

    /// <summary>The recording could not be produced.</summary>
    public const string Failed = "failed";
}

/// <summary>
/// Why a call ended. Reported as <see cref="Call.HangupClass"/> once the call
/// is terminal (null while live). Anything the API does not recognise is
/// reported as <see cref="Ended"/>.
/// </summary>
public static class CallHangupClass
{
    /// <summary>Someone hung up after talking.</summary>
    public const string Normal = "normal";

    /// <summary>The caller hung up.</summary>
    public const string CallerHungUp = "caller_hung_up";

    /// <summary>The callee hung up.</summary>
    public const string CalleeHungUp = "callee_hung_up";

    /// <summary>The caller left the call.</summary>
    public const string CallerLeft = "caller_left";

    /// <summary>The other party left the call.</summary>
    public const string PeerLeft = "peer_left";

    /// <summary>The agent ended the call.</summary>
    public const string AgentEnded = "agent_ended";

    /// <summary>The agent decided the conversation was over.</summary>
    public const string AgentAgentHangup = "agent_agent_hangup";

    /// <summary>The caller left while talking to the agent.</summary>
    public const string AgentCallerLeft = "agent_caller_left";

    /// <summary>Rang until the deadline; never connected.</summary>
    public const string RingTimeout = "ring_timeout";

    /// <summary>The callee declined; never connected.</summary>
    public const string CalleeDeclined = "callee_declined";

    /// <summary>The callee was busy; never connected.</summary>
    public const string CalleeBusy = "callee_busy";

    /// <summary>The caller cancelled before it was answered.</summary>
    public const string CallerCancelled = "caller_cancelled";

    /// <summary>The call room closed before anyone answered.</summary>
    public const string RoomClosedUnanswered = "room_closed_unanswered";

    /// <summary>The agent left before the call was answered.</summary>
    public const string AgentLeftUnanswered = "agent_left_unanswered";

    /// <summary>The caller never joined the agent's call.</summary>
    public const string AgentCallerNeverJoined = "agent_caller_never_joined";

    /// <summary>The number could not be dialled.</summary>
    public const string InvalidNumber = "invalid_number";

    /// <summary>The destination rejected the call.</summary>
    public const string DestinationRejected = "destination_rejected";

    /// <summary>Cut short at the 60-minute ceiling.</summary>
    public const string MaxDuration = "max_duration";

    /// <summary>Cut short because the workspace ran out of credits.</summary>
    public const string CreditsExhausted = "credits_exhausted";

    /// <summary>Cut short because the media path failed.</summary>
    public const string MediaAborted = "media_aborted";

    /// <summary>Cut short because a participant's connection was lost.</summary>
    public const string PeerConnectionLost = "peer_connection_lost";

    /// <summary>Cut short because the call room closed.</summary>
    public const string RoomClosed = "room_closed";

    /// <summary>Cut short because the agent left.</summary>
    public const string AgentLeft = "agent_left";

    /// <summary>The caller was handed over to another number: the agent's transfer number, or the one given to <see cref="CallsResource.TransferAsync"/>.</summary>
    public const string Transferred = "transferred";

    /// <summary>An outbound agent call reached voicemail and the agent left a message.</summary>
    public const string Voicemail = "voicemail";

    /// <summary>An outbound agent call reached a mailbox that could not take a message.</summary>
    public const string VoicemailUnavailable = "voicemail_unavailable";

    /// <summary>The call could not be set up.</summary>
    public const string SetupFailed = "setup_failed";

    /// <summary>The agent could not be dispatched to the call.</summary>
    public const string AgentDispatchFailed = "agent_dispatch_failed";

    /// <summary>The agent could not reach the API.</summary>
    public const string AgentApiUnreachable = "agent_api_unreachable";

    /// <summary>The agent found the call already over.</summary>
    public const string AgentAlreadyEnded = "agent_already_ended";

    /// <summary>Your own agent ended the call.</summary>
    public const string AgentRemoteHangup = "agent_remote_hangup";

    /// <summary>Your own agent couldn't be reached and nobody else could take the call.</summary>
    public const string AgentByoFailed = "agent_byo_failed";

    /// <summary>A scheduled call was cancelled with <see cref="CallsResource.CancelAsync"/> before it rang.</summary>
    public const string ScheduleCancelled = "schedule_cancelled";

    /// <summary>A scheduled call was not placed: a number was outside calling hours at its time.</summary>
    public const string OutsideCallingHours = "outside_calling_hours";

    /// <summary>A scheduled call was not placed: the number was on the do-not-call list at its time.</summary>
    public const string DoNotCall = "do_not_call";

    /// <summary>A scheduled call was not placed: the workspace did not have enough credits at its time.</summary>
    public const string InsufficientCredits = "insufficient_credits";

    /// <summary>A scheduled call was not placed: every line was in use at its time.</summary>
    public const string LinesBusy = "lines_busy";

    /// <summary>A scheduled call was not placed: the workspace had used its daily call minutes.</summary>
    public const string DailyCallLimit = "daily_call_limit";

    /// <summary>A scheduled call was not placed: calling was no longer switched on for the workspace.</summary>
    public const string CallsNotEnabled = "calls_not_enabled";

    /// <summary>A scheduled call was cancelled because the account or workspace was suspended.</summary>
    public const string AccountSuspended = "account_suspended";

    /// <summary>A scheduled call was cancelled because the API key that scheduled it was revoked or expired.</summary>
    public const string KeyRevoked = "key_revoked";

    /// <summary>A scheduled call was cancelled because the person who scheduled it left the workspace.</summary>
    public const string MemberRemoved = "member_removed";

    /// <summary>A scheduled call was cancelled because the workspace role or API key that scheduled it no longer allows placing calls.</summary>
    public const string PermissionRemoved = "permission_removed";

    /// <summary>Ended for a reason the API does not classify.</summary>
    public const string Ended = "ended";
}

/// <summary>
/// How a call ended on the phone network. Reported as <see cref="Call.EndReason"/>
/// once the call is terminal (null while live). More values may be added and
/// come through unchanged.
/// </summary>
public static class CallEndReason
{
    /// <summary>The call was answered.</summary>
    public const string Completed = "completed";

    /// <summary>The line was busy.</summary>
    public const string Busy = "busy";

    /// <summary>The called party declined the call.</summary>
    public const string Declined = "declined";

    /// <summary>Nobody answered before the ring ended.</summary>
    public const string NoAnswer = "no_answer";

    /// <summary>The phone was switched off or out of reach.</summary>
    public const string Unavailable = "unavailable";

    /// <summary>The number could not be dialled.</summary>
    public const string InvalidNumber = "invalid_number";

    /// <summary>The called party's phone company refused the call, usually as suspected spam.</summary>
    public const string Blocked = "blocked";

    /// <summary>Refused for another reason.</summary>
    public const string Rejected = "rejected";

    /// <summary>The phone network failed to carry the call.</summary>
    public const string NetworkError = "network_error";

    /// <summary>The caller gave up before it was answered.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The call never rang, for example outside calling hours.</summary>
    public const string NotPlaced = "not_placed";

    /// <summary>None of the other reasons fit.</summary>
    public const string Ended = "ended";
}

/// <summary>
/// The <c>error</c> codes voice endpoints answer with, as carried on
/// <see cref="Sendly.Exceptions.SendlyException.ApiErrorCode"/>.
/// <c>insufficient_credits</c>, <c>invalid_number</c>,
/// <c>rate_limit_exceeded</c>, <c>forbidden</c>,
/// <c>too_many_failed_key_attempts</c> and
/// <c>too_many_concurrent_verifications</c> are shared with the rest of the
/// API.
/// </summary>
public static class CallErrorCode
{
    /// <summary>
    /// 404: voice is not enabled for the workspace yet. Also 409 from
    /// <c>client.WhatsApp.Senders.SetCallingAsync</c> when WhatsApp calling
    /// is switched on for a number whose voice is off.
    /// </summary>
    public const string VoiceNotEnabled = "voice_not_enabled";

    /// <summary>404: calls to phone numbers are not enabled for the workspace yet.</summary>
    public const string OutboundCallsNotEnabled = "outbound_calls_not_enabled";

    /// <summary>400: calls placed over the API are answered by an AI agent, and a number in <c>agent</c> mode needs one; pass <c>AgentId</c>.</summary>
    public const string AgentRequired = "agent_required";

    /// <summary>404: the agent does not exist in the workspace.</summary>
    public const string AgentNotFound = "agent_not_found";

    /// <summary>409: the agent is switched off.</summary>
    public const string AgentDisabled = "agent_disabled";

    /// <summary>400: <c>Metadata</c> has too many keys, or a key or value is out of range.</summary>
    public const string InvalidMetadata = "invalid_metadata";

    /// <summary>400: the workspace has several voice-enabled numbers; pass <c>From</c>.</summary>
    public const string FromNumberRequired = "from_number_required";

    /// <summary>400: calls can only be placed from US and Canadian numbers; pass a <c>From</c> in the US or Canada.</summary>
    public const string FromNumberNotSupported = "from_number_not_supported";

    /// <summary>409: no number in the workspace has voice enabled.</summary>
    public const string NoVoiceNumber = "no_voice_number";

    /// <summary>404: <c>From</c>, or the number passed to <c>client.Voice.Numbers</c>, is not an active number in the workspace.</summary>
    public const string NumberNotFound = "number_not_found";

    /// <summary>400: only US and Canadian numbers can be called.</summary>
    public const string DestinationNotSupported = "destination_not_supported";

    /// <summary>428: register an emergency address for the number before placing calls.</summary>
    public const string E911Required = "e911_required";

    /// <summary>409: every line in the workspace is in use.</summary>
    public const string LinesBusy = "lines_busy";

    /// <summary>429: today's calling limit has been reached: the workspace's or platform's minutes, or the from number's calls for the UTC day.</summary>
    public const string DailyCallLimit = "daily_call_limit";

    /// <summary>404: no call with that id is in the workspace.</summary>
    public const string CallNotFound = "call_not_found";

    /// <summary>403: placing or ending calls needs a live API key.</summary>
    public const string LiveKeyRequired = "live_key_required";

    /// <summary>500: something went wrong on Sendly's side.</summary>
    public const string VoiceInternalError = "voice_internal_error";

    /// <summary>503: voice is temporarily unavailable.</summary>
    public const string VoiceUnavailable = "voice_unavailable";

    /// <summary>409: the agent still answers one or more numbers; point them elsewhere before deleting it.</summary>
    public const string AgentInUse = "agent_in_use";

    /// <summary>409: the workspace already has the maximum of 20 agents.</summary>
    public const string AgentLimit = "agent_limit";

    /// <summary>
    /// 403: an agent kind other than <c>sendly</c>, a connection or
    /// <c>RotateSigningSecret</c> was sent and the workspace's
    /// bring-your-own-agent feature is off. Support switches it on.
    /// </summary>
    public const string ByoAgentsNotEnabled = "byo_agents_not_enabled";

    /// <summary>409: the agent's kind is <c>sip</c> or <c>websocket</c>, which answer incoming calls only.</summary>
    public const string AgentKindUnsupported = "agent_kind_unsupported";

    /// <summary>400: no <c>To</c> was given to <see cref="CallsResource.TransferAsync"/> and the agent has no transfer number.</summary>
    public const string TransferToRequired = "transfer_to_required";

    /// <summary>403: the transfer number is not the agent's transfer number and calling out is not switched on for the workspace.</summary>
    public const string OutboundNotEnabled = "outbound_not_enabled";

    /// <summary>409: the call is not in progress.</summary>
    public const string CallNotActive = "call_not_active";

    /// <summary>409: only incoming phone calls can be transferred.</summary>
    public const string CallNotTransferable = "call_not_transferable";

    /// <summary>409: a transfer is already under way, or the call has had 3 transfer attempts.</summary>
    public const string TransferInProgress = "transfer_in_progress";

    /// <summary>404: click-to-call is not switched on for this workspace yet.</summary>
    public const string HumanCallsNotEnabled = "human_calls_not_enabled";

    /// <summary>409: only calls placed with connect type <c>browser</c> can be joined from a browser.</summary>
    public const string CallNotJoinable = "call_not_joinable";

    /// <summary>409: the call has already ended.</summary>
    public const string CallEnded = "call_ended";

    /// <summary>409: the number is on the workspace's do-not-call list.</summary>
    public const string DoNotCall = "do_not_call";

    /// <summary>422: calls can only be placed between 8am and 9pm in the recipient's local time.</summary>
    public const string OutsideCallingHours = "outside_calling_hours";

    /// <summary>409: the call is no longer scheduled: it has already rung or ended.</summary>
    public const string CallNotScheduled = "call_not_scheduled";

    /// <summary>400: <c>VoiceMode</c> is not <c>none</c>, <c>ring_dashboard</c> or <c>agent</c>.</summary>
    public const string InvalidVoiceMode = "invalid_voice_mode";

    /// <summary>400: an emergency address field is missing or malformed; 422: the address couldn't be validated.</summary>
    public const string InvalidAddress = "invalid_address";

    /// <summary>400: emergency addresses apply only to US and Canadian numbers.</summary>
    public const string E911NotApplicable = "e911_not_applicable";

    /// <summary>503: voice couldn't be switched on for the number; try again.</summary>
    public const string VoiceAttachFailed = "voice_attach_failed";

    /// <summary>
    /// 503: the emergency address registration was refused. Permanent when the
    /// message says the number couldn't be found for emergency registration
    /// (contact support); otherwise try again later.
    /// </summary>
    public const string CarrierRefused = "carrier_refused";

    /// <summary>
    /// 429 from any endpoint: too many requests from this address used a
    /// wrong API key, so keys are refused until <c>RetryAfter</c> has passed.
    /// The client does not retry it; check the key.
    /// </summary>
    public const string TooManyFailedKeyAttempts = "too_many_failed_key_attempts";

    /// <summary>
    /// 429 from any endpoint: too many API key checks were already running
    /// for the account from this address. Transient; the client retries it
    /// after <c>RetryAfter</c> (1 second).
    /// </summary>
    public const string TooManyConcurrentVerifications = "too_many_concurrent_verifications";
}

/// <summary>
/// Where a call's transfer is. Reported as <see cref="CallTransfer.Status"/>.
/// Values are plain strings so a status added later still deserializes.
/// </summary>
public static class CallTransferStatus
{
    /// <summary>The transfer number is ringing.</summary>
    public const string Pending = "pending";

    /// <summary>The caller was handed over.</summary>
    public const string Completed = "completed";

    /// <summary>The transfer did not go through; the caller is still on the call.</summary>
    public const string Failed = "failed";
}

/// <summary>
/// Why a transfer failed. Reported as <see cref="CallTransfer.FailureReason"/>.
/// Values are plain strings so a reason added later still deserializes.
/// </summary>
public static class CallTransferFailureReason
{
    /// <summary>The transfer number was busy.</summary>
    public const string Busy = "busy";

    /// <summary>Nobody answered the transfer number.</summary>
    public const string NoAnswer = "no_answer";

    /// <summary>The transfer number declined the call.</summary>
    public const string Declined = "declined";

    /// <summary>The transfer number could not be reached.</summary>
    public const string Unavailable = "unavailable";

    /// <summary>No definite answer came back.</summary>
    public const string Unknown = "unknown";
}

/// <summary>The latest transfer on a call. Reported as <see cref="Call.Transfer"/>.</summary>
public class CallTransfer
{
    /// <summary>The number the caller is transferred to, in E.164 format.</summary>
    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;

    /// <summary><c>pending</c>, <c>completed</c> or <c>failed</c>. See <see cref="CallTransferStatus"/>.</summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Why the transfer failed, or null unless <see cref="Status"/> is
    /// <c>failed</c>. See <see cref="CallTransferFailureReason"/>.
    /// </summary>
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; set; }
}

/// <summary>
/// Request for <see cref="CallsResource.TransferAsync"/>.
/// </summary>
public class TransferCallRequest
{
    /// <summary>
    /// The number to transfer the caller to, in E.164 format: US or
    /// Canadian, not premium-rate, not the number the caller dialled and not a
    /// number the agent answers. Left null, it is not sent and the agent's
    /// transfer number (<see cref="VoiceAgentTools.TransferTo"/>) is used. Any
    /// other number needs calling out switched on for the workspace.
    /// </summary>
    [JsonPropertyName("to")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? To { get; set; }
}

/// <summary>
/// A phone call, or a browser-to-browser call between teammates.
/// </summary>
public class Call
{
    /// <summary>Call identifier.</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>Always <c>call</c>.</summary>
    [JsonPropertyName("object")]
    public string Object { get; set; } = "call";

    /// <summary><c>pstn</c> or <c>internal</c>. See <see cref="CallKind"/>.</summary>
    [JsonPropertyName("kind")]
    public string Kind { get; set; } = string.Empty;

    /// <summary>
    /// <c>phone</c>, <c>whatsapp</c> or <c>browser</c>. See
    /// <see cref="CallChannel"/>; a value not listed there comes through
    /// unchanged. Null when the API did not send one.
    /// </summary>
    [JsonPropertyName("channel")]
    public string? Channel { get; set; }

    /// <summary><c>inbound</c> or <c>outbound</c>. See <see cref="CallDirection"/>.</summary>
    [JsonPropertyName("direction")]
    public string Direction { get; set; } = string.Empty;

    /// <summary>Lifecycle state. See <see cref="CallStatus"/>.</summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    /// <summary><c>agent</c> or <c>dashboard</c>. See <see cref="CallHandledBy"/>.</summary>
    [JsonPropertyName("handledBy")]
    public string HandledBy { get; set; } = string.Empty;

    /// <summary>The AI agent on the call, or null when a teammate handled it.</summary>
    [JsonPropertyName("agentId")]
    public string? AgentId { get; set; }

    /// <summary>Calling number in E.164 format, or null on internal calls.</summary>
    [JsonPropertyName("from")]
    public string? From { get; set; }

    /// <summary>Called number in E.164 format, or null on internal calls.</summary>
    [JsonPropertyName("to")]
    public string? To { get; set; }

    /// <summary>Display name of the caller, or null.</summary>
    [JsonPropertyName("callerName")]
    public string? CallerName { get; set; }

    /// <summary>Display name of the callee, or null.</summary>
    [JsonPropertyName("calleeName")]
    public string? CalleeName { get; set; }

    /// <summary>When the call started ringing.</summary>
    [JsonPropertyName("startedAt")]
    public DateTime StartedAt { get; set; }

    /// <summary>When the call was answered, or null if it never was.</summary>
    [JsonPropertyName("answeredAt")]
    public DateTime? AnsweredAt { get; set; }

    /// <summary>When the call ended, or null while live.</summary>
    [JsonPropertyName("endedAt")]
    public DateTime? EndedAt { get; set; }

    /// <summary>Answered seconds; 0 until the call has ended.</summary>
    [JsonPropertyName("durationSecs")]
    public int DurationSecs { get; set; }

    /// <summary>Credits charged so far (final once <see cref="Billing"/> is <c>settled</c>).</summary>
    [JsonPropertyName("creditsCharged")]
    public int CreditsCharged { get; set; }

    /// <summary><c>metered</c>, <c>settled</c> or <c>unbilled</c>. See <see cref="CallBilling"/>.</summary>
    [JsonPropertyName("billing")]
    public string Billing { get; set; } = string.Empty;

    /// <summary>Why the call ended, or null while live. See <see cref="CallHangupClass"/>.</summary>
    [JsonPropertyName("hangupClass")]
    public string? HangupClass { get; set; }

    /// <summary>How the call ended on the phone network, or null while live. See <see cref="CallEndReason"/>.</summary>
    [JsonPropertyName("endReason")]
    public string? EndReason { get; set; }

    /// <summary>
    /// The phone network's final response code when an outgoing call was not
    /// answered, such as 486, 480 or 608. Null while live, once answered, or
    /// when none was received.
    /// </summary>
    [JsonPropertyName("sipCode")]
    public int? SipCode { get; set; }

    /// <summary>
    /// Which kind of agent answered: <c>sendly</c>, or one of your own
    /// (<c>custom_llm</c>, <c>sip</c>, <c>websocket</c>). Null when no agent
    /// handled the call. See <see cref="VoiceAgentKind"/>; a value not listed
    /// there comes through unchanged.
    /// </summary>
    [JsonPropertyName("agentKind")]
    public string? AgentKind { get; set; }

    /// <summary>
    /// True when your own agent could not be reached (or dropped), so Sendly
    /// said a short line and transferred the caller or took a message.
    /// </summary>
    [JsonPropertyName("agentFallback")]
    public bool AgentFallback { get; set; }

    /// <summary>The latest transfer on the call, or null when it was never transferred.</summary>
    [JsonPropertyName("transfer")]
    public CallTransfer? Transfer { get; set; }

    /// <summary>Set only on a call the number forwarded to another phone.</summary>
    [JsonPropertyName("forwarding")]
    public CallForwarding? Forwarding { get; set; }

    /// <summary><c>recording</c>, <c>ready</c>, <c>failed</c>, or null when there is no recording. See <see cref="CallRecordingStatus"/>.</summary>
    [JsonPropertyName("recordingStatus")]
    public string? RecordingStatus { get; set; }

    /// <summary>The key/value pairs attached when the call was placed; empty when none.</summary>
    [JsonPropertyName("metadata")]
    public Dictionary<string, string> Metadata { get; set; } = new();

    /// <summary>
    /// What was said, in order. Present only on <see cref="CallsResource.GetAsync"/>
    /// and only for agent-handled calls (an empty list when nothing was said);
    /// null otherwise.
    /// </summary>
    [JsonPropertyName("transcript")]
    public List<CallTranscriptLine>? Transcript { get; set; }

    /// <summary>
    /// The call's AI notes (preview). Present only on
    /// <see cref="CallsResource.GetAsync"/> once call summaries are switched on.
    /// </summary>
    [JsonPropertyName("summary")]
    public CallSummary? Summary { get; set; }

    /// <summary>
    /// The agent's warm handover to a person (preview). Present only on
    /// <see cref="CallsResource.GetAsync"/> when the agent handed the call over.
    /// </summary>
    [JsonPropertyName("handover")]
    public CallHandover? Handover { get; set; }

    /// <summary>
    /// How the person joins a call placed with
    /// <see cref="CallsResource.ClickToCallAsync"/>; null on every other call.
    /// </summary>
    [JsonPropertyName("connect")]
    public CallConnect? Connect { get; set; }

    /// <summary>
    /// When Sendly rings your phone for a call placed with
    /// <see cref="CallsResource.ScheduleAsync"/> (ISO 8601); null on every
    /// other call. Present before and after the call rings.
    /// </summary>
    [JsonPropertyName("scheduledAt")]
    public string? ScheduledAt { get; set; }
}

/// <summary>How the person on a click-to-call call joins it. Used in <see cref="CallConnect.Type"/>.</summary>
public static class CallConnectType
{
    /// <summary>Join from a browser with the call's join token.</summary>
    public const string Browser = "browser";

    /// <summary>Sendly rings a phone first, then dials the call's number once it picks up.</summary>
    public const string Phone = "phone";
}

/// <summary>How the person on a click-to-call call joins it. Reported as <see cref="Call.Connect"/>.</summary>
public class CallConnect
{
    /// <summary><c>browser</c> or <c>phone</c>. See <see cref="CallConnectType"/>.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>The phone Sendly rang first, in E.164 format; null for a browser call.</summary>
    [JsonPropertyName("number")]
    public string? Number { get; set; }

    /// <summary>When that phone picked up (ISO 8601); null until then, and always for a browser call.</summary>
    [JsonPropertyName("answeredAt")]
    public string? AnsweredAt { get; set; }
}

/// <summary>
/// What a browser needs to join a call placed with connect type
/// <c>browser</c>. Reported as <see cref="HumanCall.Join"/>.
/// </summary>
public class CallJoin
{
    /// <summary>A signed token that lets one browser join this call only.</summary>
    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    /// <summary>Where the Sendly calling client connects.</summary>
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    /// <summary>When the token stops working (ISO 8601), ten minutes after it was issued.</summary>
    [JsonPropertyName("expiresAt")]
    public string ExpiresAt { get; set; } = string.Empty;
}

/// <summary>
/// A call placed with <see cref="CallsResource.ClickToCallAsync"/>, as that
/// method and <see cref="CallsResource.JoinTokenAsync"/> return it.
/// </summary>
public class HumanCall : Call
{
    /// <summary>What a browser needs to join the call; null when the connect type is <c>phone</c>.</summary>
    [JsonPropertyName("join")]
    public CallJoin? Join { get; set; }
}

/// <summary>How you join a call placed with <see cref="CallsResource.ClickToCallAsync"/>.</summary>
public class CallConnectTarget
{
    /// <summary><c>browser</c> or <c>phone</c>. See <see cref="CallConnectType"/>. Required.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// The phone to ring first, in E.164 format. Required for <c>phone</c>: a
    /// US or Canadian number that isn't <c>To</c>, the <c>From</c> number or
    /// another Sendly number, and isn't on the do-not-call list.
    /// </summary>
    [JsonPropertyName("number")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Number { get; set; }

    /// <summary>Shown as the caller (1-100 characters).</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; set; }
}

/// <summary>Request to place a call that a person takes instead of an AI agent.</summary>
public class ClickToCallRequest
{
    /// <summary>Number to call, in E.164 format. US and Canada only.</summary>
    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;

    /// <summary>How you join the call. Required.</summary>
    [JsonPropertyName("connect")]
    public CallConnectTarget? Connect { get; set; }

    /// <summary>A local voice-enabled number in your workspace to call from. Optional when there is exactly one.</summary>
    [JsonPropertyName("from")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? From { get; set; }

    /// <summary>
    /// Record the call, or not; null uses the workspace setting. Nothing
    /// announces the recording, so tell the other person.
    /// </summary>
    [JsonPropertyName("record")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Record { get; set; }

    /// <summary>Longest the call may run once answered, 60-3600 seconds.</summary>
    [JsonPropertyName("maxDurationSecs")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaxDurationSecs { get; set; }

    /// <summary>Optional consent attestation, stored with the call.</summary>
    [JsonPropertyName("consent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CallConsent? Consent { get; set; }

    /// <summary>Up to 20 key/value pairs stored with the call, as on <see cref="CreateCallRequest.Metadata"/>.</summary>
    [JsonPropertyName("metadata")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, string>? Metadata { get; set; }
}

/// <summary>
/// Request to schedule a call that rings your phone first, at a time you
/// choose. <see cref="Connect"/> must have type <c>phone</c>.
/// </summary>
public class ScheduleCallRequest
{
    /// <summary>Number to call, in E.164 format. US and Canada only.</summary>
    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;

    /// <summary>Your own phone, rung first at <see cref="ScheduledAt"/>. Type must be <c>phone</c>. Required.</summary>
    [JsonPropertyName("connect")]
    public CallConnectTarget? Connect { get; set; }

    /// <summary>
    /// When to ring your phone (ISO 8601 with a time zone), from 2 minutes to
    /// 30 days ahead. Both numbers must be inside calling hours then. Required.
    /// </summary>
    [JsonPropertyName("scheduledAt")]
    public string ScheduledAt { get; set; } = string.Empty;

    /// <summary>
    /// Text your phone a reminder from the <c>From</c> number when it doesn't
    /// pick up at the scheduled time. Sent only when that number can text
    /// yours, and charged like any SMS. Null leaves the default, false.
    /// </summary>
    [JsonPropertyName("remindBySms")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? RemindBySms { get; set; }

    /// <summary>A local voice-enabled number in your workspace to call from. Optional when there is exactly one.</summary>
    [JsonPropertyName("from")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? From { get; set; }

    /// <summary>
    /// Record the call, or not; null uses the workspace setting. Nothing
    /// announces the recording, so tell the other person.
    /// </summary>
    [JsonPropertyName("record")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Record { get; set; }

    /// <summary>Longest the call may run once answered, 60-3600 seconds.</summary>
    [JsonPropertyName("maxDurationSecs")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaxDurationSecs { get; set; }

    /// <summary>Optional consent attestation, stored with the call.</summary>
    [JsonPropertyName("consent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CallConsent? Consent { get; set; }

    /// <summary>Up to 20 key/value pairs stored with the call, as on <see cref="CreateCallRequest.Metadata"/>.</summary>
    [JsonPropertyName("metadata")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, string>? Metadata { get; set; }
}

/// <summary>
/// AI-written notes on an answered call (preview), from
/// <see cref="CallsResource.SummaryAsync"/>. <see cref="Status"/> is
/// <c>none</c>, <c>pending</c>, <c>ready</c>, <c>failed</c> or <c>skipped</c>;
/// the text fields are set only when it is <c>ready</c>.
/// </summary>
public class CallSummary
{
    /// <summary>The call the notes belong to.</summary>
    [JsonPropertyName("callId")]
    public string CallId { get; set; } = string.Empty;

    /// <summary><c>none</c>, <c>pending</c>, <c>ready</c>, <c>failed</c> or <c>skipped</c>.</summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    /// <summary>What happened on the call.</summary>
    [JsonPropertyName("summary")]
    public string? Summary { get; set; }

    /// <summary>What the other party wanted.</summary>
    [JsonPropertyName("callerIntent")]
    public string? CallerIntent { get; set; }

    /// <summary>How the call ended for them.</summary>
    [JsonPropertyName("outcome")]
    public string? Outcome { get; set; }

    /// <summary>Up to 5 follow-up actions, in order.</summary>
    [JsonPropertyName("nextSteps")]
    public List<string> NextSteps { get; set; } = new();

    /// <summary><c>positive</c>, <c>neutral</c>, <c>negative</c> or <c>mixed</c>.</summary>
    [JsonPropertyName("sentiment")]
    public string? Sentiment { get; set; }

    /// <summary>When they asked to be contacted again.</summary>
    [JsonPropertyName("followUpAt")]
    public DateTime? FollowUpAt { get; set; }

    /// <summary>Why there are no notes, when failed or skipped.</summary>
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; set; }

    /// <summary>When the notes were written or given up on.</summary>
    [JsonPropertyName("completedAt")]
    public DateTime? CompletedAt { get; set; }
}

/// <summary>An AI agent's warm handover to a person (preview).</summary>
public class CallHandover
{
    /// <summary>The person's number, in E.164.</summary>
    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;

    /// <summary><c>dialing</c>, <c>connected</c> or <c>failed</c>.</summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    /// <summary>Why the agent handed over.</summary>
    [JsonPropertyName("reason")]
    public string Reason { get; set; } = string.Empty;

    /// <summary>What the agent told the person before connecting them.</summary>
    [JsonPropertyName("briefing")]
    public string Briefing { get; set; } = string.Empty;

    /// <summary><c>declined</c>, <c>no_answer</c>, <c>voicemail</c>, <c>failed</c> or <c>caller_left</c>; null unless failed.</summary>
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; set; }

    /// <summary><c>keypad</c> or <c>voice</c>; null until the person accepts.</summary>
    [JsonPropertyName("acceptedBy")]
    public string? AcceptedBy { get; set; }

    /// <summary>When the handover started.</summary>
    [JsonPropertyName("startedAt")]
    public DateTime StartedAt { get; set; }

    /// <summary>When the caller was connected.</summary>
    [JsonPropertyName("connectedAt")]
    public DateTime? ConnectedAt { get; set; }
}

/// <summary>One line of an agent call's transcript.</summary>
public class CallTranscriptLine
{
    /// <summary><c>caller</c> or <c>agent</c>.</summary>
    [JsonPropertyName("speaker")]
    public string Speaker { get; set; } = string.Empty;

    /// <summary>What was said.</summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>Milliseconds from the moment the call was answered.</summary>
    [JsonPropertyName("atMs")]
    public int AtMs { get; set; }
}

/// <summary>The kind of consent the person being called gave. Used in <see cref="CallConsent.Type"/>.</summary>
public static class CallConsentType
{
    /// <summary>Written consent, which telemarketing calls with an artificial voice need.</summary>
    public const string PriorExpressWritten = "prior_express_written";

    /// <summary>Consent that was not written, enough for calls that are not telemarketing.</summary>
    public const string PriorExpress = "prior_express";
}

/// <summary>
/// Your attestation that the person agreed to be called by an AI agent.
/// Stored with the call; the API cannot check it.
/// </summary>
public class CallConsent
{
    /// <summary>The kind of consent. See <see cref="CallConsentType"/>. Required.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>When the consent was given, as an ISO 8601 timestamp. Required; not in the future.</summary>
    [JsonPropertyName("capturedAt")]
    public string CapturedAt { get; set; } = string.Empty;

    /// <summary>
    /// Where or how the consent was captured, such as a form URL or a CRM
    /// record id (up to 500 characters).
    /// </summary>
    [JsonPropertyName("source")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Source { get; set; }
}

/// <summary>
/// Request to place a phone call handled by one of your AI agents.
/// </summary>
public class CreateCallRequest
{
    /// <summary>Number to call, in E.164 format. US and Canada only.</summary>
    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;

    /// <summary>The AI agent that talks on the call. Required.</summary>
    [JsonPropertyName("agentId")]
    public string AgentId { get; set; } = string.Empty;

    /// <summary>
    /// Your attestation that the person agreed to be called. Required,
    /// because an AI agent (Sendly's or your own) handles every call placed
    /// over the API; a call without it is refused with
    /// <c>consent_required</c> (400).
    /// </summary>
    [JsonPropertyName("consent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CallConsent? Consent { get; set; }

    /// <summary>
    /// A voice-enabled number in your workspace to call from. Required when
    /// the workspace has more than one voice-enabled number; with exactly one,
    /// that number is used.
    /// </summary>
    [JsonPropertyName("from")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? From { get; set; }

    /// <summary>
    /// Up to 2000 characters appended to the agent's instructions for this
    /// call only. Not echoed back.
    /// </summary>
    [JsonPropertyName("context")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Context { get; set; }

    /// <summary>
    /// Up to 20 key/value pairs stored with the call and echoed on every read
    /// and in every <c>call.*</c> webhook. Keys are 1-40 characters of
    /// letters, digits, <c>_ . : -</c>; values are strings up to 500 characters.
    /// </summary>
    [JsonPropertyName("metadata")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, string>? Metadata { get; set; }
}

/// <summary>
/// Filters and pagination for <see cref="CallsResource.ListAsync"/>.
/// </summary>
public class ListCallsOptions
{
    /// <summary>Maximum number of calls to return (1-100). Defaults to 50.</summary>
    public int? Limit { get; set; }

    /// <summary>Number of calls to skip for pagination. Defaults to 0.</summary>
    public int? Offset { get; set; }

    /// <summary>Only calls with this status. See <see cref="CallStatus"/>.</summary>
    public string? Status { get; set; }

    /// <summary>Only calls in this direction. See <see cref="CallDirection"/>.</summary>
    public string? Direction { get; set; }

    /// <summary>Only calls of this kind. See <see cref="CallKind"/>.</summary>
    public string? Kind { get; set; }

    /// <summary>Only calls handled by this agent.</summary>
    public string? AgentId { get; set; }

    /// <summary>
    /// Only calls answered by this kind of agent. See
    /// <see cref="VoiceAgentKind"/>. Calls from before agent kinds existed
    /// count as <c>sendly</c>.
    /// </summary>
    public string? AgentKind { get; set; }

    /// <summary>Only calls to this number (E.164, exact match).</summary>
    public string? To { get; set; }

    /// <summary>Only calls from this number (E.164, exact match).</summary>
    public string? From { get; set; }

    internal Dictionary<string, string> ToQueryParams()
    {
        var queryParams = new Dictionary<string, string>();
        if (Limit.HasValue)
            queryParams["limit"] = Limit.Value.ToString();
        if (Offset.HasValue)
            queryParams["offset"] = Offset.Value.ToString();
        if (!string.IsNullOrEmpty(Status))
            queryParams["status"] = Status;
        if (!string.IsNullOrEmpty(Direction))
            queryParams["direction"] = Direction;
        if (!string.IsNullOrEmpty(Kind))
            queryParams["kind"] = Kind;
        if (!string.IsNullOrEmpty(AgentId))
            queryParams["agentId"] = AgentId;
        if (!string.IsNullOrEmpty(AgentKind))
            queryParams["agentKind"] = AgentKind;
        if (!string.IsNullOrEmpty(To))
            queryParams["to"] = To;
        if (!string.IsNullOrEmpty(From))
            queryParams["from"] = From;
        return queryParams;
    }
}

/// <summary>Position within the full list of calls.</summary>
public class CallListPagination
{
    /// <summary>Total number of calls matching the filters.</summary>
    [JsonPropertyName("total")]
    public int Total { get; set; }

    /// <summary>The limit that was applied.</summary>
    [JsonPropertyName("limit")]
    public int Limit { get; set; }

    /// <summary>The offset that was applied.</summary>
    [JsonPropertyName("offset")]
    public int Offset { get; set; }

    /// <summary>Whether more calls follow this page.</summary>
    [JsonPropertyName("hasMore")]
    public bool HasMore { get; set; }
}

/// <summary>Response from <see cref="CallsResource.ListAsync"/>.</summary>
public class CallListResponse
{
    /// <summary>The calls, newest first.</summary>
    [JsonPropertyName("data")]
    public List<Call> Data { get; set; } = new();

    /// <summary>Where this page sits in the full list.</summary>
    [JsonPropertyName("pagination")]
    public CallListPagination Pagination { get; set; } = new();
}

/// <summary>Response from <see cref="CallsResource.RecordingAsync"/>.</summary>
public class CallRecording
{
    /// <summary>The call the recording belongs to.</summary>
    [JsonPropertyName("callId")]
    public string CallId { get; set; } = string.Empty;

    /// <summary><c>none</c>, <c>recording</c>, <c>ready</c> or <c>failed</c>. See <see cref="CallRecordingStatus"/>.</summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    /// <summary>Signed download URL, valid for five minutes. Null unless <see cref="Status"/> is <c>ready</c>.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>When <see cref="Url"/> stops working. Null unless <see cref="Status"/> is <c>ready</c>.</summary>
    [JsonPropertyName("expiresAt")]
    public DateTime? ExpiresAt { get; set; }

    /// <summary><c>audio/ogg</c> when ready, else null. Agent calls are recorded dual-channel: the agent on the left channel, the other party on the right.</summary>
    [JsonPropertyName("contentType")]
    public string? ContentType { get; set; }
}

/// <summary>What happened to a call the number forwarded.</summary>
public class CallForwarding
{
    /// <summary>The phone it rang, in E.164.</summary>
    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;

    /// <summary><c>ringing</c>, <c>answered</c>, <c>no_answer</c>, <c>busy</c>, <c>failed</c>, <c>caller_hung_up</c> or <c>skipped</c>.</summary>
    [JsonPropertyName("outcome")]
    public string Outcome { get; set; } = string.Empty;

    /// <summary>True when the caller left a voicemail.</summary>
    [JsonPropertyName("voicemailTaken")]
    public bool VoicemailTaken { get; set; }

    /// <summary>The text sent to the missed caller, or null when none was tried.</summary>
    [JsonPropertyName("missedCallText")]
    public CallForwardingMissedCallText? MissedCallText { get; set; }

    /// <summary>The forwarded phone's final SIP code when it did not answer.</summary>
    [JsonPropertyName("sipCode")]
    public int? SipCode { get; set; }
}

/// <summary>What happened to a missed-call text.</summary>
public class CallForwardingMissedCallText
{
    /// <summary><c>sent</c>, <c>skipped</c> or <c>failed</c>.</summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    /// <summary>Why it was skipped or failed, such as <c>opted_out</c>.</summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    /// <summary>The text's message id, or null when none was created.</summary>
    [JsonPropertyName("messageId")]
    public string? MessageId { get; set; }
}
