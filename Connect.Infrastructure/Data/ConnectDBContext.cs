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
        public DbSet<Client> Clients => Set<Client>();

        public DbSet<ReportingManagerMaster> ReportingManagers => Set<ReportingManagerMaster>();
        public DbSet<UserProcessAssignment> UserProcessAssignment => Set<UserProcessAssignment>();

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

            modelBuilder.Entity<ReportingManagerMaster>(entity =>
            {
                entity.ToTable("TBL_Reporting_Manager_Master", "dbo");

                entity.HasKey(e => e.UID);

                entity.Property(e => e.UserID).IsRequired();
                entity.Property(e => e.Reporting_manager).IsRequired();
                entity.Property(e => e.Active).IsRequired();
            });

            modelBuilder.Entity<UserProcessAssignment>(entity =>
            {
                entity.ToTable("TBL_USER_PROCESS_ASSIGN", "dbo");

                entity.HasKey(x => x.ID);

                entity.Property(x => x.ID)
                    .UseIdentityColumn();

                entity.Property(x => x.EmpID)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(x => x.UserID)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(x => x.ClientID)
                    .IsRequired();

                entity.Property(x => x.ClientName)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(x => x.ProcessAssigned)
                    .HasColumnType("varchar(max)")
                    .IsUnicode(false)
                    .IsRequired();

                entity.Property(x => x.Active)
                    .HasDefaultValue(true);

                entity.Property(x => x.CreatedDate)
                    .HasColumnType("datetime");

                entity.Property(x => x.CreatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(x => x.UpdatedDate)
                    .HasColumnType("datetime");

                entity.Property(x => x.UpdatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });



            // Client Demographics
            modelBuilder.Entity<Client>(entity =>
            {
                entity.ToTable("TBL_CLIENT_DETAILS_LIST", "dbo");
                entity.HasKey(e => e.ClientId);
                entity.Property(e => e.ClientId).ValueGeneratedOnAdd();
                entity.Property(e => e.ClientName).HasColumnType("nvarchar(max)");
                entity.Property(e => e.Industry).HasMaxLength(500);
                entity.Property(e => e.Address).HasMaxLength(500);
                entity.Property(e => e.City).HasMaxLength(500);
                entity.Property(e => e.State).HasMaxLength(50);
                entity.Property(e => e.Zip).HasMaxLength(50);
                entity.Property(e => e.PhoneNo).HasMaxLength(50);
                entity.Property(e => e.Logos).HasMaxLength(500);
                entity.Property(e => e.Status).HasColumnType("int");
                entity.Property(e => e.StartDate).HasColumnType("datetime");
                entity.Property(e => e.EndDate).HasColumnType("datetime");
                entity.Property(e => e.Active).HasColumnType("int");
                entity.Property(e => e.Createdby).HasColumnType("int");
                entity.Property(e => e.Createddate).HasColumnType("datetime");
                entity.Property(e => e.Updatedby).HasColumnType("int");
                entity.Property(e => e.Updateddate).HasColumnType("datetime");
                entity.Property(e => e.ContactFirstName).HasColumnName("Contact_First_Name").HasColumnType("varchar(max)");
                entity.Property(e => e.ContactLastName).HasColumnName("Contact_Last_Name").HasColumnType("varchar(max)");
                entity.Property(e => e.ContactEmail).HasColumnName("Contact_Email").HasColumnType("varchar(max)");
                entity.Property(e => e.ContactPhone).HasColumnName("Contact_Phone").HasColumnType("varchar(max)");
                entity.Property(e => e.TypeOfClient).HasColumnType("varchar(max)");
                entity.Property(e => e.ContactUpdatedby).HasColumnName("Contact_Updatedby").HasColumnType("int");
                entity.Property(e => e.ContactUpdateddate).HasColumnName("Contact_Updateddate").HasColumnType("datetime");
            });
        }
    }
}
 