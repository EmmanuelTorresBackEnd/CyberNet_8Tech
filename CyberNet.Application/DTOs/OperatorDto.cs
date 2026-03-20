namespace CyberNet.Application.DTOs
{
    public class OperatorDto
    {
        public string Id { get; set; } = "";
        public string Username { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string Avatar { get; set; } = "";
        public string Status { get; set; } = "online";
        public string Role { get; set; } = "user";
        public DateTime JoinedAt { get; set; }
        public int Connections { get; set; }
    }
}
