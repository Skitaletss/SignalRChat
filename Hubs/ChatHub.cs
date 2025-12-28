using Microsoft.AspNetCore.SignalR;
using SignalRChat.Data;
using SignalRChat.Models;

namespace SignalRChat.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ChatDbContext _context;

        public ChatHub(ChatDbContext context)
        {
            _context = context;
        }

        public async Task SendMessage(string username, string message)
        {
            var msg = new Message
            {
                Username = username,
                Text = message,
                SentAt = DateTime.Now
            };

            _context.Messages.Add(msg);
            await _context.SaveChangesAsync();

            await Clients.All.SendAsync("ReceiveMessage", username, message, msg.SentAt.ToString("HH:mm:ss"));
        }

        public async Task JoinChat(string username)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Username == username);
            
            if (existingUser == null)
            {
                var user = new User
                {
                    Username = username,
                    JoinedAt = DateTime.Now,
                    ConnectionId = Context.ConnectionId,
                    IsOnline = true
                };

                _context.Users.Add(user);
            }
            else
            {
                existingUser.ConnectionId = Context.ConnectionId;
                existingUser.IsOnline = true;
                _context.Users.Update(existingUser);
            }

            await _context.SaveChangesAsync();

            var onlineUsers = _context.Users.Where(u => u.IsOnline).Select(u => u.Username).ToList();
            await Clients.All.SendAsync("UpdateUserList", onlineUsers);
            await Clients.All.SendAsync("UserJoined", username);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = _context.Users.FirstOrDefault(u => u.ConnectionId == Context.ConnectionId);
            if (user != null)
            {
                user.IsOnline = false;
                user.ConnectionId = null;
                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                var onlineUsers = _context.Users.Where(u => u.IsOnline).Select(u => u.Username).ToList();
                await Clients.All.SendAsync("UpdateUserList", onlineUsers);
                await Clients.All.SendAsync("UserLeft", user.Username);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
