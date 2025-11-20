using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace ChatHubServer.Hubs
{
    public class ChatHub : Hub
    {
        // 🔐 儲存所有使用者的連線資訊：username → connectionId
        private static readonly ConcurrentDictionary<string, string> _connections = new();

        // 📌 固定客服名稱（前端連線時會用這個名稱）
        private const string CustomerServiceName = "客服";

        // 🔌 使用者連線時觸發
        public override async Task OnConnectedAsync()
        {
            // 從 URL 參數取得 username（例如：?username=小白）
            var username = Context.GetHttpContext()?.Request.Query["username"].ToString();

            if (!string.IsNullOrWhiteSpace(username))
            {
                // 將 username 與 connectionId 存入字典
                _connections[username] = Context.ConnectionId;
                Console.WriteLine($"✅ 使用者 [{username}] 已連線");
            }

            await base.OnConnectedAsync();
        }
        // ✅ 加入房間（每位使用者一個獨立房間）
        public async Task JoinRoom(string roomId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
            Console.WriteLine($"🔔 使用者加入房間：{roomId}");
        }

        // 🔌 使用者斷線時觸發
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // 找出斷線的使用者名稱
            var kv = _connections.FirstOrDefault(kv => kv.Value == Context.ConnectionId);

            if (!string.IsNullOrEmpty(kv.Key))
            {
                // 從字典中移除該使用者
                _connections.TryRemove(kv.Key, out _);
                Console.WriteLine($"❌ 使用者 [{kv.Key}] 已離線");
            }

            await base.OnDisconnectedAsync(exception);
        }

        // 📩 使用者傳訊息給客服
        public async Task SendToCustomerService(string fromUser, string message)
        {
            if (_connections.TryGetValue(CustomerServiceName, out var customerConnId))
            {
                // ✅ 傳送給客服
                await Clients.Client(customerConnId)
                    .SendAsync("ReceivePrivateMessage", fromUser, message);

                // ✅ 通知客服「誰傳了新訊息」
                await Clients.Client(customerConnId)
                    .SendAsync("NotifyNewMessage", fromUser);

                // ✅ 自己顯示這則訊息
                await Clients.Caller
                    .SendAsync("ReceivePrivateMessage", fromUser, message);
            }
            else
            {
                await Clients.Caller.SendAsync("ReceivePrivateMessage", "系統", "客服目前不在線上。");
            }
        }


        // 📩 客服回覆使用者
        public async Task ReplyToUser(string toUser, string message)
        {
            // 檢查使用者是否在線上
            if (_connections.TryGetValue(toUser, out var connId))
            {
                // 傳訊息給使用者
                await Clients.Client(connId)
                    .SendAsync("ReceivePrivateMessage", CustomerServiceName, message);

                // 同時也回傳給自己（客服端顯示自己發的訊息）
                await Clients.Caller
                    .SendAsync("ReceivePrivateMessage", CustomerServiceName, message);
            }
            else
            {
                // 使用者不在線上，回覆系統訊息
                await Clients.Caller.SendAsync("ReceivePrivateMessage", "系統", $"使用者 {toUser} 已離線。");
            }
        }

        // 📋 回傳目前所有在線上的使用者名稱
        public Task<IEnumerable<string>> GetOnlineUsers()
        {
            return Task.FromResult<IEnumerable<string>>(_connections.Keys);
        }
    }
}
