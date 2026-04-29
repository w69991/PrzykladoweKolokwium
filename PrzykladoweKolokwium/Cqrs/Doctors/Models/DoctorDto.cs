namespace PrzykladoweKolokwium.Cqrs.Doctors.Models
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Specialization { get; set; } = null!;
        public bool IsActive { get; set; }

    }
}
