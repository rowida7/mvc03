using System.Buffers.Text;

namespace mvc03.Entities
{
    public class Membership:BaseModel
    {
        public DateOnly StartDate {  get; set; }
        public DateOnly EndDate {  get; set; }
        public int PlanId { get; set; }
        public Plan Plan { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; }  
    }
}
