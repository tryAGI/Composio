
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Composio
{
    /// <summary>
    /// Detailed configuration for an authentication method
    /// </summary>
    public sealed partial class GetToolkitsBySlugResponseAuthConfigDetail
    {
        /// <summary>
        /// The type of authentication mode (e.g., OAUTH2, BASIC, API_KEY)<br/>
        /// Example: OAUTH2
        /// </summary>
        /// <example>OAUTH2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Composio.JsonConverters.GetToolkitsBySlugResponseAuthConfigDetailModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Composio.GetToolkitsBySlugResponseAuthConfigDetailMode Mode { get; set; }

        /// <summary>
        /// OAuth scopes that are always requested for this authentication method regardless of the tool-specific scopes selected, such as token-refresh (e.g. offline_access) and identity/whoami scopes. Consumers handling authentication themselves should union these with per-tool scopes.<br/>
        /// Example: [offline_access, User.Read]
        /// </summary>
        /// <example>[offline_access, User.Read]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("required_scopes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> RequiredScopes { get; set; }

        /// <summary>
        /// Field groups required for different authentication stages
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Composio.GetToolkitsBySlugResponseAuthConfigDetailFields Fields { get; set; }

        /// <summary>
        /// Configuration for proxying authentication requests to external services
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("proxy")]
        public global::Composio.GetToolkitsBySlugResponseAuthConfigDetailProxy? Proxy { get; set; }

        /// <summary>
        /// Display name for this authentication method<br/>
        /// Example: OAuth 2.0
        /// </summary>
        /// <example>OAuth 2.0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// URL to a page where users can obtain or configure credentials for this authentication method<br/>
        /// Example: https://github.com/settings/tokens
        /// </summary>
        /// <example>https://github.com/settings/tokens</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_hint_url")]
        public string? AuthHintUrl { get; set; }

        /// <summary>
        /// Whether a connection made with this authentication method can be revoked at the provider
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_connection_revoke_supported")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsConnectionRevokeSupported { get; set; }

        /// <summary>
        /// Every scope in this auth scheme's scope catalog. Null when the auth scheme has no scope catalog: not added for this toolkit yet, or the auth scheme has no scopes. An empty array means the catalog has no scopes. GET /api/v3.1/toolkits/{toolkit_slug}/scopes returns each scope's description and grant conditions.<br/>
        /// Example: [Mail.Read, Mail.Read.Shared, Mail.ReadWrite]
        /// </summary>
        /// <example>[Mail.Read, Mail.Read.Shared, Mail.ReadWrite]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("all_scopes")]
        public global::System.Collections.Generic.IList<string>? AllScopes { get; set; }

        /// <summary>
        /// Authentication URL fields for OAuth 2.0 and OAuth 1.0. We don't recommend using this field for authentication and might break post Aug 31 2025.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deprecated_auth_provider_details")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::Composio.GetToolkitsBySlugResponseAuthConfigDetailDeprecatedAuthProviderDetails? DeprecatedAuthProviderDetails { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetToolkitsBySlugResponseAuthConfigDetail" /> class.
        /// </summary>
        /// <param name="mode">
        /// The type of authentication mode (e.g., OAUTH2, BASIC, API_KEY)<br/>
        /// Example: OAUTH2
        /// </param>
        /// <param name="requiredScopes">
        /// OAuth scopes that are always requested for this authentication method regardless of the tool-specific scopes selected, such as token-refresh (e.g. offline_access) and identity/whoami scopes. Consumers handling authentication themselves should union these with per-tool scopes.<br/>
        /// Example: [offline_access, User.Read]
        /// </param>
        /// <param name="fields">
        /// Field groups required for different authentication stages
        /// </param>
        /// <param name="name">
        /// Display name for this authentication method<br/>
        /// Example: OAuth 2.0
        /// </param>
        /// <param name="isConnectionRevokeSupported">
        /// Whether a connection made with this authentication method can be revoked at the provider
        /// </param>
        /// <param name="proxy">
        /// Configuration for proxying authentication requests to external services
        /// </param>
        /// <param name="authHintUrl">
        /// URL to a page where users can obtain or configure credentials for this authentication method<br/>
        /// Example: https://github.com/settings/tokens
        /// </param>
        /// <param name="allScopes">
        /// Every scope in this auth scheme's scope catalog. Null when the auth scheme has no scope catalog: not added for this toolkit yet, or the auth scheme has no scopes. An empty array means the catalog has no scopes. GET /api/v3.1/toolkits/{toolkit_slug}/scopes returns each scope's description and grant conditions.<br/>
        /// Example: [Mail.Read, Mail.Read.Shared, Mail.ReadWrite]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetToolkitsBySlugResponseAuthConfigDetail(
            global::Composio.GetToolkitsBySlugResponseAuthConfigDetailMode mode,
            global::System.Collections.Generic.IList<string> requiredScopes,
            global::Composio.GetToolkitsBySlugResponseAuthConfigDetailFields fields,
            string name,
            bool isConnectionRevokeSupported,
            global::Composio.GetToolkitsBySlugResponseAuthConfigDetailProxy? proxy,
            string? authHintUrl,
            global::System.Collections.Generic.IList<string>? allScopes)
        {
            this.Mode = mode;
            this.RequiredScopes = requiredScopes ?? throw new global::System.ArgumentNullException(nameof(requiredScopes));
            this.Fields = fields ?? throw new global::System.ArgumentNullException(nameof(fields));
            this.Proxy = proxy;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.AuthHintUrl = authHintUrl;
            this.IsConnectionRevokeSupported = isConnectionRevokeSupported;
            this.AllScopes = allScopes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetToolkitsBySlugResponseAuthConfigDetail" /> class.
        /// </summary>
        public GetToolkitsBySlugResponseAuthConfigDetail()
        {
        }

    }
}