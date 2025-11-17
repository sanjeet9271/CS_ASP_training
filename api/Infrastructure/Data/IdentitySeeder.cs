using Microsoft.AspNetCore.Identity;
using api.Core.Models;
using api.Application.Interfaces;

namespace api.Infrastructure.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedUsersAsync(
            UserManager<AppUser> userManager,
            IMemberRepository memberRepository)
        {
            // === SEED ADMIN USER ===
            var adminUser = await userManager.FindByNameAsync("admin");
            
            if (adminUser == null)
            {
                // Create admin member record
                var adminMember = new Member
                {
                    Name = "System Administrator",
                    Email = "admin@library.com",
                    MembershipDate = DateTime.Now,
                    IsDeleted = false
                };
                
                var createdAdminMember = await memberRepository.AddAsync(adminMember);
                
                // Create admin user
                adminUser = new AppUser
                {
                    UserName = "admin",
                    Email = "admin@library.com",
                    EmailConfirmed = true,
                    MemberId = createdAdminMember.Id
                };
                
                var result = await userManager.CreateAsync(adminUser, "Admin@123456");
                
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    Console.WriteLine("✅ Admin user created: username='admin', password='Admin@123456'");
                }
            }
            
            // === SEED LIBRARIAN USER ===
            var librarianUser = await userManager.FindByNameAsync("librarian");
            
            if (librarianUser == null)
            {
                // Create librarian member record
                var librarianMember = new Member
                {
                    Name = "Jane Librarian",
                    Email = "librarian@library.com",
                    MembershipDate = DateTime.Now,
                    IsDeleted = false
                };
                
                var createdLibrarianMember = await memberRepository.AddAsync(librarianMember);
                
                // Create librarian user
                librarianUser = new AppUser
                {
                    UserName = "librarian",
                    Email = "librarian@library.com",
                    EmailConfirmed = true,
                    MemberId = createdLibrarianMember.Id
                };
                
                var result = await userManager.CreateAsync(librarianUser, "Librarian@123");
                
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(librarianUser, "Librarian");
                    Console.WriteLine("✅ Librarian user created: username='librarian', password='Librarian@123'");
                }
            }
        }
    }
}


