
#nullable enable

namespace Composio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchToolRouterSessionBySessionIdRequestManageConnections
    {
        /// <summary>
        /// Whether to enable the connection manager for automatic connection handling. If true, we will provide a tool your agent can use to initiate connections to toolkits if it doesnt exist. If set to false, then you have to manage connections manually. Send null to restore the default (true).<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable")]
        public bool? Enable { get; set; }

        /// <summary>
        /// The URL to redirect to after a user completes authentication for a connected account. This allows you to handle the auth callback in your own application. Send null to remove it.<br/>
        /// Example: https://your-app.com/auth/callback
        /// </summary>
        /// <example>https://your-app.com/auth/callback</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("callback_url")]
        public string? CallbackUrl { get; set; }

        /// <summary>
        /// When true, the COMPOSIO_WAIT_FOR_CONNECTIONS tool is available for agents to poll connection status after sharing auth URLs. Default is false (disabled). May not work reliably with GPT models.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_wait_for_connections")]
        public bool? EnableWaitForConnections { get; set; }

        /// <summary>
        /// Enable the "remove" action in COMPOSIO_MANAGE_CONNECTIONS to allow deleting connected accounts. Defaults to true. Send null to restore the default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_connection_removal")]
        public bool? EnableConnectionRemoval { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchToolRouterSessionBySessionIdRequestManageConnections" /> class.
        /// </summary>
        /// <param name="enable">
        /// Whether to enable the connection manager for automatic connection handling. If true, we will provide a tool your agent can use to initiate connections to toolkits if it doesnt exist. If set to false, then you have to manage connections manually. Send null to restore the default (true).<br/>
        /// Example: true
        /// </param>
        /// <param name="callbackUrl">
        /// The URL to redirect to after a user completes authentication for a connected account. This allows you to handle the auth callback in your own application. Send null to remove it.<br/>
        /// Example: https://your-app.com/auth/callback
        /// </param>
        /// <param name="enableWaitForConnections">
        /// When true, the COMPOSIO_WAIT_FOR_CONNECTIONS tool is available for agents to poll connection status after sharing auth URLs. Default is false (disabled). May not work reliably with GPT models.<br/>
        /// Example: false
        /// </param>
        /// <param name="enableConnectionRemoval">
        /// Enable the "remove" action in COMPOSIO_MANAGE_CONNECTIONS to allow deleting connected accounts. Defaults to true. Send null to restore the default.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchToolRouterSessionBySessionIdRequestManageConnections(
            bool? enable,
            string? callbackUrl,
            bool? enableWaitForConnections,
            bool? enableConnectionRemoval)
        {
            this.Enable = enable;
            this.CallbackUrl = callbackUrl;
            this.EnableWaitForConnections = enableWaitForConnections;
            this.EnableConnectionRemoval = enableConnectionRemoval;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchToolRouterSessionBySessionIdRequestManageConnections" /> class.
        /// </summary>
        public PatchToolRouterSessionBySessionIdRequestManageConnections()
        {
        }

    }
}