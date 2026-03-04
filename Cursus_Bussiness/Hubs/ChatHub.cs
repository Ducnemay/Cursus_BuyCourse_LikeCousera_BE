using Cursus_Api.Context;
using Cursus_Data.Models.Entities;
using Microsoft.AspNetCore.SignalR;

namespace Cursus_Api.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SendMessage(string senderId, string receiverId, string message)
        {
            var msg = new Messages
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = message,
                Timestamp = DateTime.Now
            };

            _context.Messages.Add(msg);
            await _context.SaveChangesAsync();

            await Clients.User(receiverId).SendAsync("ReceiveMessage", senderId, message);
        }

        public async Task JoinGroup(string userId)
        {
            // Tham gia vào group
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        }


        public async Task SendMessageToGroup(string userId, string message)
        {
            // Gửi tin nhắn chỉ cho các thành viên trong group
            await Clients.Group(userId).SendAsync("ReceiveMessage", message);
        }
    }
    }
