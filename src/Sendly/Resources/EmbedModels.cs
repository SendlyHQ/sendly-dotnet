using System.Text.Json.Serialization;

namespace Sendly.Resources;

/// <summary>
/// Components an embed session can show. Values are plain strings so a
/// component added later still deserializes.
/// </summary>
public static class EmbedComponent
{
    /// <summary>One contact's thread with a composer. Needs <see cref="CreateEmbedSessionRequest.ContactPhone"/>.</summary>
    public const string Conversation = "conversation";

    /// <summary>The workspace's SMS conversations.</summary>
    public const string Inbox = "inbox";

    /// <summary>Where the workspace's number verification stands.</summary>
    public const string VerificationStatus = "verification-status";

    /// <summary>Shown disabled until calling from an embed is available.</summary>
    public const string CallButton = "call-button";
}

/// <summary>Error codes the embed endpoint returns.</summary>
public static class EmbedErrorCode
{
    /// <summary>Embedded components are off for the account (404).</summary>
    public const string EmbedNotEnabled = "embed_not_enabled";

    /// <summary>An origin is not on the workspace's allowed list (422).</summary>
    public const string OriginNotAllowed = "origin_not_allowed";

    /// <summary>Sessions cannot be created right now; retry later (503).</summary>
    public const string EmbedUnavailable = "embed_unavailable";
}

/// <summary>How embedded components look. Leave a field null for its default.</summary>
public class EmbedThemeInput
{
    /// <summary>Accent color as a hex code, such as <c>#2563eb</c>.</summary>
    [JsonPropertyName("accentColor")]
    public string? AccentColor { get; set; }

    /// <summary><c>light</c>, <c>dark</c> or <c>system</c> (the default).</summary>
    [JsonPropertyName("appearance")]
    public string? Appearance { get; set; }

    /// <summary><c>none</c>, <c>sm</c>, <c>md</c> (the default), <c>lg</c> or <c>full</c>.</summary>
    [JsonPropertyName("radius")]
    public string? Radius { get; set; }
}

/// <summary>Request for <see cref="EmbedResource.CreateSessionAsync"/>.</summary>
public class CreateEmbedSessionRequest
{
    /// <summary>Components the session may show. See <see cref="EmbedComponent"/>.</summary>
    [JsonPropertyName("components")]
    public List<string> Components { get; set; } = new();

    /// <summary>1 to 5 https origins (scheme and host only) allowed to frame the components.</summary>
    [JsonPropertyName("allowedOrigins")]
    public List<string> AllowedOrigins { get; set; } = new();

    /// <summary>The contact to show, in E.164 format. Required for the conversation component.</summary>
    [JsonPropertyName("contactPhone")]
    public string? ContactPhone { get; set; }

    /// <summary>With an enterprise master key, a workspace the enterprise owns.</summary>
    [JsonPropertyName("workspaceId")]
    public string? WorkspaceId { get; set; }

    /// <summary>Minutes until the session expires. 15 by default, 60 at most.</summary>
    [JsonPropertyName("expiresInMinutes")]
    public int? ExpiresInMinutes { get; set; }

    /// <summary>Hide the composer so the components only show messages.</summary>
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; set; }

    /// <summary>How the components look.</summary>
    [JsonPropertyName("theme")]
    public EmbedThemeInput? Theme { get; set; }
}

/// <summary>The theme a session resolved. The accent color is null for the default.</summary>
public class EmbedTheme
{
    [JsonPropertyName("accentColor")]
    public string? AccentColor { get; set; }

    [JsonPropertyName("appearance")]
    public string Appearance { get; set; } = string.Empty;

    [JsonPropertyName("radius")]
    public string Radius { get; set; } = string.Empty;
}

/// <summary>
/// A short-lived session for showing Sendly components inside your own app.
/// Hand <see cref="Token"/> or a URL from <see cref="Urls"/> to the browser,
/// never your API key.
/// </summary>
public class EmbedSession
{
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    [JsonPropertyName("workspaceId")]
    public string WorkspaceId { get; set; } = string.Empty;

    [JsonPropertyName("components")]
    public List<string> Components { get; set; } = new();

    [JsonPropertyName("allowedOrigins")]
    public List<string> AllowedOrigins { get; set; } = new();

    [JsonPropertyName("contactPhone")]
    public string? ContactPhone { get; set; }

    [JsonPropertyName("readOnly")]
    public bool ReadOnly { get; set; }

    [JsonPropertyName("theme")]
    public EmbedTheme Theme { get; set; } = new();

    /// <summary>Each component mapped to a ready-to-frame page.</summary>
    [JsonPropertyName("urls")]
    public Dictionary<string, string> Urls { get; set; } = new();

    [JsonPropertyName("testMode")]
    public bool TestMode { get; set; }

    [JsonPropertyName("expiresAt")]
    public string ExpiresAt { get; set; } = string.Empty;

    [JsonPropertyName("createdAt")]
    public string CreatedAt { get; set; } = string.Empty;
}
