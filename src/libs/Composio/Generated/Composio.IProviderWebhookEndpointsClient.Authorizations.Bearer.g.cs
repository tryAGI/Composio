
#nullable enable

namespace Composio
{
    public partial interface IProviderWebhookEndpointsClient
    {
        /// <summary>
        /// Authorize using bearer authentication.
        /// </summary>
        /// <param name="apiKey"></param>

        public void AuthorizeUsingBearer(
            string apiKey);
    }
}