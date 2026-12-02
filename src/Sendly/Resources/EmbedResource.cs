using System.Text.Json;
using Sendly.Exceptions;

namespace Sendly.Resources;

/// <summary>
/// Embed Resource: short-lived sessions that show Sendly components (a
/// conversation, an inbox, the verification status) inside your own app.
/// Needs the <c>sms:read</c> and <c>sms:send</c> scopes. While embedded
/// components are off for your account, calls throw a
/// <see cref="NotFoundException"/> with code <c>embed_not_enabled</c>.
/// </summary>
/// <example>
/// <code>
/// var session = await client.Embed.CreateSessionAsync(new CreateEmbedSessionRequest
/// {
///     Components = { EmbedComponent.Conversation },
///     ContactPhone = "+15555550123",
///     AllowedOrigins = { "https://crm.example.com" },
/// });
/// var iframeSrc = session.Urls[EmbedComponent.Conversation];
/// </code>
/// </example>
public class EmbedResource
{
    private readonly SendlyClient _client;

    public EmbedResource(SendlyClient client)
    {
        _client = client;
    }

    /// <summary>Create an embed session.</summary>
    /// <param name="request">The session to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The session, with its token and a URL per component</returns>
    public async Task<EmbedSession> CreateSessionAsync(
        CreateEmbedSessionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request == null || request.Components.Count == 0)
            throw new ValidationException("At least one component is required");
        if (request.AllowedOrigins.Count == 0)
            throw new ValidationException("At least one allowed origin is required");
        if (request.Components.Contains(EmbedComponent.Conversation) && string.IsNullOrWhiteSpace(request.ContactPhone))
            throw new ValidationException("ContactPhone is required for the conversation component");

        using var doc = await _client.PostAsync("/embed/sessions", request, cancellationToken);
        return JsonSerializer.Deserialize<EmbedSession>(doc.RootElement.GetRawText(), _client.JsonOptions)!;
    }
}
