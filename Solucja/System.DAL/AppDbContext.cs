using Microsoft.EntityFrameworkCore;
using Korepetycje.Model;

namespace Korepetycje.DAL
{
    public class AppDbContext : DbContext
    {
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<TutoringSession> TutoringSessions { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Tutor> Tutors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;
                  Database=KorepetycjeDb+'KarolCaban';
                  Trusted_Connection=True;
                  TrustServerCertificate=True");
        }
    }
}
