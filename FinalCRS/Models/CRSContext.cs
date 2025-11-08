using Microsoft.EntityFrameworkCore;
using FinalCRS.Models;

namespace FinalCRS.Models
{
    public class CRSContext : DbContext
    {
        private readonly CRSContext _context;
        public CRSContext(DbContextOptions options) : base(options) 
        {}

        public DbSet<Admin> Admins { get; set; }
        public DbSet<CompanyDetail> CompanyDetails { get; set; }
        public DbSet<TPO> TPOs { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Login> logins { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<RecruitmentForm> RecruitmentForms { get; set; }
        public DbSet<EventAssignment> EventAssignments { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<CompanyFileUpload> CompanyFileUploads { get; set; }
        public DbSet<GoogleFormResponse> GoogleFormResponses { get; set; }
        public DbSet<PlacementEvent> PlacementEvents { get; set; }
        public DbSet<PlacementRound> PlacementRounds { get; set; }
        public DbSet<Round> Rounds { get; set; }
        public DbSet<StudentRoundSelection> StudentRoundSelections { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.StudentId);

                entity.Property(e => e.StudentId)
                    .ValueGeneratedOnAdd(); // 🔥 This makes it IDENTITY (auto-increment)
            });
            modelBuilder.Entity<CompanyDetail>(entity =>
            {
                entity.HasKey(e => e.CompanyId);

                entity.Property(e => e.CompanyId)
                      .ValueGeneratedOnAdd(); // Auto-increment

                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<StudentRoundSelection>()
    .HasOne(s => s.Student)
    .WithMany()
    .HasForeignKey(s => s.StudentId)
    .OnDelete(DeleteBehavior.ClientSetNull); // Prevents cascade loop

            modelBuilder.Entity<StudentRoundSelection>()
                .HasOne(s => s.Round)
                .WithMany()
                .HasForeignKey(s => s.RoundId)
                .OnDelete(DeleteBehavior.ClientSetNull); // Only one can cascade


            // If you have other entities, configure here...
        }

    }
}
