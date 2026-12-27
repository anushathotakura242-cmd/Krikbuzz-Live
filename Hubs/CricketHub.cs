
using Microsoft.AspNetCore.SignalR;

namespace Krikbuzz.API.Hubs
{
    public class CricketHub : Hub
    {
        public async Task SendBallUpdate(object ballData)
        {
            await Clients.All.SendAsync("ReceiveBallUpdate", ballData);
        }
    }
}
