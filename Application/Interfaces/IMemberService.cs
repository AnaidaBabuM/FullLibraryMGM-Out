using Fulllibraryapp.Domain.Entities;

namespace Fulllibraryapp.Application.Interfaces
{
    public interface IMemberService
    {
        // Logic from: member.asp - Provides a method to retrieve all members.
        IEnumerable<Member> GetAllMembers();

        // Logic from: member.asp - Provides a method to retrieve a member by their ID.
        Member GetMemberById(int memberId);

        // Logic from: member.asp - Provides a method to add a new member.
        void AddMember(Member member);

        // Logic from: member.asp - Provides a method to update an existing member's details.
        void UpdateMember(Member member);

        // Logic from: member.asp - Provides a method to delete a member.
        void DeleteMember(int memberId);
    }
}