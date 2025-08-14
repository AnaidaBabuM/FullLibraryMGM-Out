using System;

namespace Fulllibraryapp.Domain.Entities
{
    public class Member
    {
        public int MemberID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime JoinDate { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }
}