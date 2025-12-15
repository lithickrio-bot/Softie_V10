using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Softie.Models;

namespace Softie.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<SensorSession> SensorSessions { get; set; }
        public DbSet<FeedbackThread> FeedbackThreads { get; set; }
        public DbSet<FeedbackMessage> FeedbackMessages { get; set; }
    }
}