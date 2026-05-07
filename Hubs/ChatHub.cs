using Microsoft.AspNetCore.SignalR;
namespace RealTimeChatProject.Hubs {
    public class ChatHub : Hub {
        private static Dictionary<string, string> OnlineUsers = new Dictionary<string, string>();

        // Mesaj Gönderme
        public async Task SendMessage(string user, string message) {
            await Clients.All.SendAsync("ReceiveMessage", user, message, DateTime.Now.ToString("HH:mm"));
        }

        // Kullanıcı bağlandığında (Online Listesi)
        public override async Task OnConnectedAsync() {
            // Kullanıcı ismi henüz gelmediği için ID ile geçici ekliyoruz
            await base.OnConnectedAsync();
        }

        public async Task JoinChat(string user) {
            if (!OnlineUsers.ContainsKey(Context.ConnectionId)) {
                OnlineUsers.Add(Context.ConnectionId, user);
            }
            await Clients.All.SendAsync("UpdateUserList", OnlineUsers.Values.ToList());
            await Clients.All.SendAsync("ReceiveMessage", "Sistem", $"{user} sohbete katıldı.", "");
        }

        public override async Task OnDisconnectedAsync(Exception exception) {
            if (OnlineUsers.ContainsKey(Context.ConnectionId)) {
                var user = OnlineUsers[Context.ConnectionId];
                OnlineUsers.Remove(Context.ConnectionId);
                await Clients.All.SendAsync("UpdateUserList", OnlineUsers.Values.ToList());
                await Clients.All.SendAsync("ReceiveMessage", "Sistem", $"{user} ayrıldı.", "");
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}
