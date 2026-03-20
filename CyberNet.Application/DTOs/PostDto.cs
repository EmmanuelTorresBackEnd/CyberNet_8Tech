namespace CyberNet.Application.DTOs
{
    public class PostDto
    {
        public string Id { get; set; } = "";
        public string Author { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime Timestamp { get; set; }
        public int Likes { get; set; }
        public string AuthorAvatar { get; set; } = "";
    }
}
