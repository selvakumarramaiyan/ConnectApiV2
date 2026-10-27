using Connect.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Data
{
    public class ConnectDBContext : DbContext
    {
        public ConnectDBContext(DbContextOptions<ConnectDBContext> options) : base(options)
        {

        }

        public DbSet<USERS_MASTERS> Users { get; set; }
        public DbSet<ActivityMaster> Activities { get; set; }

        public DbSet<LoginHistory> LoginHistories { get; set; }

        public DbSet<MfaChallenge> MfaChallenges => Set<MfaChallenge>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<USERS_MASTERS>(entity =>
            {
                entity.ToTable("TBL_USERS_MASTERS", "dbo");
                entity.HasKey(e => e.User_ID);
            });

            modelBuilder.Entity<ActivityMaster>(entity =>
            {
                entity.ToTable("TBL_Activity_Master", "dbo");
                entity.HasKey(e => e.AId);
            });
            modelBuilder.Entity<LoginHistory>(entity =>
            {
                entity.ToTable("Tbl_Login_History", "dbo");
                entity.HasKey(e => e.Lid);

                entity.Property(e => e.Lid).ValueGeneratedOnAdd();   // IDENTITY
                entity.Property(e => e.Username).HasMaxLength(50);
                entity.Property(e => e.IpAddress).HasMaxLength(50);
                entity.Property(e => e.Country).HasMaxLength(100);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.PostalCode).HasMaxLength(20);
                entity.Property(e => e.Network).HasMaxLength(40);
                entity.Property(e => e.Connectiontype).HasMaxLength(30);
                entity.Property(e => e.UserType).HasMaxLength(30);
                entity.Property(e => e.ISP).HasMaxLength(30);
                entity.Property(e => e.TimeZone).HasMaxLength(30);
            });

            modelBuilder.Entity<MfaChallenge>(e =>
             {
                 e.ToTable("Tbl_MfaChallenge_Dig", "dbo");
                 e.HasKey(x => x.MfaChallengeId);
                 e.Property(x => x.Channel).HasMaxLength(20).IsUnicode(false).IsRequired();
                 e.Property(x => x.OtpHash).HasMaxLength(64).IsFixedLength().IsUnicode(false).IsRequired();
                 e.Property(x => x.Purpose).HasMaxLength(30).IsUnicode(false).IsRequired().HasDefaultValue("LOGIN");
                 e.HasIndex(x => new { x.UserId, x.Purpose, x.Active, x.IsUsed });   // replaces the old index
             });
        }
    }
}
 