using Fulllibraryapp.Domain.Entities;

namespace Fulllibraryapp.Application.Interfaces
{
    public interface IMemberRepository
    {
        // Logic from: MemberRepository.cs - Retrieves all members from the database.
        IEnumerable<Member> GetAllMembers();

        // Logic from: MemberRepository.cs - Retrieves a member by their unique ID.
        Member GetMemberById(int memberId);

        // Logic from: MemberRepository.cs - Inserts a new member into the database.
        void InsertMember(Member member);

        // Logic from: MemberRepository.cs - Updates an existing member's information.
        void UpdateMember(Member member);

        // Logic from: MemberRepository.cs - Removes a member from the database.
        void RemoveMember(int memberId);
    }
}