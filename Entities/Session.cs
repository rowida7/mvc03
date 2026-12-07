namespace mvc03.Entities
{
    public class Session :BaseModel
    {
        public string Description { get; set; } = null!;
        public int Capacity { get; set; }
        public DateOnly StartDate {get; set;}
        public DateOnly EndDate {get; set;}

        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = null!;

    }
}
