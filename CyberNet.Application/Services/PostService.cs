using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CyberNet.Application.DTOs;
using CyberNet.Application.Interfaces;

namespace CyberNet.Application.Services
{
    public class PostService : IPostService
    {
        private readonly HttpClient _httpClient;

        public PostService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<PostDto>> GetAllPostsAsync()
        {
            try
            {
                var posts = await _httpClient.GetFromJsonAsync<List<PostDto>>("api/posts");
                return posts ?? new List<PostDto>();
            }
            catch
            {
                // Se a API falhar, retorna dados mockados temporariamente
                return GetMockPosts();
            }
        }

        public async Task<PostDto> CreatePostAsync(string content, string author)
        {
            try
            {
                var post = new PostDto
                {
                    Id = Guid.NewGuid().ToString(),
                    Author = author,
                    Content = content,
                    Timestamp = DateTime.Now,
                    Likes = 0
                };

                var response = await _httpClient.PostAsJsonAsync("api/posts", post);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<PostDto>() ?? post;
                }
                return post;
            }
            catch
            {
                // Se a API falhar, retorna o post localmente
                return new PostDto
                {
                    Id = Guid.NewGuid().ToString(),
                    Author = author,
                    Content = content,
                    Timestamp = DateTime.Now,
                    Likes = 0
                };
            }
        }

        public async Task<bool> LikePostAsync(string postId)
        {
            try
            {
                var response = await _httpClient.PostAsync($"api/posts/{postId}/like", null);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private List<PostDto> GetMockPosts()
        {
            return new List<PostDto>
            {
                new PostDto 
                { 
                    Id = "1", 
                    Author = "CyberNinja", 
                    Content = "Sistema neural online! API em modo de fallback.", 
                    Timestamp = DateTime.Now.AddMinutes(-30),
                    Likes = 42,
                    AuthorAvatar = "C"
                },
                new PostDto 
                { 
                    Id = "2", 
                    Author = "NeuralHack", 
                    Content = "Conecte-se ao banco de dados para ver posts reais.", 
                    Timestamp = DateTime.Now.AddMinutes(-25),
                    Likes = 38,
                    AuthorAvatar = "N"
                },
                new PostDto 
                { 
                    Id = "3", 
                    Author = "DataPhantom", 
                    Content = "Verifique se a API está rodando em localhost:5075", 
                    Timestamp = DateTime.Now.AddMinutes(-20),
                    Likes = 56,
                    AuthorAvatar = "D"
                }
            };
        }
    }
}
