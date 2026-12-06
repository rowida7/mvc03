namespace mvc03.ViewModels
{
    public class PlanViewModel
    {
        public int Id { get; set;  }
        public string Name { get; set; } = null!;
        public decimal Price { get; set;  }
        public int DurationDays { get; set;  }
        public bool IsActive { get; set;  }
        public string Description { get; set; } = null!;

    }
}
