namespace PrzykladoweKolokwium.Cqrs.Doctors.Models
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public DateTime Date {  get; set; }
        public string PatientName { get; set; } = null!;
        public bool IsCancelled { get; set; }
    }
}
