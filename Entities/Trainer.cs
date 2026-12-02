using mvc03.Entities.Enums;

namespace mvc03.Entities
{
    public class Trainer :BaseModel
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly HireDate { get; set; }
        public DateOnly DOB { get; set; }
        public Speciality Speciality { get; set; }  
        public Gender Gender { get; set; }
        public Address Address { get; set; } = null!;


        public ICollection<Session> Sessions =
            new HashSet<Session>(); 

    }
}
