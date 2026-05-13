using Microsoft.EntityFrameworkCore;
using MvcCorePostgresEC2.Models;

namespace MvcCorePostgresEC2.Data
{
    public class ContextHospital: DbContext
    {
        public ContextHospital(DbContextOptions<ContextHospital> options) : base(options) { }
        public DbSet<Departamento> Departamentos { get; set; }
    }
}
