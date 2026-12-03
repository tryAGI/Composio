
#nullable enable

namespace Composio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchToolRouterSessionBySessionIdRequestExperimental
    {
        /// <summary>
        /// Per-tool elicitation permission config. Replaces the stored block when provided. Send null to remove it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("permissions")]
        public global::Composio.PatchToolRouterSessionBySessionIdRequestExperimentalPermissions? Permissions { get; set; }

        /// <summary>
        /// Experimental base URL override for connection link redirects created from this tool-router session. When set, link creation returns `${link_url_overwrite}/link/{link_token}` instead of the default Composio Connect base URL. Use only when your integration needs links to open through a custom Connect host. Send null to remove it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("link_url_overwrite")]
        public string? LinkUrlOverwrite { get; set; }

        /// <summary>
        /// Fast mode reduces search latency. It is experimental, so tool search quality may be affected. Send null to remove the override.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fast_mode")]
        public bool? FastMode { get; set; }

        /// <summary>
        /// Set to true to stop tool search from returning cached plans (recommended_plan_steps, known_pitfalls, reference_workbench_snippets) in this session, false to return them again, or null to remove the override. Unlike fast_mode, tool search quality is unaffected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_plan_search")]
        public bool? DisablePlanSearch { get; set; }

        /// <summary>
        /// Exposes the COMPOSIO_SUBMIT_FEEDBACK helper tool in this session so the agent can report tool executions with empty, incorrect, or failed results. Replaces the stored block when provided; `enable` is required when the block is sent. Send null to remove the block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("submit_feedback")]
        public global::Composio.PatchToolRouterSessionBySessionIdRequestExperimentalSubmitFeedback? SubmitFeedback { get; set; }

        /// <summary>
        /// What session MCP does with a tool call that needs approval when the MCP client can't ask the user. deny (default) rejects the call; allow runs it without approval.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("no_elicitation_support_fallback")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Composio.JsonConverters.PatchToolRouterSessionBySessionIdRequestExperimentalNoElicitationSupportFallbackJsonConverter))]
        public global::Composio.PatchToolRouterSessionBySessionIdRequestExperimentalNoElicitationSupportFallback? NoElicitationSupportFallback { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchToolRouterSessionBySessionIdRequestExperimental" /> class.
        /// </summary>
        /// <param name="permissions">
        /// Per-tool elicitation permission config. Replaces the stored block when provided. Send null to remove it.
        /// </param>
        /// <param name="linkUrlOverwrite">
        /// Experimental base URL override for connection link redirects created from this tool-router session. When set, link creation returns `${link_url_overwrite}/link/{link_token}` instead of the default Composio Connect base URL. Use only when your integration needs links to open through a custom Connect host. Send null to remove it.
        /// </param>
        /// <param name="fastMode">
        /// Fast mode reduces search latency. It is experimental, so tool search quality may be affected. Send null to remove the override.
        /// </param>
        /// <param name="disablePlanSearch">
        /// Set to true to stop tool search from returning cached plans (recommended_plan_steps, known_pitfalls, reference_workbench_snippets) in this session, false to return them again, or null to remove the override. Unlike fast_mode, tool search quality is unaffected.
        /// </param>
        /// <param name="submitFeedback">
        /// Exposes the COMPOSIO_SUBMIT_FEEDBACK helper tool in this session so the agent can report tool executions with empty, incorrect, or failed results. Replaces the stored block when provided; `enable` is required when the block is sent. Send null to remove the block.
        /// </param>
        /// <param name="noElicitationSupportFallback">
        /// What session MCP does with a tool call that needs approval when the MCP client can't ask the user. deny (default) rejects the call; allow runs it without approval.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchToolRouterSessionBySessionIdRequestExperimental(
            global::Composio.PatchToolRouterSessionBySessionIdRequestExperimentalPermissions? permissions,
            string? linkUrlOverwrite,
            bool? fastMode,
            bool? disablePlanSearch,
            global::Composio.PatchToolRouterSessionBySessionIdRequestExperimentalSubmitFeedback? submitFeedback,
            global::Composio.PatchToolRouterSessionBySessionIdRequestExperimentalNoElicitationSupportFallback? noElicitationSupportFallback)
        {
            this.Permissions = permissions;
            this.LinkUrlOverwrite = linkUrlOverwrite;
            this.FastMode = fastMode;
            this.DisablePlanSearch = disablePlanSearch;
            this.SubmitFeedback = submitFeedback;
            this.NoElicitationSupportFallback = noElicitationSupportFallback;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchToolRouterSessionBySessionIdRequestExperimental" /> class.
        /// </summary>
        public PatchToolRouterSessionBySessionIdRequestExperimental()
        {
        }

    }
}