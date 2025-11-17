using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using api.Core.Models;
using api.Application.DTOs;
using api.Application.Interfaces;
using api.Infrastructure.Data;

namespace api.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public MembersController(IMemberRepository memberRepository, IMapper mapper, AppDbContext context)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _context = context;
        }

        // GET: api/members
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MemberDto>>> GetMembers()
        {
            var members = await _memberRepository.GetAllAsync();
            var memberDtos = _mapper.Map<List<MemberDto>>(members);
            return Ok(memberDtos);
        }

        // GET: api/members/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MemberDto>> GetMember(int id)
        {
            var member = await _memberRepository.GetByIdAsync(id);

            if (member == null)
            {
                return NotFound();
            }

            var memberDto = _mapper.Map<MemberDto>(member);
            return Ok(memberDto);
        }

        // GET: api/members/email/test@example.com
        [HttpGet("email/{email}")]
        public async Task<ActionResult<MemberDto>> GetMemberByEmail(string email)
        {
            var member = await _memberRepository.GetByEmailAsync(email);

            if (member == null)
            {
                return NotFound();
            }

            var memberDto = _mapper.Map<MemberDto>(member);
            return Ok(memberDto);
        }

        // POST: api/members
        [HttpPost]
        public async Task<ActionResult<MemberDto>> CreateMember(CreateMemberDto createDto)
        {
            // Check email uniqueness
            var existingMember = await _memberRepository.GetByEmailAsync(createDto.Email);
            if (existingMember != null)
            {
                return BadRequest(new { error = "Email already exists" });
            }

            var member = _mapper.Map<Member>(createDto);
            member.MembershipDate = DateTime.Now;
            member.IsDeleted = false;

            var createdMember = await _memberRepository.AddAsync(member);
            var memberDto = _mapper.Map<MemberDto>(createdMember);

            return CreatedAtAction(
                nameof(GetMember),
                new { id = createdMember.Id },
                memberDto
            );
        }

        // PUT: api/members/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMember(int id, UpdateMemberDto updateDto)
        {
            var member = await _memberRepository.GetByIdAsync(id);

            if (member == null)
            {
                return NotFound();
            }

            // Check if email is being changed to an existing one
            if (member.Email != updateDto.Email)
            {
                var existingMember = await _memberRepository.GetByEmailAsync(updateDto.Email);
                if (existingMember != null)
                {
                    return BadRequest(new { error = "Email already exists" });
                }
            }

            // Update properties
            member.Name = updateDto.Name;
            member.Email = updateDto.Email;

            await _memberRepository.UpdateAsync(member);

            return NoContent();
        }

        // DELETE: api/members/5
        // Only Admins can delete members
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var success = await _memberRepository.DeleteAsync(id);

            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // GET: api/members/{id}/loans
        [HttpGet("{id}/loans")]
        public async Task<ActionResult<IEnumerable<LoanDto>>> GetMemberLoans(int id)
        {
            var member = await _memberRepository.GetByIdAsync(id);
            
            if (member == null)
            {
                return NotFound($"Member with ID {id} not found");
            }

            var loans = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .Where(l => l.MemberId == id)
                .OrderByDescending(l => l.LoanDate)
                .ToListAsync();

            var loanDtos = _mapper.Map<List<LoanDto>>(loans);
            return Ok(loanDtos);
        }
    }
}


