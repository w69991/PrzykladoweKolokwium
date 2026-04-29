using MediatR;

namespace PrzykladoweKolokwium.Cqrs.Doctors.CreateDoctor
{
    public sealed record CreateDoctorCommand
    (
        string FirstName,
        string LastName,
        string Specialization
        ) : IRequest<int>;
}
