using Microsoft.EntityFrameworkCore;
using PrzykladoweKolokwium.Entities;
using PrzykladoweKolokwium.Infra;
using System.Reflection;

namespace PrzykladoweKolokwium
{
    public class PlatformDbContext : DbContext
    {
        private readonly IConfiguration _configuration;
        public PlatformDbContext(DbContextOptions<PlatformDbContext> options, IConfiguration configuration) : base(options)
        {
            _configuration = configuration;
        }

        public DbSet<Doctor> Doctors { get; set; } = null!;
        public IQueryable<Appointment> AppointmentQuery => Set<Appointment>().AsNoTracking().AsQueryable();
        public IQueryable<Doctor> DoctorQuery => Set<Doctor>().AsNoTracking().AsQueryable();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(builder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(@"server=(localdb)\mssqllocaldb;database=PrzykladoweKolokwiumDb;trusted_connection=true;TrustServiceCertificate=true;",
                x => x.MigrationsHistoryTable("__EFMigrationsHistory", DbConst.SCHEMA_NAME));
        }
    }
}
