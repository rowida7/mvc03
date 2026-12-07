using mvc03.Entities;
using mvc03.Entities.Enums;

namespace mvc03.ViewModels.Member
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Gender { get; set; }

    }
}
