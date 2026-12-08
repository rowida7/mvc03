using System.Buffers.Text;

namespace mvc03.Entities
{
    public class Membership : BaseModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int PlanId { get; set; }
        public Plan Plan { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public string Status => StartDate > DateTime.Now ? "Upcoming" : EndDate>DateTime.Now? "Active" : "Expired";
    }
}
