namespace PrzykladoweKolokwium.Entities
{
    public class Appointment
    {
        public int Id { get; private set; }
        public DateTime Date { get; private set; }
        public string PatientName { get; private set; }
        public bool IsCancelled { get; private set; }
        protected Appointment() { }
        public Appointment(DateTime date, string patientName)
        {
            Date = date;
            PatientName = patientName;
            IsCancelled = false;
        }
        public void Cancel() => IsCancelled = true;
    }
}
