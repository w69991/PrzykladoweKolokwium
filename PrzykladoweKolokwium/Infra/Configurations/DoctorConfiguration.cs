using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PrzykladoweKolokwium.Infra.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Entities.Doctor>
    {
        public void Configure(EntityTypeBuilder<Entities.Doctor> builder)
        {
            builder.ToTable(nameof(Entities.Doctor));
            builder.HasKey(d => d.Id);
            builder.Property(d => d.FirstName).HasColumnName(nameof(Entities.Doctor.FirstName)).HasMaxLength(100).IsRequired();
            builder.Property(d => d.LastName).HasColumnName(nameof(Entities.Doctor.LastName)).HasMaxLength(100).IsRequired();
            builder.Property(d => d.Specialization).HasColumnName(nameof(Entities.Doctor.Specialization)).HasMaxLength(200).IsRequired();
            builder.Property(d => d.IsActive).HasColumnName(nameof(Entities.Doctor.IsActive)).IsRequired();
            builder.HasMany(d => d.Appointments).WithOne().HasForeignKey("DoctorId").IsRequired().OnDelete(DeleteBehavior.Cascade);
            builder.Navigation(d => d.Appointments).AutoInclude();

        }
    }
}
