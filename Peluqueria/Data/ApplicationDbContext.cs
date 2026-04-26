using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Peluqueria.Models;

namespace Peluqueria.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Peluqueria.Models.Turno> Turno { get; set; } = default!;
        public DbSet<Peluqueria.Models.Servicio> Servicio { get; set; } = default!;
    }
}
