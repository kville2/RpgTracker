using Microsoft.EntityFrameworkCore;
using RpgTracker.Models;

namespace RpgTracker.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Campaign> Campaigns => Set<Campaign>();
        public DbSet<CampaignUser> CampaignUsers => Set<CampaignUser>();
        public DbSet<Character> Characters => Set<Character>();
        public DbSet<DowntimePeriod> DowntimePeriods => Set<DowntimePeriod>();
        public DbSet<DowntimeActivityType> DowntimeActivityTypes => Set<DowntimeActivityType>();
        public DbSet<DowntimeActivity> DowntimeActivities => Set<DowntimeActivity>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => x.Email).IsUnique();
                entity.Property(x => x.Email).IsRequired().HasMaxLength(255);
                entity.Property(x => x.DisplayName).IsRequired().HasMaxLength(200);
            });

            // Campaign
            modelBuilder.Entity<Campaign>(entity =>
            {
                entity.ToTable("campaigns");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            });

            // CampaignUser
            modelBuilder.Entity<CampaignUser>(entity =>
            {
                entity.ToTable("campaign_users");
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => new { x.UserId, x.CampaignId }).IsUnique();

                entity.HasOne(x => x.User)
                      .WithMany(x => x.CampaignUsers)
                      .HasForeignKey(x => x.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Campaign)
                      .WithMany(x => x.CampaignUsers)
                      .HasForeignKey(x => x.CampaignId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Character
            modelBuilder.Entity<Character>(entity =>
            {
                entity.ToTable("characters");
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
                entity.Property(c => c.Class).IsRequired().HasMaxLength(100);

                entity.HasOne(c => c.Campaign)
                      .WithMany(camp => camp.Characters)
                      .HasForeignKey(c => c.CampaignId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.OwnerUser)
                      .WithMany()
                      .HasForeignKey(c => c.OwnerUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // DowntimePeriod
            modelBuilder.Entity<DowntimePeriod>(entity =>
            {
                entity.ToTable("downtime_periods");
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Name).IsRequired().HasMaxLength(200);

                entity.HasOne(p => p.Campaign)
                      .WithMany()
                      .HasForeignKey(p => p.CampaignId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // DowntimeActivityType
            modelBuilder.Entity<DowntimeActivityType>(entity =>
            {
                entity.ToTable("downtime_activity_types");
                entity.HasKey(t => t.Id);

                entity.Property(t => t.Name).IsRequired().HasMaxLength(200);
                entity.Property(t => t.Category).IsRequired().HasMaxLength(100);

                entity.HasOne(t => t.Campaign)
                      .WithMany()
                      .HasForeignKey(t => t.CampaignId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // DowntimeActivity
            modelBuilder.Entity<DowntimeActivity>(entity =>
            {
                entity.ToTable("downtime_activities");
                entity.HasKey(a => a.Id);

                entity.HasOne(a => a.Character)
                      .WithMany(c => c.DowntimeActivities)
                      .HasForeignKey(a => a.CharacterId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.DowntimePeriod)
                      .WithMany(p => p.Activities)
                      .HasForeignKey(a => a.DowntimePeriodId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.DowntimeActivityType)
                      .WithMany(t => t.Activities)
                      .HasForeignKey(a => a.DowntimeActivityTypeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

    }
}
