using Microsoft.AspNetCore.SignalR;

namespace TARge25Shop.Controllers.Hubs
{
    public class ChatHubs : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReciveMessage", user, message);
        }
    }
}