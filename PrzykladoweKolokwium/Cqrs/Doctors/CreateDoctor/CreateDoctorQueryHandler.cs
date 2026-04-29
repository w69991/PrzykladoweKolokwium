using MediatR;
using PrzykladoweKolokwium.Entities;

namespace PrzykladoweKolokwium.Cqrs.Doctors.CreateDoctor
{
    public class CreateDoctorQueryHandler : IRequestHandler<CreateDoctorCommand, int>
    {
        private readonly PlatformDbContext _context;
        public CreateDoctorQueryHandler(PlatformDbContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(CreateDoctorCommand request, CancellationToken cancellationToken)
        {
            var doctor = new Doctor(request.FirstName, request.LastName, request.Specialization);
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync(cancellationToken);
            return doctor.Id;
        }

    }
}
