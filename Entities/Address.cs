namespace mvc03.Entities
{
    public class Address
    {
        public int Id { get; set; }
        public int Building_Number { get; set; }
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
    }
}
