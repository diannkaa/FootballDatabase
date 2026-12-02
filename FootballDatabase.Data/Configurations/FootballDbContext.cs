using FootballDatabase.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FootballDatabase.Data
{
    public class FootballDbContext : DbContext
    {
        public FootballDbContext()
        {
        }
        public FootballDbContext(DbContextOptions<FootballDbContext> options)
            : base(options)
        {
        }

        public DbSet<Team> Teams { get; set; }
        public DbSet<Tournament> Tournaments { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<Shootout> Shootouts { get; set; }
        public DbSet<FormerName> FormerNames { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=FootballDatabase;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Team>().HasIndex(t => t.Name).IsUnique();
            modelBuilder.Entity<Team>().Property(t => t.Name).HasMaxLength(100).IsRequired();

            modelBuilder.Entity<Tournament>().HasIndex(t => t.Name).IsUnique();
            modelBuilder.Entity<Tournament>().Property(t => t.Name).HasMaxLength(200).IsRequired();

            modelBuilder.Entity<Location>().HasIndex(l => new { l.City, l.Country }).IsUnique();
            modelBuilder.Entity<Location>().Property(l => l.City).HasMaxLength(100).IsRequired();
            modelBuilder.Entity<Location>().Property(l => l.Country).HasMaxLength(100).IsRequired();

            modelBuilder.Entity<Match>().HasOne(m => m.HomeTeam).WithMany(t => t.HomeMatches).HasForeignKey(m => m.HomeTeamId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Match>().HasOne(m => m.AwayTeam).WithMany(t => t.AwayMatches).HasForeignKey(m => m.AwayTeamId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Match>().HasOne(m => m.Tournament).WithMany(t => t.Matches).HasForeignKey(m => m.TournamentId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Match>().HasOne(m => m.Location).WithMany(l => l.Matches).HasForeignKey(m => m.LocationId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Match>().ToTable(t => t.HasCheckConstraint("CK_Match_Scores", "[HomeScore] >= 0 AND [AwayScore] >= 0"));

            modelBuilder.Entity<Goal>().HasOne(g => g.Match).WithMany(m => m.Goals).HasForeignKey(g => g.MatchId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Goal>().HasOne(g => g.Team).WithMany(t => t.Goals).HasForeignKey(g => g.TeamId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Goal>().Property(g => g.Scorer).HasMaxLength(150);

            modelBuilder.Entity<Shootout>().HasIndex(s => s.MatchId).IsUnique();
            modelBuilder.Entity<Shootout>().HasOne(s => s.Match).WithOne(m => m.Shootout).HasForeignKey<Shootout>(s => s.MatchId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Shootout>().HasOne(s => s.WinnerTeam).WithMany().HasForeignKey(s => s.WinnerTeamId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Shootout>().HasOne(s => s.FirstShooter).WithMany().HasForeignKey(s => s.FirstShooterId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FormerName>().HasOne(f => f.Team).WithMany(t => t.FormerNames).HasForeignKey(f => f.TeamId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<FormerName>().Property(f => f.Former).HasMaxLength(100).IsRequired();
        }
    }
}
