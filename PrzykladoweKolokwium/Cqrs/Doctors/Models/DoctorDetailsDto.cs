namespace PrzykladoweKolokwium.Cqrs.Doctors.Models
{
    public class DoctorDetailsDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }= null!;
        public string Specialization { get; set; } = null!;
        public bool IsActive { get; set; }
        public List<AppointmentDto> Appointments { get; set; } = new();

    }
}
