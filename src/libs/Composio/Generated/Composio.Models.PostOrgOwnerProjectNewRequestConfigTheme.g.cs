
#nullable enable

namespace Composio
{
    /// <summary>
    /// Theme of the hosted Connect Link page. Design it in the Composio dashboard under project Settings → White Labeling, switch the theme editor to JSON, click Copy for API, and send the copied JSON unchanged. Treat the value as opaque. A theme that is invalid or fails the contrast check renders as the default theme. Requires a paid plan.
    /// </summary>
    public sealed partial class PostOrgOwnerProjectNewRequestConfigTheme
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}