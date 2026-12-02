using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sendly.Models;

/// <summary>The business's street address.</summary>
public class AgentBusinessAddress
{
    [JsonPropertyName("street")]
    public string Street { get; set; } = string.Empty;

    [JsonPropertyName("address2")]
    public string? Address2 { get; set; }

    [JsonPropertyName("city")]
    public string City { get; set; } = string.Empty;

    /// <summary>A US state name or its two-letter code.</summary>
    [JsonPropertyName("state")]
    public string State { get; set; } = string.Empty;

    [JsonPropertyName("zip")]
    public string Zip { get; set; } = string.Empty;

    /// <summary>An ISO country code. Defaults to US.</summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }
}

/// <summary>Who the carrier network can contact about the verification.</summary>
public class AgentBusinessContact
{
    [JsonPropertyName("firstName")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("lastName")]
    public string LastName { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>In E.164 format.</summary>
    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;
}

/// <summary>The agent's business details. They fill the hosted opt-in page and the toll-free verification.</summary>
public class AgentBusinessDetails
{
    [JsonPropertyName("businessName")]
    public string BusinessName { get; set; } = string.Empty;

    [JsonPropertyName("doingBusinessAs")]
    public string? DoingBusinessAs { get; set; }

    [JsonPropertyName("website")]
    public string Website { get; set; } = string.Empty;

    [JsonPropertyName("address")]
    public AgentBusinessAddress Address { get; set; } = new();

    [JsonPropertyName("contact")]
    public AgentBusinessContact Contact { get; set; } = new();

    /// <summary>For a US business, an EIN as 12-3456789.</summary>
    [JsonPropertyName("brn")]
    public string Brn { get; set; } = string.Empty;

    [JsonPropertyName("brnType")]
    public string? BrnType { get; set; }

    [JsonPropertyName("brnCountry")]
    public string? BrnCountry { get; set; }

    [JsonPropertyName("entityType")]
    public string? EntityType { get; set; }

    /// <summary>Such as "Insurance Services".</summary>
    [JsonPropertyName("useCase")]
    public string UseCase { get; set; } = string.Empty;

    [JsonPropertyName("useCaseSummary")]
    public string UseCaseSummary { get; set; } = string.Empty;

    [JsonPropertyName("sampleMessages")]
    public string SampleMessages { get; set; } = string.Empty;

    /// <summary>Left out, it describes the hosted opt-in page the onboarding creates.</summary>
    [JsonPropertyName("optInWorkflow")]
    public string? OptInWorkflow { get; set; }

    [JsonPropertyName("monthlyVolume")]
    public string? MonthlyVolume { get; set; }

    [JsonPropertyName("additionalInformation")]
    public string? AdditionalInformation { get; set; }

    [JsonPropertyName("ageGatedContent")]
    public bool? AgeGatedContent { get; set; }
}

/// <summary>Invites the agent to their workspace.</summary>
public class AgentInviteOptions
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>admin, member or viewer.</summary>
    [JsonPropertyName("role")]
    public string? Role { get; set; }

    [JsonPropertyName("sendEmail")]
    public bool? SendEmail { get; set; }
}

/// <summary>Creates an API key for the agent's workspace.</summary>
public class AgentApiKeyOptions
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>test or live.</summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }
}

/// <summary>The body for <c>Enterprise.Agents.OnboardAsync</c>.</summary>
public class OnboardAgentRequest
{
    /// <summary>Your id for the agent. The same id always returns the same onboarding.</summary>
    [JsonPropertyName("externalId")]
    public string ExternalId { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("business")]
    public AgentBusinessDetails Business { get; set; } = new();

    /// <summary>A number already on the workspace's verification. Left out, a toll-free number is bought, which costs money.</summary>
    [JsonPropertyName("tollFreeNumber")]
    public string? TollFreeNumber { get; set; }

    [JsonPropertyName("invite")]
    public AgentInviteOptions? Invite { get; set; }

    [JsonPropertyName("apiKey")]
    public AgentApiKeyOptions? ApiKey { get; set; }
}

/// <summary>Why a step failed.</summary>
public class AgentOnboardingStepError
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// One step: workspace, opt_in_page, phone_number, verification, invitation or api_key.
/// Status is pending, running, completed, skipped or failed.
/// </summary>
public class AgentOnboardingStep
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("startedAt")]
    public string? StartedAt { get; set; }

    [JsonPropertyName("completedAt")]
    public string? CompletedAt { get; set; }

    [JsonPropertyName("error")]
    public AgentOnboardingStepError? Error { get; set; }
}

/// <summary>The API key an onboarding created.</summary>
public class AgentOnboardingApiKey
{
    [JsonPropertyName("keyId")]
    public string KeyId { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("keyPrefix")]
    public string? KeyPrefix { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>The secret. Only on the first read after the api_key step completes.</summary>
    [JsonPropertyName("key")]
    public string? Key { get; set; }
}

/// <summary>The step that stopped a failed onboarding, and why.</summary>
public class AgentOnboardingError
{
    [JsonPropertyName("step")]
    public string Step { get; set; } = string.Empty;

    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

/// <summary>An onboarding's progress. Status is queued, running, completed or failed.</summary>
public class AgentOnboarding
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("externalId")]
    public string ExternalId { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("workspaceId")]
    public string? WorkspaceId { get; set; }

    [JsonPropertyName("optInPageUrl")]
    public string? OptInPageUrl { get; set; }

    [JsonPropertyName("tollFreeNumber")]
    public string? TollFreeNumber { get; set; }

    [JsonPropertyName("verificationId")]
    public string? VerificationId { get; set; }

    [JsonPropertyName("verificationStatus")]
    public string? VerificationStatus { get; set; }

    [JsonPropertyName("invitationId")]
    public string? InvitationId { get; set; }

    [JsonPropertyName("inviteAcceptUrl")]
    public string? InviteAcceptUrl { get; set; }

    [JsonPropertyName("apiKey")]
    public AgentOnboardingApiKey? ApiKey { get; set; }

    [JsonPropertyName("steps")]
    public List<AgentOnboardingStep> Steps { get; set; } = new();

    [JsonPropertyName("error")]
    public AgentOnboardingError? Error { get; set; }

    [JsonPropertyName("createdAt")]
    public string CreatedAt { get; set; } = string.Empty;

    [JsonPropertyName("updatedAt")]
    public string UpdatedAt { get; set; } = string.Empty;

    [JsonPropertyName("completedAt")]
    public string? CompletedAt { get; set; }

    internal static AgentOnboarding FromJson(JsonElement element, JsonSerializerOptions options)
    {
        return JsonSerializer.Deserialize<AgentOnboarding>(element.GetRawText(), options)
            ?? new AgentOnboarding();
    }
}
