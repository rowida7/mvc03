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
        }
    }
}
