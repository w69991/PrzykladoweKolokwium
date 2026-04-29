namespace PrzykladoweKolokwium.Entities
{
    public class Doctor
    {
        public int Id { get; private set; }
        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;
        public string Specialization { get; private set; } = null!;
        public bool IsActive { get; private set; }
        private readonly List<Appointment> _appointments = new();
        public IReadOnlyCollection<Appointment> Appointments => _appointments.AsReadOnly();
        protected Doctor() { }
        public Doctor(string firstName, string lastName, string specialization, bool isActive=true)
        {
            FirstName = firstName;
            LastName = lastName;
            Specialization = specialization;
            IsActive = isActive;
        }

        public void ScheludeAppointment(DateTime date, string patientName)
        {
            _appointments.Add(new Appointment(date, patientName));
        }

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;
    }
}
