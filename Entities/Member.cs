using mvc03.Entities.Enums;
using System.Net;
using System.Threading.Tasks.Dataflow;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace mvc03.Entities
{
    public class Member : BaseModel
    {
        public string Name { get; set; } = null!;
        public Address Address { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public DateOnly JoinDate { get; set; }
        public string Photo { get; set; } = null!;
        public ICollection<Membership> Memberships { get; set; }
        = new HashSet<Membership>(); // MembershipSubscriptions

    }
}
