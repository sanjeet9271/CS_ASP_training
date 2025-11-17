using Microsoft.EntityFrameworkCore;
using api.Infrastructure.Data;
using api.Core.Models;
using api.Application.Interfaces;

namespace api.Infrastructure.Repositories
{
    public class MemberRepository : Repository<Member>, IMemberRepository
    {
        public MemberRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Member>> GetAllAsync()
        {
            return await _dbSet
                .Where(m => !m.IsDeleted)
                .ToListAsync();
        }

        public override async Task<Member?> GetByIdAsync(int id)
        {
            return await _dbSet
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var member = await GetByIdAsync(id);
            if (member == null) return false;

            member.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Member?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .FirstOrDefaultAsync(m => m.Email == email && !m.IsDeleted);
        }
    }
}

