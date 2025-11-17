using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using LearningWebAPI.Models;
using LearningWebAPI.DTOs;

namespace LearningWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // In-memory storage
        private readonly IMapper _mapper;
        public UsersController(IMapper mapper)
        {
            _mapper = mapper;
        }
        private static List<User> _users = new List<User>
        {
            new User 
            { 
                Id = 1, 
                Username = "john_doe", 
                Email = "john@example.com",
                PasswordHash = "hashed_password_123",  // Never expose this!
                CreatedDate = DateTime.Now.AddDays(-30),
                IsActive = true
            }
        };
        
        // TODO: Implement these endpoints using DTOs
        
        // 1. GET /api/users - Return all users as UserDto (NO passwords!)
        
        // 2. GET /api/users/{id} - Return single user as UserDto
        
        // 3. POST /api/users - Create user from CreateUserDto
        //    - Hash the password (use "hashed_" + password for now)
        //    - Return UserDto (not the entity!)
        
        // 4. PUT /api/users/{id} - Update user from UpdateUserDto
        //    - Return UserDto
        
        // 5. GET /api/users/{id}/posts - Get user's posts as PostDto
        //    - Include author name in each PostDto
        //    - NO circular references!
    }
}

