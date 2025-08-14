using System.Collections.Generic;
using Fulllibraryapp.Domain.Entities;
using Fulllibraryapp.Application.Interfaces;

namespace Fulllibraryapp.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public IEnumerable<Member> GetAllMembers()
        {
            // Logic from: member.asp - Provides a method to retrieve all members.
            return _memberRepository.GetAllMembers();
        }

        public Member GetMemberById(int memberId)
        {
            // Logic from: member.asp - Provides a method to retrieve a member by their ID.
            return _memberRepository.GetMemberById(memberId);
        }

        public void AddMember(Member member)
        {
            // Logic from: member.asp - Provides a method to add a new member.
            _memberRepository.InsertMember(member);
        }

        public void UpdateMember(Member member)
        {
            // Logic from: member.asp - Provides a method to update an existing member's details.
            _memberRepository.UpdateMember(member);
        }

        public void DeleteMember(int memberId)
        {
            // Logic from: member.asp - Provides a method to delete a member.
            _memberRepository.RemoveMember(memberId);
        }
    }
}