#nullable enable

using System.CommandLine;

namespace Composio.CLI.Commands;

internal static partial class ProviderWebhookEndpointsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"provider-webhook-endpoints", @"Provider Webhook Endpoints endpoint commands.");
                         command.Subcommands.Add(ProviderWebhookEndpointsGetWebhookEndpointsCommandApiCommand.Create());
                         command.Subcommands.Add(ProviderWebhookEndpointsGetWebhookEndpointsByNanoIdCommandApiCommand.Create());
                         command.Subcommands.Add(ProviderWebhookEndpointsPatchWebhookEndpointsByNanoIdCommandApiCommand.Create());
                         command.Subcommands.Add(ProviderWebhookEndpointsPostWebhookEndpointsCommandApiCommand.Create());
                         command.Subcommands.Add(ProviderWebhookEndpointsPostWebhookEndpointsByNanoIdCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}