using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using api.Core.Models;
using api.Application.DTOs.Auth;
using api.Application.Interfaces;
using api.Core.Exceptions;

namespace api.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IMemberRepository _memberRepository;

        public AuthController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            ITokenService tokenService,
            IMemberRepository memberRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _memberRepository = memberRepository;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto registerDto)
        {
            try
            {
                // Check if username exists
                var existingUser = await _userManager.FindByNameAsync(registerDto.Username);
                if (existingUser != null)
                {
                    throw new BadRequestException("Username already exists");
                }

                // Check if email exists
                var existingEmail = await _userManager.FindByEmailAsync(registerDto.Email);
                if (existingEmail != null)
                {
                    throw new BadRequestException("Email already exists");
                }

                // Create Member record first
                var member = new Member
                {
                    Name = registerDto.Name,
                    Email = registerDto.Email,
                    MembershipDate = DateTime.Now,
                    IsDeleted = false
                };

                var createdMember = await _memberRepository.AddAsync(member);

                // Create AppUser
                var appUser = new AppUser
                {
                    UserName = registerDto.Username,
                    Email = registerDto.Email,
                    MemberId = createdMember.Id  // Link to Member
                };

                // Create user with password (automatically hashed by Identity)
                var result = await _userManager.CreateAsync(appUser, registerDto.Password);

                if (!result.Succeeded)
                {
                    // If user creation fails, delete the member record
                    await _memberRepository.DeleteAsync(createdMember.Id);
                    
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new BadRequestException($"User creation failed: {errors}");
                }

                // Assign "Member" role by default
                var roleResult = await _userManager.AddToRoleAsync(appUser, "Member");

                if (!roleResult.Succeeded)
                {
                    throw new BadRequestException("Failed to assign role");
                }

                // Get user roles for token
                var roles = await _userManager.GetRolesAsync(appUser);

                // Generate JWT token
                var token = _tokenService.CreateToken(appUser, roles.ToList());

                return Ok(new AuthResponseDto
                {
                    Username = appUser.UserName!,
                    Email = appUser.Email!,
                    Token = token,
                    ExpiresAt = DateTime.UtcNow.AddHours(1)
                });
            }
            catch (BadRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new BadRequestException($"Registration failed: {ex.Message}");
            }
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            // Find user by username
            var user = await _userManager.FindByNameAsync(loginDto.Username);

            if (user == null)
            {
                throw new UnauthorizedException("Invalid username or password");
            }

            // Check password
            var result = await _signInManager.CheckPasswordSignInAsync(
                user, 
                loginDto.Password, 
                false  // lockoutOnFailure = false
            );

            if (!result.Succeeded)
            {
                throw new UnauthorizedException("Invalid username or password");
            }

            // Get user roles
            var roles = await _userManager.GetRolesAsync(user);

            // Generate JWT token (1-hour expiry)
            var token = _tokenService.CreateToken(user, roles.ToList());

            return Ok(new AuthResponseDto
            {
                Username = user.UserName!,
                Email = user.Email!,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            });
        }
    }
}


