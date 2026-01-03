using CRMApi.Entity;
using Microsoft.EntityFrameworkCore;

namespace CRMApi
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tenant> Tenants { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;

        public DbSet<EntityMeta> Entities { get; set; } = null!;
        public DbSet<FieldMeta> Fields { get; set; } = null!;

        public DbSet<Record> Records { get; set; } = null!;

        public DbSet<Rule> Rules { get; set; } = null!;
        public DbSet<Workflow> Workflows { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==========================
            // TENANTS
            // ==========================
            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.ToTable("tenants", "dbo");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.SubDomain).HasColumnName("subdomain");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });

            // ==========================
            // ROLES
            // ==========================
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("roles", "dbo");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.Metadata)
                    .HasColumnName("metadata")
                    .HasColumnType("jsonb");
            });

            // ==========================
            // USERS
            // ==========================
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users", "dbo");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.Email).HasColumnName("email");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
                entity.Property(e => e.RoleId).HasColumnName("role_id");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

                entity.HasOne<Role>()
                      .WithMany()
                      .HasForeignKey(e => e.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ==========================
            // ENTITIES (Dynamic Forms)
            // ==========================
            modelBuilder.Entity<EntityMeta>(entity =>
            {
                entity.ToTable("entities", "dbo");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.Slug).HasColumnName("slug");
                entity.Property(e => e.Config)
                    .HasColumnName("config")
                    .HasColumnType("jsonb");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

                entity.HasIndex(e => new { e.TenantId, e.Slug }).IsUnique();
            });

            // ==========================
            // FIELDS (Field Metadata)
            // ==========================
            modelBuilder.Entity<FieldMeta>(entity =>
            {
                entity.ToTable("fields", "dbo");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.EntityId).HasColumnName("entity_id");

                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.Label).HasColumnName("label");
                entity.Property(e => e.DataType).HasColumnName("data_type");

                entity.Property(e => e.IsRequired).HasColumnName("is_required");

                entity.Property(e => e.SortOrder).HasColumnName("sort_order");
                entity.Property(e => e.RowNum).HasColumnName("row_num");
                entity.Property(e => e.ColNum).HasColumnName("col_num");
                entity.Property(e => e.ColSpan).HasColumnName("col_span");

                entity.Property(e => e.LookupEntityId).HasColumnName("lookup_entity_id");

                entity.Property(e => e.Options)
                    .HasColumnName("options")
                    .HasColumnType("jsonb");

                entity.Property(e => e.Validation)
                    .HasColumnName("validation")
                    .HasColumnType("jsonb");

                entity.Property(e => e.UiMeta)
                    .HasColumnName("ui_meta")
                    .HasColumnType("jsonb");

                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

                entity.HasOne<EntityMeta>()
                      .WithMany()
                      .HasForeignKey(e => e.EntityId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ==========================
            // RECORDS (Dynamic Data)
            // ==========================
            modelBuilder.Entity<Record>(entity =>
            {
                entity.ToTable("records", "dbo");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.EntityId).HasColumnName("entity_id");

                entity.Property(e => e.Data)
                      .HasColumnName("data")
                      .HasColumnType("jsonb");

                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

                entity.HasOne<EntityMeta>()
                      .WithMany()
                      .HasForeignKey(e => e.EntityId);
            });

            // ==========================
            // RULES
            // ==========================
            modelBuilder.Entity<Rule>(entity =>
            {
                entity.ToTable("rules", "dbo");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.EntityId).HasColumnName("entity_id");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.Trigger).HasColumnName("trigger");
                entity.Property(e => e.RuleJson)
                      .HasColumnName("rule_json")
                      .HasColumnType("jsonb");
                entity.Property(e => e.Enabled).HasColumnName("enabled");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });

            // ==========================
            // WORKFLOWS
            // ==========================
            modelBuilder.Entity<Workflow>(entity =>
            {
                entity.ToTable("workflows", "dbo");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.TenantId).HasColumnName("tenant_id");
                entity.Property(e => e.EntityId).HasColumnName("entity_id");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.Trigger).HasColumnName("trigger");
                entity.Property(e => e.WorkflowJson)
                      .HasColumnName("workflow_json")
                      .HasColumnType("jsonb");
                entity.Property(e => e.Enabled).HasColumnName("enabled");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });

            // OPTIONAL: Attachments, Permissions, Logs, WorkflowQueue (if needed)
        }

    }
}
