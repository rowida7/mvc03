using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using mvc03.Entities;

namespace mvc03.Configurations
{
    public class TrainerConfigurations : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.HasKey(t=>t.Id);
            builder.HasMany(t => t.Sessions)
                .WithOne(s => s.Trainer)
                .HasForeignKey(t => t.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(t => t.Name).IsRequired().HasMaxLength(50);
            builder.Property(t => t.Email).IsRequired().HasMaxLength(100);
            builder.Property(t => t.Phone).IsRequired().HasMaxLength(11);
            builder.HasIndex(t => t.Email).IsUnique();
            builder.HasIndex(t => t.Phone).IsUnique();
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Trainer_Phone", "Phone like '010%' or Phone  like '011%' or Phone  like '012%' or Phone like '015%'");
            });

            builder.Property(t => t.Gender).IsRequired().HasMaxLength(10);
            builder.Property(t => t.Speciality).IsRequired().HasMaxLength(10);
            builder.Property(t => t.HireDate).IsRequired().HasDefaultValueSql("GETDATE()");
        }
    }
}
