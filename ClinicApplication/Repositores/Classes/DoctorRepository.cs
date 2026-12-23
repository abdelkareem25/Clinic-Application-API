using ClinicApplication.Contexts;
using ClinicApplication.Entites;
using ClinicApplication.Repositores.Interfaces;

namespace ClinicApplication.Repositores.Classes
{
    public class DoctorRepository : GenericRepository<Doctor> , IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext context):base(context)
        {

        }
    }
}
