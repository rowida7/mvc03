using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using mvc03.Entities;

namespace mvc03.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.HasKey(s => s.Id);
            builder.HasOne(s => s.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(s => s.Capacity).IsRequired();
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Ck_Capacity_Limit", "Capacity between 1 and 25");
                t.HasCheckConstraint("CK_Trainer_Phone", "Phone like '010%' or like '011%' or like '012%'");
                t.HasCheckConstraint("CK_Session_EndDate","EndDate > StartDate");
            });
            builder.Property(s => s.StartDate).IsRequired().HasDefaultValueSql("GETDATE()");
        }
    }
}
