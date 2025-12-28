namespace SignalRChat.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public DateTime JoinedAt { get; set; }
        public string? ConnectionId { get; set; }
        public bool IsOnline { get; set; }
    }
}
