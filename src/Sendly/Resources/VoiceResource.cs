using System.Text.Json;
using Sendly.Exceptions;
using Sendly.Models;

namespace Sendly.Resources;

/// <summary>
/// Voice Resource: configure numbers, AI agents and voices for phone calls.
///
/// Everything a call depends on, configured from code: switch voice on for a
/// number and choose how it answers (<see cref="Numbers"/>), register the
/// number's emergency address, create the AI agents that talk on calls
/// (<see cref="Agents"/>), and list the voices they can speak with
/// (<see cref="Voices"/>). Place and follow calls with <c>client.Calls</c>.
///
/// Reads need an API key with the <c>calls:read</c> scope and writes
/// <c>calls:write</c>. Writes need a live key and accept an optional
/// <see cref="IdempotentRequestOptions"/>; POST requests get an idempotency
/// key automatically, while PATCH and DELETE send one only when you supply it.
/// In a team workspace, changing a number or its emergency address also needs
/// a role that can change settings, and managing agents a role that can manage
/// API keys (each agent holds its own scoped sending key); otherwise the API
/// answers 403 <c>forbidden</c>. Every call answers 404
/// (<see cref="NotFoundException"/>, <c>voice_not_enabled</c>) until voice is
/// enabled for your workspace.
/// </summary>
/// <example>
/// <code>
/// // Create an agent with one of the available voices
/// var voices = await client.Voice.Voices.ListAsync();
/// var agent = await client.Voice.Agents.CreateAsync(new CreateVoiceAgentRequest
/// {
///     Name = "Front desk",
///     Voice = voices.Data[0].Id,
///     Greeting = "Thanks for calling Acme, how can I help?",
/// });
///
/// // Register the emergency address, then have the agent answer the number
/// await client.Voice.Numbers.RegisterEmergencyAddressAsync("+15555550188", new EmergencyAddress
/// {
///     Street = "500 Example Ave",
///     City = "Austin",
///     State = "TX",
///     Zip = "78701",
/// });
/// await client.Voice.Numbers.UpdateAsync("+15555550188", new UpdateVoiceNumberRequest
/// {
///     VoiceEnabled = true,
///     VoiceMode = VoiceMode.Agent,
///     AgentId = agent.Id,
/// });
/// </code>
/// </example>
public class VoiceResource
{
    /// <summary>
    /// Voice settings and emergency addresses for the workspace's numbers.
    /// </summary>
    public VoiceNumbersResource Numbers { get; }

    /// <summary>
    /// The AI agents that answer and place calls.
    /// </summary>
    public VoiceAgentsResource Agents { get; }

    /// <summary>
    /// The voices an agent can speak with.
    /// </summary>
    public VoiceVoicesResource Voices { get; }

    /// <summary>
    /// Whether AI notes are written after each answered call (preview).
    /// </summary>
    public VoiceCallSummariesResource CallSummaries { get; }

    public VoiceResource(SendlyClient client)
    {
        Numbers = new VoiceNumbersResource(client);
        Agents = new VoiceAgentsResource(client);
        Voices = new VoiceVoicesResource(client);
        CallSummaries = new VoiceCallSummariesResource(client);
    }
}

/// <summary>
/// Whether Sendly writes AI notes after each answered call (preview). Until
/// the preview is on for the workspace, both methods fail with 404
/// <c>call_summaries_not_enabled</c>.
/// </summary>
public class VoiceCallSummariesResource
{
    private readonly SendlyClient _client;

    public VoiceCallSummariesResource(SendlyClient client)
    {
        _client = client;
    }

    /// <summary>Read the setting. Requires the <c>calls:read</c> scope.</summary>
    /// <param name="cancellationToken">Cancellation token</param>
    public async Task<VoiceCallSummarySettings> GetAsync(
        CancellationToken cancellationToken = default)
    {
        using var doc = await _client.GetAsync("/voice/call-summaries", null, cancellationToken);
        return JsonSerializer.Deserialize<VoiceCallSummarySettings>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Switch AI notes on or off. Writing them costs nothing. Requires the
    /// <c>calls:write</c> scope, a live key and a role that can change settings.
    /// </summary>
    /// <param name="enabled">True to write notes after each answered call</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public async Task<VoiceCallSummarySettings> UpdateAsync(
        bool enabled,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        using var doc = await _client.PatchAsync("/voice/call-summaries", new VoiceCallSummarySettings { Enabled = enabled }, options?.IdempotencyKey, cancellationToken);
        return JsonSerializer.Deserialize<VoiceCallSummarySettings>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }
}

/// <summary>
/// Voice settings and emergency addresses for the workspace's numbers. Every
/// method that takes a <c>number</c> accepts the number's id or its E.164
/// phone number.
/// </summary>
public class VoiceNumbersResource
{
    private readonly SendlyClient _client;

    public VoiceNumbersResource(SendlyClient client)
    {
        _client = client;
    }

    /// <summary>
    /// List the workspace's active numbers with their voice settings, in the
    /// same order as the dashboard. Requires the <c>calls:read</c> scope.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The numbers</returns>
    public async Task<VoiceNumberListResponse> ListAsync(
        CancellationToken cancellationToken = default)
    {
        using var doc = await _client.GetAsync("/voice/numbers", null, cancellationToken);
        return JsonSerializer.Deserialize<VoiceNumberListResponse>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Fetch a number's voice settings. Requires the <c>calls:read</c> scope.
    /// </summary>
    /// <param name="number">The number's id or its E.164 phone number</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The number</returns>
    /// <exception cref="ValidationException">When <paramref name="number"/> is empty</exception>
    /// <exception cref="NotFoundException">404 <c>number_not_found</c> when the number isn't active in this workspace</exception>
    public async Task<VoiceNumber> GetAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        using var doc = await _client.GetAsync(NumberPath(number), null, cancellationToken);
        return JsonSerializer.Deserialize<VoiceNumber>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Change how a number answers phone calls. Requires the
    /// <c>calls:write</c> scope and a live API key.
    ///
    /// This changes what happens when real people call the number. Turning
    /// voice on connects the number for calls before the change is saved.
    /// A mode alone is enough: <c>VoiceMode</c> <c>ring_dashboard</c> or
    /// <c>agent</c> switches voice on and <c>none</c> switches it off.
    /// <c>VoiceEnabled</c> false wins over any mode, and <c>none</c> with
    /// <c>VoiceEnabled</c> true becomes <c>ring_dashboard</c>. No idempotency
    /// key is sent unless you pass <paramref name="options"/>.
    /// </summary>
    /// <param name="number">The number's id or its E.164 phone number</param>
    /// <param name="request">The settings to change; properties left null are not sent</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The number after the change</returns>
    /// <exception cref="ValidationException">When <paramref name="number"/> is empty or <paramref name="request"/> is null; 400 <c>invalid_request</c>, <c>invalid_voice_mode</c> or <c>agent_required</c> (agent mode with no agent)</exception>
    /// <exception cref="NotFoundException">404 <c>number_not_found</c> or <c>agent_not_found</c></exception>
    /// <exception cref="SendlyException">403 <c>forbidden</c> / <c>live_key_required</c>, 409 <c>agent_disabled</c>, 503 <c>voice_attach_failed</c> (try again), 503 <c>voice_unavailable</c> (see <see cref="SendlyException.ApiErrorCode"/>). The 503 and 503 can follow a mode alone on a number whose voice is off.</exception>
    public async Task<VoiceNumber> UpdateAsync(
        string number,
        UpdateVoiceNumberRequest request,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var path = NumberPath(number);
        if (request == null)
            throw new ValidationException("Voice settings are required");

        using var doc = await _client.PatchAsync(path, request, options?.IdempotencyKey, cancellationToken);
        return JsonSerializer.Deserialize<VoiceNumber>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Register the street address emergency services are sent to when
    /// someone calls them from this number. Requires the <c>calls:write</c>
    /// scope and a live API key.
    ///
    /// A US or Canadian number needs one before it can place calls. The first
    /// registration adds $1.50 a month to the number; registering again
    /// replaces the address without adding the charge a second time. An
    /// idempotency key is generated automatically; pass
    /// <paramref name="options"/> to supply your own.
    /// </summary>
    /// <param name="number">The number's id or its E.164 phone number</param>
    /// <param name="address">The address; <c>Country</c> defaults to <c>US</c></param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The number with its <see cref="VoiceNumber.EmergencyAddress"/></returns>
    /// <exception cref="ValidationException">When <paramref name="number"/>, <c>Street</c>, <c>City</c>, <c>State</c> or <c>Zip</c> is empty; 400 <c>invalid_address</c> for a malformed field or <c>e911_not_applicable</c> for a number outside the US and Canada; 422 <c>invalid_address</c> when the address couldn't be validated, with a corrected address (or null) under <c>suggested</c> in <see cref="SendlyException.ResponseBody"/></exception>
    /// <exception cref="NotFoundException">404 <c>number_not_found</c> when the number isn't active in this workspace</exception>
    /// <exception cref="SendlyException">403 <c>forbidden</c> / <c>live_key_required</c>; 503 <c>carrier_refused</c> when the registration was refused, thrown after the client has already retried the 5xx on its own. When the message says the number couldn't be found for emergency registration, retrying won't help: contact support. When it says the address couldn't be registered or emergency calling couldn't be switched on, try again later.</exception>
    public async Task<VoiceNumber> RegisterEmergencyAddressAsync(
        string number,
        EmergencyAddress address,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var path = $"{NumberPath(number)}/emergency-address";
        if (address == null)
            throw new ValidationException("An emergency address is required");
        if (string.IsNullOrWhiteSpace(address.Street))
            throw new ValidationException("An emergency address 'street' is required");
        if (string.IsNullOrWhiteSpace(address.City))
            throw new ValidationException("An emergency address 'city' is required");
        if (string.IsNullOrWhiteSpace(address.State))
            throw new ValidationException("An emergency address 'state' is required");
        if (string.IsNullOrWhiteSpace(address.Zip))
            throw new ValidationException("An emergency address 'zip' is required");

        using var doc = await _client.PostAsync(path, address, options?.IdempotencyKey, true, cancellationToken);
        return JsonSerializer.Deserialize<VoiceNumber>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Get where a number forwards its calls. Requires the <c>calls:read</c>
    /// scope and call forwarding switched on for the workspace.
    /// </summary>
    /// <param name="number">The number's id or its E.164 phone number</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The forwarding settings</returns>
    /// <exception cref="NotFoundException">404 <c>forwarding_not_enabled</c>, <c>number_not_found</c> or <c>forwarding_not_found</c></exception>
    public async Task<VoiceForwarding> GetForwardingAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        using var doc = await _client.GetAsync($"{NumberPath(number)}/forwarding", null, cancellationToken);
        return JsonSerializer.Deserialize<VoiceForwarding>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Forward a number's calls to another phone, with voicemail and a
    /// missed-call text for callers nobody answers. Saving turns forwarding
    /// on: voice is switched on and the mode becomes <c>forward</c>. Requires
    /// the <c>calls:write</c> scope and a live API key.
    /// </summary>
    /// <param name="number">The number's id or its E.164 phone number</param>
    /// <param name="request">The settings; <c>ForwardTo</c> is required</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The saved settings</returns>
    /// <exception cref="ValidationException">When <paramref name="number"/> or <c>ForwardTo</c> is empty; 400 <c>invalid_request</c> or <c>invalid_forward_to</c></exception>
    /// <exception cref="NotFoundException">404 <c>forwarding_not_enabled</c> or <c>number_not_found</c></exception>
    public async Task<VoiceForwarding> SetForwardingAsync(
        string number,
        SetVoiceForwardingRequest request,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var path = $"{NumberPath(number)}/forwarding";
        if (request == null || string.IsNullOrWhiteSpace(request.ForwardTo))
            throw new ValidationException("A 'ForwardTo' phone number is required");

        using var doc = await _client.PutAsync(path, request, options?.IdempotencyKey, cancellationToken);
        return JsonSerializer.Deserialize<VoiceForwarding>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Stop forwarding a number's calls and remove its settings. A number
    /// that was forwarding goes back to ringing the dashboard.
    /// </summary>
    /// <param name="number">The number's id or its E.164 phone number</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The number after the change</returns>
    /// <exception cref="NotFoundException">404 <c>forwarding_not_found</c>, <c>forwarding_not_enabled</c> or <c>number_not_found</c></exception>
    public async Task<VoiceNumber> DeleteForwardingAsync(
        string number,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        using var doc = await _client.DeleteAsync($"{NumberPath(number)}/forwarding", options?.IdempotencyKey, cancellationToken);
        return JsonSerializer.Deserialize<VoiceNumber>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    private static string NumberPath(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new ValidationException("A number is required: the number's id or its E.164 phone number");
        return $"/voice/numbers/{Uri.EscapeDataString(number)}";
    }
}

/// <summary>
/// The AI agents that answer and place calls: list, create, update, test and delete.
/// </summary>
public class VoiceAgentsResource
{
    private readonly SendlyClient _client;

    public VoiceAgentsResource(SendlyClient client)
    {
        _client = client;
    }

    /// <summary>
    /// List the workspace's AI agents with their call stats. Requires the
    /// <c>calls:read</c> scope.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The agents</returns>
    public async Task<VoiceAgentListResponse> ListAsync(
        CancellationToken cancellationToken = default)
    {
        using var doc = await _client.GetAsync("/voice/agents", null, cancellationToken);
        return JsonSerializer.Deserialize<VoiceAgentListResponse>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Create an AI agent. Requires the <c>calls:write</c> scope and a live
    /// API key.
    ///
    /// The agent answers real callers on any number pointed at it and talks on
    /// the calls you place with it. Each agent gets its own scoped sending key
    /// so it can text callers; <see cref="VoiceAgent.CanSendSms"/> says whether
    /// it has one. A workspace can have up to 20 agents. An idempotency key is
    /// generated automatically; pass <paramref name="options"/> to supply your
    /// own.
    ///
    /// To bring your own agent, set <c>Kind</c> to <c>custom_llm</c>,
    /// <c>sip</c> or <c>websocket</c> and pass the matching
    /// <c>Connection</c>. The response then carries
    /// <see cref="VoiceAgent.SigningSecret"/>, which Sendly signs every request
    /// to your agent with. Save it now; it is never shown again.
    /// </summary>
    /// <param name="request">The agent's name, voice, greeting, instructions, tools, and for your own agent its kind and connection</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The new agent, with its signing secret when it is one of your own</returns>
    /// <exception cref="ValidationException">When <c>Name</c> is empty; 400 <c>invalid_request</c> naming the field the API rejected, including <c>connection.&lt;field&gt;: &lt;reason&gt;</c> when the connection is missing or breaks a rule</exception>
    /// <exception cref="SendlyException">403 <c>forbidden</c> / <c>live_key_required</c>, 403 <c>byo_agents_not_enabled</c> when <c>Kind</c> is one of your own and the workspace's bring-your-own-agent feature is off, 409 <c>agent_limit</c> when the workspace already has 20 agents</exception>
    public async Task<VoiceAgent> CreateAsync(
        CreateVoiceAgentRequest request,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request?.Name))
            throw new ValidationException("An agent 'name' is required");

        using var doc = await _client.PostAsync("/voice/agents", request, options?.IdempotencyKey, true, cancellationToken);
        return JsonSerializer.Deserialize<VoiceAgent>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Fetch one agent. Requires the <c>calls:read</c> scope.
    /// </summary>
    /// <param name="id">Agent identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The agent</returns>
    /// <exception cref="ValidationException">When <paramref name="id"/> is empty</exception>
    /// <exception cref="NotFoundException">404 <c>agent_not_found</c> when the agent isn't in this workspace</exception>
    public async Task<VoiceAgent> GetAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        using var doc = await _client.GetAsync(AgentPath(id), null, cancellationToken);
        return JsonSerializer.Deserialize<VoiceAgent>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Update an agent. Requires the <c>calls:write</c> scope and a live API
    /// key.
    ///
    /// Only the properties you set are sent; tools you leave null keep their
    /// current values, and a connection with the same kind is merged into the
    /// saved one. Changes apply to the next call the agent takes. Switching a
    /// <c>sendly</c> agent to one of your own, or setting
    /// <c>RotateSigningSecret</c>, makes a signing secret that the response
    /// carries once on <see cref="VoiceAgent.SigningSecret"/>. No idempotency
    /// key is sent unless you pass <paramref name="options"/>.
    /// </summary>
    /// <param name="id">Agent identifier</param>
    /// <param name="request">Any subset of the create fields, and optionally <c>RotateSigningSecret</c></param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The agent after the change, with its signing secret when one was just made</returns>
    /// <exception cref="ValidationException">When <paramref name="id"/> is empty or <paramref name="request"/> is null; 400 <c>invalid_request</c> naming the field the API rejected, including <c>connection.&lt;field&gt;: &lt;reason&gt;</c>, a connection missing when the kind changes, or <c>RotateSigningSecret</c> on a <c>sendly</c> agent</exception>
    /// <exception cref="NotFoundException">404 <c>agent_not_found</c> when the agent isn't in this workspace</exception>
    /// <exception cref="SendlyException">403 <c>forbidden</c> / <c>live_key_required</c>, 403 <c>byo_agents_not_enabled</c> when the request sets one of your own kinds, a connection or <c>RotateSigningSecret</c> and the workspace's bring-your-own-agent feature is off</exception>
    public async Task<VoiceAgent> UpdateAsync(
        string id,
        UpdateVoiceAgentRequest request,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var path = AgentPath(id);
        if (request == null)
            throw new ValidationException("Agent details are required");

        using var doc = await _client.PatchAsync(path, request, options?.IdempotencyKey, cancellationToken);
        return JsonSerializer.Deserialize<VoiceAgent>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Test your own agent's connection the way a call would reach it, without
    /// placing one. Requires the <c>calls:write</c> scope and a live API key.
    ///
    /// <c>custom_llm</c> gets a signed, streamed chat completion with a test
    /// message. <c>websocket</c> gets a signed connection with
    /// <c>connected</c>, a <c>start</c> carrying <c>test: true</c>, half a
    /// second of silence and a <c>stop</c> with reason <c>test_finished</c>.
    /// <c>sip</c> gets an <c>OPTIONS</c> request, answered with the saved
    /// credentials if the server asks; a SIP server answering shows the
    /// address and credentials work, not which agent picks up.
    ///
    /// Pass <c>Connection</c> to test settings before saving them. A workspace
    /// can run 10 tests a minute. A failed test is still a successful request:
    /// check <see cref="VoiceAgentTest.Ok"/>. No idempotency key is sent.
    /// </summary>
    /// <param name="id">Agent identifier</param>
    /// <param name="request">Optional settings to test instead of the saved ones</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>What the test found; check <see cref="VoiceAgentTest.Ok"/></returns>
    /// <exception cref="ValidationException">When <paramref name="id"/> is empty; 400 <c>invalid_request</c> when the agent is a <c>sendly</c> agent and no <c>Kind</c> was sent, or <c>Connection</c> breaks a rule</exception>
    /// <exception cref="NotFoundException">404 <c>agent_not_found</c> when the agent isn't in this workspace</exception>
    /// <exception cref="RateLimitException">429 <c>rate_limit_exceeded</c> after 10 tests in a minute</exception>
    /// <exception cref="SendlyException">403 <c>forbidden</c> / <c>live_key_required</c>, 403 <c>byo_agents_not_enabled</c> when the workspace's bring-your-own-agent feature is off</exception>
    /// <example>
    /// <code>
    /// var result = await client.Voice.Agents.TestAsync("3c4d5e6f-7081-4293-a4b5-c6d7e8f90a1b");
    /// if (!result.Ok) Console.WriteLine($"{result.Outcome}: {result.Message}");
    ///
    /// // Try a new address before saving it
    /// await client.Voice.Agents.TestAsync("3c4d5e6f-7081-4293-a4b5-c6d7e8f90a1b", new TestVoiceAgentRequest
    /// {
    ///     Connection = new VoiceAgentSipConnectionInput { Uri = "sip:+15125550100@sip.example.com", Transport = SipTransport.Tls },
    /// });
    /// </code>
    /// </example>
    public async Task<VoiceAgentTest> TestAsync(
        string id,
        TestVoiceAgentRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        var path = $"{AgentPath(id)}/test";

        using var doc = await _client.PostAsync(path, request ?? new TestVoiceAgentRequest(), null, autoIdempotencyKey: false, cancellationToken);
        return JsonSerializer.Deserialize<VoiceAgentTest>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    /// <summary>
    /// Delete an agent and revoke its sending key. Requires the
    /// <c>calls:write</c> scope and a live API key.
    ///
    /// An agent that still answers a number can't be deleted: point those
    /// numbers at another agent or back to the team first with
    /// <see cref="VoiceNumbersResource.UpdateAsync"/>. No idempotency key is
    /// sent unless you pass <paramref name="options"/>.
    /// </summary>
    /// <param name="id">Agent identifier</param>
    /// <param name="options">Optional idempotency key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Deletion confirmation</returns>
    /// <exception cref="ValidationException">When <paramref name="id"/> is empty</exception>
    /// <exception cref="NotFoundException">404 <c>agent_not_found</c> when the agent isn't in this workspace</exception>
    /// <exception cref="SendlyException">403 <c>forbidden</c> / <c>live_key_required</c>, 409 <c>agent_in_use</c> while a number answers with the agent; the numbers are listed under <c>numbers</c> in <see cref="SendlyException.ResponseBody"/></exception>
    public async Task<DeletedVoiceAgent> DeleteAsync(
        string id,
        IdempotentRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        using var doc = await _client.DeleteAsync(AgentPath(id), options?.IdempotencyKey, cancellationToken);
        return JsonSerializer.Deserialize<DeletedVoiceAgent>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }

    private static string AgentPath(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ValidationException("Agent ID is required");
        return $"/voice/agents/{Uri.EscapeDataString(id)}";
    }
}

/// <summary>
/// The voices an agent can speak with.
/// </summary>
public class VoiceVoicesResource
{
    private readonly SendlyClient _client;

    public VoiceVoicesResource(SendlyClient client)
    {
        _client = client;
    }

    /// <summary>
    /// List the voices an agent can speak with. Pass a voice's
    /// <see cref="Voice.Id"/> as <c>Voice</c> when creating or updating an
    /// agent. Requires the <c>calls:read</c> scope.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The voices</returns>
    public async Task<VoiceListResponse> ListAsync(
        CancellationToken cancellationToken = default)
    {
        using var doc = await _client.GetAsync("/voice/voices", null, cancellationToken);
        return JsonSerializer.Deserialize<VoiceListResponse>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }
}
