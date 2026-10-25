using Connect.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Data
{
    public class ConnectDBContext : DbContext
    {
        public ConnectDBContext(DbContextOptions<ConnectDBContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<ActivityMaster> Activities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("TBL_USER_LIST", "dbo");
                entity.HasKey(e => e.UserId);
            });

            modelBuilder.Entity<ActivityMaster>(entity =>
            {
                entity.ToTable("TBL_Activity_Master", "dbo");
                entity.HasKey(e => e.AId);
            });
        }
    }
}
 