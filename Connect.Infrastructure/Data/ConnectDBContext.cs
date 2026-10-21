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
        }
    }
}
 