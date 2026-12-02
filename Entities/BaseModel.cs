namespace mvc03.Entities
{
    public class BaseModel
    {
        public int Id { get; set; } // unique
    
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
