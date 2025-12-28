using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SignalRChat.Data;

namespace SignalRChat.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly ChatDbContext _context;

        public ChatController(ChatDbContext context)
        {
            _context = context;
        }

        [HttpGet("messages")]
        public async Task<IActionResult> GetMessages()
        {
            var messages = await _context.Messages
                .OrderBy(m => m.SentAt)
                .Select(m => new
                {
                    m.Username,
                    m.Text,
                    SentAt = m.SentAt.ToString("HH:mm:ss")
                })
                .ToListAsync();

            return Ok(messages);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetOnlineUsers()
        {
            var users = await _context.Users
                .Where(u => u.IsOnline)
                .Select(u => u.Username)
                .ToListAsync();

            return Ok(users);
        }
    }
}
