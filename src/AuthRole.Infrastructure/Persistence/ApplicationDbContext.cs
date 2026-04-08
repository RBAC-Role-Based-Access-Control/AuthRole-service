using AuthRole.Domain.Entities;
using AuthRole.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthRole.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IApplicationDbContext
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
            
            entity.Property(u => u.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            entity.Property(u => u.Email).HasColumnName("email").IsRequired().HasMaxLength(255);
            entity.Property(u => u.PasswordHash).HasColumnName("password_hash").IsRequired().HasMaxLength(255);
            entity.Property(u => u.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(u => u.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(u => u.DeletedAt).HasColumnName("deleted_at");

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
            
            entity.Property(r => r.Id).HasColumnName("id");
            entity.Property(r => r.Name).HasColumnName("name").IsRequired().HasMaxLength(100);
            entity.Property(r => r.Description).HasColumnName("description");
        });

        // Permission
        builder.Entity<Permission>(entity =>
        {
            entity.ToTable("permissions", "auth_user");
            entity.HasKey(p => p.Id);
            entity.HasIndex(p => p.Code).IsUnique();
            
            entity.Property(p => p.Id).HasColumnName("id");
            entity.Property(p => p.Code).HasColumnName("code").IsRequired().HasMaxLength(100);
            entity.Property(p => p.Description).HasColumnName("description");
            entity.Property(p => p.Module).HasColumnName("module").HasMaxLength(100);
        });

        // UserRole (Junction)
        builder.Entity<UserRole>(entity =>
        {
            entity.ToTable("user_roles", "auth_user");
            entity.HasKey(ur => new { ur.UserId, ur.RoleId });
            
            entity.Property(ur => ur.UserId).HasColumnName("user_id");
            entity.Property(ur => ur.RoleId).HasColumnName("role_id");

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
            
            entity.Property(rp => rp.RoleId).HasColumnName("role_id");
            entity.Property(rp => rp.PermissionId).HasColumnName("permission_id");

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
            
            entity.Property(up => up.UserId).HasColumnName("user_id");
            entity.Property(up => up.FirstName).HasColumnName("first_name").HasMaxLength(100);
            entity.Property(up => up.LastName).HasColumnName("last_name").HasMaxLength(100);
            entity.Property(up => up.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
            entity.Property(up => up.AvatarUrl).HasColumnName("avatar_url");
            entity.Property(up => up.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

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
            
            entity.Property(rt => rt.Id).HasColumnName("id");
            entity.Property(rt => rt.UserId).HasColumnName("user_id");
            entity.Property(rt => rt.Token).HasColumnName("token").IsRequired().HasMaxLength(255);
            entity.Property(rt => rt.ExpiresAt).HasColumnName("expires_at");
            entity.Property(rt => rt.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(rt => rt.CreatedByIp).HasColumnName("created_by_ip");
            entity.Property(rt => rt.RevokedAt).HasColumnName("revoked_at");
            entity.Property(rt => rt.RevokedByIp).HasColumnName("revoked_by_ip");
            entity.Property(rt => rt.ReplacedByToken).HasColumnName("replaced_by_token");
            entity.Property(rt => rt.ReasonRevoked).HasColumnName("reason_revoked");
            entity.Property(rt => rt.IpAddress).HasColumnName("ip_address").HasMaxLength(45);
            entity.Property(rt => rt.UserAgent).HasColumnName("user_agent");
            entity.Property(rt => rt.DeviceName).HasColumnName("device_name").HasMaxLength(255);
        });

        // UserVerificationToken
        builder.Entity<UserVerificationToken>(entity =>
        {
            entity.ToTable("user_verification_tokens", "auth_user");
            entity.HasKey(vt => vt.Id);
            entity.HasIndex(vt => vt.Token).IsUnique();
            
            entity.Property(vt => vt.Id).HasColumnName("id");
            entity.Property(vt => vt.UserId).HasColumnName("user_id");
            entity.Property(vt => vt.Token).HasColumnName("token").IsRequired().HasMaxLength(255);
            entity.Property(vt => vt.Type).HasColumnName("type").IsRequired().HasMaxLength(50);
            entity.Property(vt => vt.ExpiresAt).HasColumnName("expires_at");
            entity.Property(vt => vt.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(vt => vt.VerifiedAt).HasColumnName("verified_at");
        });

        // --- Auth Audit Schema ---

        // AuditLog
        builder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("logs", "auth_audit");
            entity.HasKey(al => al.Id);
            entity.HasIndex(al => al.Action);
            entity.HasIndex(al => new { al.EntityType, al.EntityId });
            
            entity.Property(al => al.Id).HasColumnName("id");
            entity.Property(al => al.UserId).HasColumnName("user_id");
            entity.Property(al => al.Action).HasColumnName("action").IsRequired().HasMaxLength(100);
            entity.Property(al => al.EntityType).HasColumnName("entity_type").HasMaxLength(100);
            entity.Property(al => al.EntityId).HasColumnName("entity_id").HasMaxLength(255);
            entity.Property(al => al.OldValues).HasColumnName("old_values").HasColumnType("jsonb");
            entity.Property(al => al.NewValues).HasColumnName("new_values").HasColumnType("jsonb");
            entity.Property(al => al.IpAddress).HasColumnName("ip_address").HasMaxLength(45);
            entity.Property(al => al.UserAgent).HasColumnName("user_agent");
            entity.Property(al => al.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}
