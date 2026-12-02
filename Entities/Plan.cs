namespace mvc03.Entities
{
    public class Plan :BaseModel
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; } 
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Membership>? Memberships { get; set; } =
            new HashSet<Membership>();
    }
}
