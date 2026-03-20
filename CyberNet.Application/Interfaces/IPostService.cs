using System.Collections.Generic;
using System.Threading.Tasks;
using CyberNet.Application.DTOs;

namespace CyberNet.Application.Interfaces
{
    public interface IPostService
    {
        Task<List<PostDto>> GetAllPostsAsync();
        Task<PostDto> CreatePostAsync(string content, string author);
        Task<bool> LikePostAsync(string postId);
    }
}
