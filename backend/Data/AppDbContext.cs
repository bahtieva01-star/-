using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pump> Pumps => Set<Pump>();

        public DbSet<AppUser> Users => Set<AppUser>();

        public DbSet<DowntimeRequest> DowntimeRequests =>
            Set<DowntimeRequest>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Pump>(entity =>
            {
                entity.ToTable("pumps");

                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id)
                    .HasColumnName("id")
                    .ValueGeneratedOnAdd();

                entity.Property(p => p.Name)
                    .HasColumnName("name")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(p => p.Description)
                    .HasColumnName("description");
            });

            modelBuilder.Entity<AppUser>(entity =>
            {
                entity.ToTable("users");

                entity.HasKey(u => u.Id);
                entity.Property(u => u.Id)
                    .HasColumnName("id")
                    .ValueGeneratedOnAdd();

                entity.Property(u => u.FullName)
                    .HasColumnName("full_name")
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(u => u.Role)
                    .HasColumnName("role")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(u => u.Username)
                    .HasColumnName("username")
                    .HasMaxLength(50);

                entity.Property(u => u.PasswordHash)
                    .HasColumnName("password_hash");

                entity.HasIndex(u => u.Username)
                    .IsUnique();
            });

            modelBuilder.Entity<DowntimeRequest>(entity =>
            {
                entity.ToTable("downtime_requests", table =>
                {
                    table.HasCheckConstraint(
                        "downtime_requests_status_check",
                        "\"status\" IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                });

                entity.HasKey(r => r.Id);
                entity.Property(r => r.Id)
                    .HasColumnName("id")
                    .ValueGeneratedOnAdd();

                entity.Property(r => r.Number)
                    .HasColumnName("number")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.HasIndex(r => r.Number).IsUnique();

                entity.Property(r => r.Title)
                    .HasColumnName("title")
                    .HasMaxLength(80)
                    .IsRequired();

                entity.Property(r => r.Description)
                    .HasColumnName("description")
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(r => r.PumpId)
                    .HasColumnName("pump_id");

                entity.Property(r => r.Status)
                    .HasColumnName("status")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(r => r.CreatedAt)
                    .HasColumnName("created_at")
                    .HasColumnType("timestamp with time zone");

                entity.Property(r => r.CreatedByUserId)
                    .HasColumnName("created_by_user_id");

                entity.Property(r => r.AssigneeUserId)
                    .HasColumnName("assignee_user_id");

                entity.HasIndex(r => r.Status);

                entity.HasIndex(r => r.PumpId);

                entity.HasOne(r => r.Pump)
                    .WithMany(p => p.DowntimeRequests)
                    .HasForeignKey(r => r.PumpId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.CreatedByUser)
                    .WithMany(u => u.CreatedRequests)
                    .HasForeignKey(r => r.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.AssigneeUser)
                    .WithMany(u => u.AssignedRequests)
                    .HasForeignKey(r => r.AssigneeUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}