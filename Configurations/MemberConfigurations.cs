using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using mvc03.Entities;

namespace mvc03.Configurations
{
    public class MemberConfigurations : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Name).IsRequired().HasMaxLength(50);
            builder.Property(m => m.Email).IsRequired().HasMaxLength(100);
            builder.Property(m => m.Phone).IsRequired().HasMaxLength(11);
            builder.HasIndex(m=>m.Email).IsUnique();
            builder.HasIndex(m => m.Phone).IsUnique();
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Member_Phone", "Phone like '010%' or Phone  like '011%' or Phone  like '012%' or Phone like '015%'");
            });

            builder.Property(m => m.JoinDate).IsRequired().HasDefaultValueSql("GETDATE()");

        }
    }
}
