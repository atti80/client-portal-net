using System;
using System.Collections.Generic;
using ClientFlow.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ClientFlow.Api.Data;

//public partial class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
public partial class AppDbContext : IdentityDbContext<
    AppUser, 
    IdentityRole<Guid>, 
    Guid, 
    IdentityUserClaim<Guid>, 
    IdentityUserRole<Guid>, 
    IdentityUserLogin<Guid>, 
    IdentityRoleClaim<Guid>, 
    IdentityUserToken<Guid>>
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Deliverable> Deliverables { get; set; }

    public virtual DbSet<Invitation> Invitations { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<InvoiceItem> InvoiceItems { get; set; }

    public virtual DbSet<Membership> Memberships { get; set; }

    public virtual DbSet<Organization> Organizations { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectMember> ProjectMembers { get; set; }

    public virtual DbSet<UserProfile> UserProfiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.Entity<IdentityUserPasskey<Guid>>().HasKey(p => new { p.UserId, p.CredentialId });
       
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<IdentityUserPasskey<Guid>>(entity =>
        {
            // 1. Define the primary key for the Passkey link table
            entity.HasKey(p => new { p.UserId, p.CredentialId });
        
            // 2. EXPLICITLY tell EF Core that 'Data' is a JSON owned entity
            // This stops EF Core from looking for a Primary Key on IdentityPasskeyData
            entity.OwnsOne(p => p.Data, b =>
            {
                b.ToJson(); 
            });

            entity.ToTable("asp_net_user_passkeys");
        });

        // modelBuilder.Entity<IdentityUserPasskey<Guid>>(entity =>
        // {
        //     entity.HasKey(p => new { p.UserId, p.CredentialId });
        //     entity.ToTable("asp_net_user_passkeys"); // Optional: matches your naming convention
        // });

        // modelBuilder.Entity<IdentityUserLogin<Guid>>().HasKey(l => new { l.LoginProvider, l.ProviderKey });
        // modelBuilder.Entity<IdentityUserRole<Guid>>().HasKey(r => new { r.UserId, r.RoleId });
        // modelBuilder.Entity<IdentityUserToken<Guid>>().HasKey(t => new { t.UserId, t.LoginProvider, t.Name });
    
        // modelBuilder.Entity<IdentityUserPasskey<Guid>>(entity =>
        // {
        //     entity.HasKey(pk => new { pk.UserId, pk.CredentialId });
        // });

        modelBuilder
            .HasPostgresEnum("auth", "aal_level", new[] { "aal1", "aal2", "aal3" })
            .HasPostgresEnum("auth", "code_challenge_method", new[] { "s256", "plain" })
            .HasPostgresEnum("auth", "factor_status", new[] { "unverified", "verified" })
            .HasPostgresEnum("auth", "factor_type", new[] { "totp", "webauthn", "phone" })
            .HasPostgresEnum("auth", "oauth_authorization_status", new[] { "pending", "approved", "denied", "expired" })
            .HasPostgresEnum("auth", "oauth_client_type", new[] { "public", "confidential" })
            .HasPostgresEnum("auth", "oauth_registration_type", new[] { "dynamic", "manual" })
            .HasPostgresEnum("auth", "oauth_response_type", new[] { "code" })
            .HasPostgresEnum("auth", "one_time_token_type", new[] { "confirmation_token", "reauthentication_token", "recovery_token", "email_change_token_new", "email_change_token_current", "phone_change_token" })
            .HasPostgresEnum("deliverable_status", new[] { "pending", "approved", "revision_requested" })
            .HasPostgresEnum("invitation_status", new[] { "pending", "accepted", "expired" })
            .HasPostgresEnum("invoice_status", new[] { "draft", "sent", "paid" })
            .HasPostgresEnum("member_role", new[] { "owner", "member", "client" })
            .HasPostgresEnum("project_status", new[] { "active", "completed", "archived" })
            .HasPostgresEnum("realtime", "action", new[] { "INSERT", "UPDATE", "DELETE", "TRUNCATE", "ERROR" })
            .HasPostgresEnum("realtime", "equality_op", new[] { "eq", "neq", "lt", "lte", "gt", "gte", "in" })
            .HasPostgresEnum("storage", "buckettype", new[] { "STANDARD", "ANALYTICS", "VECTOR" });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("comments_pkey");

            entity.ToTable("comments");

            entity.HasIndex(e => e.DeliverableId, "comments_deliverable_id_idx");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DeliverableId).HasColumnName("deliverable_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Deliverable).WithMany(p => p.Comments)
                .HasForeignKey(d => d.DeliverableId)
                .HasConstraintName("comments_deliverable_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Comments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("comments_user_id_fkey");
        });

        modelBuilder.Entity<Deliverable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("deliverables_pkey");

            entity.ToTable("deliverables");

            entity.HasIndex(e => e.ProjectId, "deliverables_project_id_idx");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.FileName).HasColumnName("file_name");
            entity.Property(e => e.FileUrl).HasColumnName("file_url");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.Title).HasColumnName("title");
            entity.Property(e => e.UploadedBy).HasColumnName("uploaded_by");

            entity.HasOne(d => d.Project).WithMany(p => p.Deliverables)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("deliverables_project_id_fkey");

            entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.Deliverables)
                .HasForeignKey(d => d.UploadedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("deliverables_uploaded_by_fkey");
        });

        modelBuilder.Entity<Invitation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("invitations_pkey");

            entity.ToTable("invitations");

            entity.HasIndex(e => e.OrgId, "invitations_org_id_idx");

            entity.HasIndex(e => e.Token, "invitations_token_idx");

            entity.HasIndex(e => e.Token, "invitations_token_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.ExpiresAt)
                .HasDefaultValueSql("(now() + '7 days'::interval)")
                .HasColumnName("expires_at");
            entity.Property(e => e.OrgId).HasColumnName("org_id");
            entity.Property(e => e.Token)
                .HasColumnName("token");

            entity.HasOne(d => d.Org).WithMany(p => p.Invitations)
                .HasForeignKey(d => d.OrgId)
                .HasConstraintName("invitations_org_id_fkey");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("invoices_pkey");

            entity.ToTable("invoices");

            entity.HasIndex(e => e.OrgId, "invoices_org_id_idx");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.Number).HasColumnName("number");
            entity.Property(e => e.OrgId).HasColumnName("org_id");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.Total)
                .HasPrecision(10, 2)
                .HasColumnName("total");

            entity.HasOne(d => d.Org).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.OrgId)
                .HasConstraintName("invoices_org_id_fkey");

            entity.HasOne(d => d.Project).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("invoices_project_id_fkey");
        });

        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("invoice_items_pkey");

            entity.ToTable("invoice_items");

            entity.HasIndex(e => e.InvoiceId, "invoice_items_invoice_id_idx");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            entity.Property(e => e.Quantity)
                .HasPrecision(10, 2)
                .HasDefaultValue(1m)
                .HasColumnName("quantity");
            entity.Property(e => e.UnitPrice)
                .HasPrecision(10, 2)
                .HasColumnName("unit_price");

            entity.HasOne(d => d.Invoice).WithMany(p => p.InvoiceItems)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("invoice_items_invoice_id_fkey");
        });

        modelBuilder.Entity<Membership>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("memberships_pkey");

            entity.ToTable("memberships");

            entity.HasIndex(e => e.OrgId, "memberships_org_id_idx");

            entity.HasIndex(e => new { e.OrgId, e.UserId }, "memberships_org_id_user_id_key").IsUnique();

            entity.HasIndex(e => e.UserId, "memberships_user_id_idx");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.JoinedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("joined_at");
            entity.Property(e => e.OrgId).HasColumnName("org_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Org).WithMany(p => p.Memberships)
                .HasForeignKey(d => d.OrgId)
                .HasConstraintName("memberships_org_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Memberships)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("memberships_user_id_fkey");
        });

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("organizations_pkey");

            entity.ToTable("organizations");

            entity.HasIndex(e => e.Slug, "organizations_slug_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.LogoUrl).HasColumnName("logo_url");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Slug).HasColumnName("slug");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("projects_pkey");

            entity.ToTable("projects");

            entity.HasIndex(e => e.OrgId, "projects_org_id_idx");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.OrgId).HasColumnName("org_id");

            entity.HasOne(d => d.Org).WithMany(p => p.Projects)
                .HasForeignKey(d => d.OrgId)
                .HasConstraintName("projects_org_id_fkey");
        });

        modelBuilder.Entity<ProjectMember>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("project_members_pkey");

            entity.ToTable("project_members");

            entity.HasIndex(e => e.ProjectId, "project_members_project_id_idx");

            entity.HasIndex(e => new { e.ProjectId, e.UserId }, "project_members_project_id_user_id_key").IsUnique();

            entity.HasIndex(e => e.UserId, "project_members_user_id_idx");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectMembers)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("project_members_project_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.ProjectMembers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("project_members_user_id_fkey");
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AvatarUrl).HasColumnName("avatar_url");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FullName).HasColumnName("full_name");
        });

modelBuilder.Entity<AppUser>().ToTable("asp_net_users");
    modelBuilder.Entity<IdentityRole<Guid>>().ToTable("asp_net_roles");
    modelBuilder.Entity<IdentityUserRole<Guid>>().ToTable("asp_net_user_roles");
    modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("asp_net_user_claims");
    modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("asp_net_user_logins");
    modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("asp_net_user_tokens");
    modelBuilder.Entity<IdentityRoleClaim<Guid>>().ToTable("asp_net_role_claims");

    OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
