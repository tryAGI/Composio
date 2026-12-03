#nullable enable

namespace Composio
{
    public partial interface IToolRouterClient
    {
        /// <summary>
        /// Patch a tool router session config<br/>
        /// Partially updates the configuration of an existing tool router session. Only the fields provided in the request body will be updated. Send null for any nullable setting to remove its override and restore its default. Uses optimistic concurrency control to prevent lost updates. The previous config is stored in config history.
        /// </summary>
        /// <param name="sessionId">
        /// The unique identifier of the tool router session<br/>
        /// Example: trs_1a2b3c4d5e6f
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Composio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Composio.PatchToolRouterSessionBySessionIdResponse> PatchToolRouterSessionBySessionIdAsync(
            string sessionId,

            global::Composio.PatchToolRouterSessionBySessionIdRequest request,
            global::Composio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a tool router session config<br/>
        /// Partially updates the configuration of an existing tool router session. Only the fields provided in the request body will be updated. Send null for any nullable setting to remove its override and restore its default. Uses optimistic concurrency control to prevent lost updates. The previous config is stored in config history.
        /// </summary>
        /// <param name="sessionId">
        /// The unique identifier of the tool router session<br/>
        /// Example: trs_1a2b3c4d5e6f
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Composio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Composio.AutoSDKHttpResponse<global::Composio.PatchToolRouterSessionBySessionIdResponse>> PatchToolRouterSessionBySessionIdAsResponseAsync(
            string sessionId,

            global::Composio.PatchToolRouterSessionBySessionIdRequest request,
            global::Composio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch a tool router session config<br/>
        /// Partially updates the configuration of an existing tool router session. Only the fields provided in the request body will be updated. Send null for any nullable setting to remove its override and restore its default. Uses optimistic concurrency control to prevent lost updates. The previous config is stored in config history.
        /// </summary>
        /// <param name="sessionId">
        /// The unique identifier of the tool router session<br/>
        /// Example: trs_1a2b3c4d5e6f
        /// </param>
        /// <param name="toolkits">
        /// Toolkit configuration - specify either enable toolkits (allowlist) or disable toolkits (denylist). Mutually exclusive. Experimentally, it can also list toolkits whose tools need approval, with or without a filter.
        /// </param>
        /// <param name="authConfigs">
        /// The auth configs to use for the session. This will override the default behavior and use the given auth config when specific toolkits are being executed<br/>
        /// Example: {"gmail":"ac_1a2b3c4d5e6f","slack":"ac_7g8h9i0j1k2l"}
        /// </param>
        /// <param name="connectedAccounts">
        /// Per-toolkit connected account override (single nano-ID). Each connected account must exist (not deleted or disabled) and belong to the same `user_id` as the session.<br/>
        /// Example: {"github":"ca_3m4n5o6p7q8r"}
        /// </param>
        /// <param name="instant">
        /// Controls instant usage, subject to project permission and session toolkit and tool restrictions. False disables instant usage. Omission on create or an empty object enables it with charges hidden. On PATCH, omitted fields are preserved; an object re-enables a disabled setting.
        /// </param>
        /// <param name="manageConnections"></param>
        /// <param name="tools">
        /// Tool-level configuration per toolkit. Allows you to enable, disable, or filter by tags for specific tools within each toolkit, and experimentally to list tools that need approval. Every tool slug must be a valid Composio tool slug for that toolkit — invalid or typo'd slugs fail session creation with a clear error listing which ones didn't match.
        /// </param>
        /// <param name="tags">
        /// Session-wide tags for filtering tools. Array format is treated as an enabled list. Object format supports `enable` (a tool must have at least one) and `disable` (a tool must have none), and experimentally the tags whose tools need approval. If a toolkit sets `tools.&lt;toolkit&gt;.tags`, its tools use that object instead of this one.<br/>
        /// Example: {"disable":["openWorldHint"],"require_approval":["destructiveHint"]}
        /// </param>
        /// <param name="workbench"></param>
        /// <param name="multiAccount"></param>
        /// <param name="proxyExecute"></param>
        /// <param name="preload">
        /// Preload configuration for Composio tools. Controls which tools appear in `session.tools` and the MCP server tool list so the agent can call them directly without going through search first. Custom tools use `preload` on the custom tool/toolkit definition instead. Not supported when multi-account is enabled. Each preloaded tool adds to the agent context window, so keep the list at or under ~20 tools.
        /// </param>
        /// <param name="hooks">
        /// Hooks that run on this session's tool calls. A hook can block a call before it runs, or block its result before the agent sees it.
        /// </param>
        /// <param name="experimental"></param>
        /// <param name="expectedConfigVersion">
        /// Apply the patch only if the session's current config_version equals this value. If the session changed since you read it, the request fails with 409 and nothing is written. Re-fetch the session and retry. Omit to apply the patch to the latest config.<br/>
        /// Example: 3
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Composio.PatchToolRouterSessionBySessionIdResponse> PatchToolRouterSessionBySessionIdAsync(
            string sessionId,
            global::Composio.AnyOf<global::Composio.PatchToolRouterSessionBySessionIdRequestToolkitsVariant1, global::Composio.PatchToolRouterSessionBySessionIdRequestToolkitsVariant2, global::Composio.PatchToolRouterSessionBySessionIdRequestToolkitsVariant3>? toolkits = default,
            global::System.Collections.Generic.Dictionary<string, string>? authConfigs = default,
            global::System.Collections.Generic.Dictionary<string, string>? connectedAccounts = default,
            global::Composio.AnyOf<bool?, global::Composio.PatchToolRouterSessionBySessionIdRequestInstant>? instant = default,
            global::Composio.PatchToolRouterSessionBySessionIdRequestManageConnections? manageConnections = default,
            object? tools = default,
            global::Composio.AnyOf<global::System.Collections.Generic.IList<global::Composio.PatchToolRouterSessionBySessionIdRequestTag>, global::Composio.PatchToolRouterSessionBySessionIdRequestTags>? tags = default,
            global::Composio.PatchToolRouterSessionBySessionIdRequestWorkbench? workbench = default,
            global::Composio.PatchToolRouterSessionBySessionIdRequestMultiAccount? multiAccount = default,
            global::Composio.PatchToolRouterSessionBySessionIdRequestProxyExecute? proxyExecute = default,
            global::Composio.PatchToolRouterSessionBySessionIdRequestPreload? preload = default,
            global::System.Collections.Generic.IList<global::Composio.OneOf<global::Composio.PatchToolRouterSessionBySessionIdRequestHookVariant1, global::Composio.PatchToolRouterSessionBySessionIdRequestHookVariant2>>? hooks = default,
            global::Composio.PatchToolRouterSessionBySessionIdRequestExperimental? experimental = default,
            int? expectedConfigVersion = default,
            global::Composio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}