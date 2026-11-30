using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

namespace Gclopes.FinVault.DocumentIngestion.Hubs;

// Pure server -> client push channel: broadcasts a "documentProcessed" event to every connected
// PDF Upload Centre client whenever the PdfParser reports a document as finished (success or
// error), so the import history updates live instead of the frontend having to poll for it.
// No client-invokable methods are needed yet.
[Authorize]
public class DocumentProcessingHub : Hub
{
    public static string GetUserGroup(string userId) => $"user:{userId}";

    public override async Task OnConnectedAsync()
    {
        if (string.IsNullOrWhiteSpace(Context.UserIdentifier))
        {
            throw new HubException("The authenticated connection has no user identifier.");
        }

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            GetUserGroup(Context.UserIdentifier));
        await base.OnConnectedAsync();
    }
}
