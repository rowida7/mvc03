using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using mvc03.Entities;

namespace mvc03.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Ck_DurationDays", "DurationDays between 1 and 365");  
            });

            builder.HasData(
            new Plan
            {
                Id = 1,
                Name = "Basic",
                Description = "Access to the gym for one month",
                DurationDays = 30,
                Price = 500,
                IsActive = true
            },
            new Plan
            {
                Id = 2,
                Name = "Standard",
                Description = "Access to the gym for three months",
                DurationDays = 90,
                Price = 1300,
                IsActive = true
            },
            new Plan
            {
                Id = 3,
                Name = "Premium",
                Description = "Access to the gym for one year",
                DurationDays = 365,
                Price = 4500,
                IsActive = true
            }
        );
        }
    }
}
