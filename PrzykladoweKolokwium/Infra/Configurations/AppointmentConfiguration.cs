using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrzykladoweKolokwium.Entities;

namespace PrzykladoweKolokwium.Infra.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Entities.Appointment>
    {
        public void Configure(EntityTypeBuilder<Entities.Appointment> builder)
        {
            builder.ToTable(nameof(Appointment));
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Date).HasColumnName(nameof(Entities.Appointment.Date)).IsRequired();
            builder.Property(a => a.PatientName).HasColumnName(nameof(Entities.Appointment.PatientName)).HasMaxLength(200).IsRequired();
            builder.Property(a => a.IsCancelled).HasColumnName(nameof(Entities.Appointment.IsCancelled)).IsRequired();
        }
    }
}
