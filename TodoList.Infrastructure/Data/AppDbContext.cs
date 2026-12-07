using Microsoft.EntityFrameworkCore;
using TodoList.Core.Entities;
using TodoList.SharedKernel;

namespace TodoList.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public virtual DbSet<AppUser> Users { get; set; }
        public virtual DbSet<TodoTask> TodoTasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>(entity =>
            {
                entity.ToTable("User");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.HasIndex(e => e.Email).IsUnique();

                entity.Property(e => e.Email).IsRequired().HasMaxLength(256);

                entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(500);

                entity.Property(e => e.FullName).IsRequired().HasMaxLength(255);

                entity.Property(e => e.Role).IsRequired().HasMaxLength(10);

                entity.Property(e => e.CreateDateTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreateId)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("CreateID");

                entity.Property(e => e.DeleteFlag)
                    .IsRequired()
                    .HasMaxLength(1)
                    .HasDefaultValueSql("('0')");

                entity.Property(e => e.RecordVersion).HasDefaultValueSql("((1))");

                entity.Property(e => e.UpdateDateTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UpdateId)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("UpdateID");
            });

            modelBuilder.Entity<TodoTask>(entity =>
            {
                entity.ToTable("TodoTask");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);

                entity.Property(e => e.Description).HasMaxLength(2000);

                entity.Property(e => e.Status).IsRequired().HasMaxLength(20);

                entity.Property(e => e.Priority).IsRequired().HasMaxLength(20);

                entity.Property(e => e.CreateDateTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreateId)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("CreateID");

                entity.Property(e => e.DeleteFlag)
                    .IsRequired()
                    .HasMaxLength(1)
                    .HasDefaultValueSql("('0')");

                entity.Property(e => e.RecordVersion).HasDefaultValueSql("((1))");

                entity.Property(e => e.UpdateDateTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UpdateId)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("UpdateID");

                entity.HasIndex(e => new { e.UserId, e.Status });

                entity.HasQueryFilter(e => e.DeleteFlag == "0");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Tasks)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TodoTask_1");
            });
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>()
                         .Where(e => e.State == EntityState.Modified))
            {
                entry.Entity.UpdateDateTime = DateTime.Now;
                entry.Entity.RecordVersion++;
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}