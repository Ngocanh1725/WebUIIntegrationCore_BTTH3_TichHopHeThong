using Microsoft.AspNetCore.SignalR;

namespace WebUIIntegrationCore.Hubs
{
    public class ProductHub : Hub
    {
        // AppA gọi hàm này để gửi sản phẩm
        public async Task SendProduct(string name, string price)
        {
            // Gửi đến group "Servers" (AppB), kèm theo ConnectionId của AppA
            await Clients.Group("Servers")
                         .SendAsync("ReceiveProduct", name, price, Context.ConnectionId);
        }

        // AppB gọi hàm này để gửi phản hồi về đúng AppA
        public async Task SendFeedback(string feedback, string targetConnectionId)
        {
            await Clients.Client(targetConnectionId)
                         .SendAsync("ReceiveFeedback", feedback);
        }

        // Join group
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

    }
}
