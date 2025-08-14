using System.Collections.Generic;
using Fulllibraryapp.Domain.Entities;
using Fulllibraryapp.Application.Interfaces;
using Fulllibraryapp.Infrastructure.Data;

namespace Fulllibraryapp.Infrastructure.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly ApplicationDbContext _context;

        public MemberRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Member> GetAllMembers()
        {
            // Logic from: MemberRepository.cs - Retrieves all members from the database.
            return _context.Members;
        }

        public Member GetMemberById(int memberId)
        {
            // Logic from: MemberRepository.cs - Retrieves a member by their unique ID.
            return _context.Members.Find(memberId);
        }

        public void InsertMember(Member member)
        {
            // Logic from: MemberRepository.cs - Inserts a new member into the database.
            _context.Members.Add(member);
            _context.SaveChanges();
        }

        public void UpdateMember(Member member)
        {
            // Logic from: MemberRepository.cs - Updates an existing member's information.
            _context.Members.Update(member);
            _context.SaveChanges();
        }

        public void RemoveMember(int memberId)
        {
            // Logic from: MemberRepository.cs - Removes a member from the database.
            var member = _context.Members.Find(memberId);
            if (member != null)
            {
                _context.Members.Remove(member);
                _context.SaveChanges();
            }
        }
    }
}