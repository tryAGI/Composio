
#nullable enable

namespace Composio
{
    /// <summary>
    /// User metadata (JSONB). Only the typed keys are returned.
    /// </summary>
    public sealed partial class GetAuthSessionInfoResponseOrgMemberMetadata
    {
        /// <summary>
        /// If true, the user will be redirected to the legacy dashboard at platform.composio.dev.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prefers_old_dashboard")]
        public bool? PrefersOldDashboard { get; set; }

        /// <summary>
        /// Platform the user onboarded on.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("onboarding_platform")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Composio.JsonConverters.GetAuthSessionInfoResponseOrgMemberMetadataOnboardingPlatformJsonConverter))]
        public global::Composio.GetAuthSessionInfoResponseOrgMemberMetadataOnboardingPlatform? OnboardingPlatform { get; set; }

        /// <summary>
        /// True once the user has completed the consumer onboarding flow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seen_flow_consumer")]
        public bool? SeenFlowConsumer { get; set; }

        /// <summary>
        /// True once the user has completed the developer onboarding flow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seen_flow_developer")]
        public bool? SeenFlowDeveloper { get; set; }

        /// <summary>
        /// True once the user has completed the CLI onboarding flow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seen_flow_cli")]
        public bool? SeenFlowCli { get; set; }

        /// <summary>
        /// True once the user has dismissed the Composio For You announcement modal in the developer dashboard.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seen_connect_announcement")]
        public bool? SeenConnectAnnouncement { get; set; }

        /// <summary>
        /// What the user answered to "How did you find Composio?" during onboarding.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("onboarding_source")]
        public string? OnboardingSource { get; set; }

        /// <summary>
        /// When `onboarding_source` was saved, as an ISO 8601 timestamp.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("onboarding_source_submitted_at")]
        public string? OnboardingSourceSubmittedAt { get; set; }

        /// <summary>
        /// Channel that provisioned the user, set when the user is created (e.g. `stripe_projects`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        /// True when the user row was recreated while resuming a marketplace OAuth install.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("restoredFromMarketplaceInstall")]
        public bool? RestoredFromMarketplaceInstall { get; set; }

        /// <summary>
        /// Auth source of the session that recreated the user during a marketplace install resume.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("restoredAuthSource")]
        public string? RestoredAuthSource { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAuthSessionInfoResponseOrgMemberMetadata" /> class.
        /// </summary>
        /// <param name="prefersOldDashboard">
        /// If true, the user will be redirected to the legacy dashboard at platform.composio.dev.
        /// </param>
        /// <param name="onboardingPlatform">
        /// Platform the user onboarded on.
        /// </param>
        /// <param name="seenFlowConsumer">
        /// True once the user has completed the consumer onboarding flow.
        /// </param>
        /// <param name="seenFlowDeveloper">
        /// True once the user has completed the developer onboarding flow.
        /// </param>
        /// <param name="seenFlowCli">
        /// True once the user has completed the CLI onboarding flow.
        /// </param>
        /// <param name="seenConnectAnnouncement">
        /// True once the user has dismissed the Composio For You announcement modal in the developer dashboard.
        /// </param>
        /// <param name="onboardingSource">
        /// What the user answered to "How did you find Composio?" during onboarding.
        /// </param>
        /// <param name="onboardingSourceSubmittedAt">
        /// When `onboarding_source` was saved, as an ISO 8601 timestamp.
        /// </param>
        /// <param name="source">
        /// Channel that provisioned the user, set when the user is created (e.g. `stripe_projects`).
        /// </param>
        /// <param name="restoredFromMarketplaceInstall">
        /// True when the user row was recreated while resuming a marketplace OAuth install.
        /// </param>
        /// <param name="restoredAuthSource">
        /// Auth source of the session that recreated the user during a marketplace install resume.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAuthSessionInfoResponseOrgMemberMetadata(
            bool? prefersOldDashboard,
            global::Composio.GetAuthSessionInfoResponseOrgMemberMetadataOnboardingPlatform? onboardingPlatform,
            bool? seenFlowConsumer,
            bool? seenFlowDeveloper,
            bool? seenFlowCli,
            bool? seenConnectAnnouncement,
            string? onboardingSource,
            string? onboardingSourceSubmittedAt,
            string? source,
            bool? restoredFromMarketplaceInstall,
            string? restoredAuthSource)
        {
            this.PrefersOldDashboard = prefersOldDashboard;
            this.OnboardingPlatform = onboardingPlatform;
            this.SeenFlowConsumer = seenFlowConsumer;
            this.SeenFlowDeveloper = seenFlowDeveloper;
            this.SeenFlowCli = seenFlowCli;
            this.SeenConnectAnnouncement = seenConnectAnnouncement;
            this.OnboardingSource = onboardingSource;
            this.OnboardingSourceSubmittedAt = onboardingSourceSubmittedAt;
            this.Source = source;
            this.RestoredFromMarketplaceInstall = restoredFromMarketplaceInstall;
            this.RestoredAuthSource = restoredAuthSource;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAuthSessionInfoResponseOrgMemberMetadata" /> class.
        /// </summary>
        public GetAuthSessionInfoResponseOrgMemberMetadata()
        {
        }

    }
}