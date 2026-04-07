using AuthRole.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthRole.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<UserVerificationToken> UserVerificationTokens => Set<UserVerificationToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // --- Auth User Schema ---
        
        // User
        builder.Entity<User>(entity =>
        {
            entity.ToTable("users", "auth_user");
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
            entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);
            entity.Property(u => u.IsActive).HasDefaultValue(true);
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Global Query Filter for Soft Delete
            entity.HasQueryFilter(u => u.DeletedAt == null);

            entity.HasMany(u => u.RefreshTokens)
                  .WithOne(rt => rt.User)
                  .HasForeignKey(rt => rt.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(u => u.VerificationTokens)
                  .WithOne(vt => vt.User)
                  .HasForeignKey(vt => vt.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(u => u.AuditLogs)
                  .WithOne(al => al.User)
                  .HasForeignKey(al => al.UserId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Role
        builder.Entity<Role>(entity =>
        {
            entity.ToTable("roles", "auth_user");
            entity.HasKey(r => r.Id);
            entity.HasIndex(r => r.Name).IsUnique();
            entity.Property(r => r.Name).IsRequired().HasMaxLength(100);
        });

        // Permission
        builder.Entity<Permission>(entity =>
        {
            entity.ToTable("permissions", "auth_user");
            entity.HasKey(p => p.Id);
            entity.HasIndex(p => p.Code).IsUnique();
            entity.Property(p => p.Code).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Module).HasMaxLength(100);
        });

        // UserRole (Junction)
        builder.Entity<UserRole>(entity =>
        {
            entity.ToTable("user_roles", "auth_user");
            entity.HasKey(ur => new { ur.UserId, ur.RoleId });

            entity.HasOne(ur => ur.User)
                  .WithMany(u => u.UserRoles)
                  .HasForeignKey(ur => ur.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ur => ur.Role)
                  .WithMany(r => r.UserRoles)
                  .HasForeignKey(ur => ur.RoleId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // RolePermission (Junction)
        builder.Entity<RolePermission>(entity =>
        {
            entity.ToTable("role_permissions", "auth_user");
            entity.HasKey(rp => new { rp.RoleId, rp.PermissionId });

            entity.HasOne(rp => rp.Role)
                  .WithMany(r => r.RolePermissions)
                  .HasForeignKey(rp => rp.RoleId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rp => rp.Permission)
                  .WithMany(p => p.RolePermissions)
                  .HasForeignKey(rp => rp.PermissionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // UserProfile
        builder.Entity<UserProfile>(entity =>
        {
            entity.ToTable("user_profiles", "auth_user");
            entity.HasKey(up => up.UserId);
            entity.Property(up => up.FirstName).HasMaxLength(100);
            entity.Property(up => up.LastName).HasMaxLength(100);
            entity.Property(up => up.PhoneNumber).HasMaxLength(20);
            entity.Property(up => up.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(up => up.User)
                  .WithOne(u => u.Profile)
                  .HasForeignKey<UserProfile>(up => up.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // RefreshToken
        builder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens", "auth_user");
            entity.HasKey(rt => rt.Id);
            entity.HasIndex(rt => rt.Token).IsUnique();
            entity.Property(rt => rt.Token).IsRequired().HasMaxLength(255);
            entity.Property(rt => rt.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(rt => rt.IpAddress).HasMaxLength(45);
            entity.Property(rt => rt.DeviceName).HasMaxLength(255);
        });

        // UserVerificationToken
        builder.Entity<UserVerificationToken>(entity =>
        {
            entity.ToTable("user_verification_tokens", "auth_user");
            entity.HasKey(vt => vt.Id);
            entity.HasIndex(vt => vt.Token).IsUnique();
            entity.Property(vt => vt.Token).IsRequired().HasMaxLength(255);
            entity.Property(vt => vt.Type).IsRequired().HasMaxLength(50);
            entity.Property(vt => vt.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // --- Auth Audit Schema ---

        // AuditLog
        builder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("logs", "auth_audit");
            entity.HasKey(al => al.Id);
            entity.HasIndex(al => al.Action);
            entity.HasIndex(al => new { al.EntityType, al.EntityId });
            entity.Property(al => al.Action).IsRequired().HasMaxLength(100);
            entity.Property(al => al.EntityType).HasMaxLength(100);
            entity.Property(al => al.EntityId).HasMaxLength(255);
            entity.Property(al => al.IpAddress).HasMaxLength(45);
            entity.Property(al => al.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // Mapping JsonDocument for jsonb columns in PostgreSQL
            entity.Property(al => al.OldValues).HasColumnType("jsonb");
            entity.Property(al => al.NewValues).HasColumnType("jsonb");
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        /* 
         * Audit Trail Implementation Placeholder:
         * 1. Capture Changed Entries (this.ChangeTracker.Entries())
         * 2. Identify target entities and modified properties.
         * 3. Map to AuditLog entity (OldValues, NewValues).
         * 4. Add AuditLog entries to the Context.
         * 5. Call base.SaveChangesAsync().
         */
        
        return await base.SaveChangesAsync(cancellationToken);
    }
}
