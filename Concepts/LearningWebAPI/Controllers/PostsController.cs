using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using LearningWebAPI.Models;
using LearningWebAPI.DTOs;

namespace LearningWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        // In-memory storage
        private static List<Post> _posts = new List<Post>
        {
            new Post
            {
                Id = 1,
                Title = "My First Post",
                Content = "Hello World!",
                UserId = 1,
                IsPublished = true,
                ViewCount = 42
            }
        };
        
        // Reference to users (in real app, this would be via DbContext)
        private static List<User> _users = new List<User>
        {
            new User 
            { 
                Id = 1, 
                Username = "john_doe", 
                Email = "john@example.com",
                PasswordHash = "hashed_password_123"
            }
        };
        
        // TODO: Implement these endpoints using DTOs
        
        // 1. GET /api/posts - Return all posts as PostDto
        //    - Include AuthorName from User
        //    - NO User object (circular reference!)
        
        // 2. GET /api/posts/{id} - Return single post as PostDto
        
        // 3. POST /api/posts - Create post from CreatePostDto
        //    - Assume UserId = 1 for now (simulating auth)
        //    - Return PostDto
        
        // 4. PUT /api/posts/{id} - Update post from UpdatePostDto
        //    - Return PostDto
    }
}

