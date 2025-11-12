using DocumentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Infrastructure
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> opt) : base(opt) { }

        public DbSet<Document> Documents => Set<Document>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<DocumentTag> DocumentTags => Set<DocumentTag>();
        public DbSet<DocumentShare> DocumentShares => Set<DocumentShare>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder b) {
    
            b.Entity<Document>(e => {
                e.ToTable("Documents");
                e.HasKey(x => x.DocumentId);

                e.Property(x => x.Title).HasMaxLength(200).IsRequired();
                e.Property(x => x.Description);
                e.Property(x => x.FileName).HasMaxLength(260).IsRequired();
                e.Property(x => x.ContentType).HasMaxLength(128).IsRequired();
                e.Property(x => x.SizeBytes).IsRequired();
                e.Property(x => x.UploadedBy).HasMaxLength(128).IsRequired();

                e.Property(x => x.AccessType)
                    .HasConversion<string>()
                    .HasMaxLength(20)
                    .IsRequired();

                e.Property(x => x.CreatedDate)
                    .HasColumnType("datetime2(3)")
                    .HasDefaultValueSql("SYSUTCDATETIME()")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.LastModifiedDate)
                    .HasColumnType("datetime2(3)")
                    .HasDefaultValueSql("SYSUTCDATETIME()")
                    .ValueGeneratedOnAdd();

  
                e.HasMany(d => d.Tags)
                    .WithOne(dt => dt.Document)
                    .HasForeignKey(dt => dt.DocumentId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.Navigation(d => d.Tags)
                    .UsePropertyAccessMode(PropertyAccessMode.Field);

                e.HasMany(d => d.Shares)
                    .WithOne(s => s.Document)
                    .HasForeignKey(s => s.DocumentId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.Navigation(d => d.Shares)
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
            });


            b.Entity<Tag>(e => {
                e.ToTable("Tags");
                e.HasKey(x => x.TagId);

                e.Property(x => x.TagName).HasMaxLength(100).IsRequired();

                e.HasIndex(x => x.TagName)
                    .IsUnique()
                    .HasDatabaseName("UQ_Tags_TagName");

   
                e.Navigation(x => x.Documents)
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
            });

 
            b.Entity<DocumentTag>(e => {
                e.ToTable("DocumentTags");
                e.HasKey(x => new { x.DocumentId, x.TagId });

                e.Property(x => x.AddedBy).HasMaxLength(128);
                e.Property(x => x.AddedAt).HasColumnType("datetime2(3)");

                e.HasOne(x => x.Document)
                    .WithMany(d => d.Tags)
                    .HasForeignKey(x => x.DocumentId)
                    .OnDelete(DeleteBehavior.Cascade);

                
                e.HasOne(x => x.Tag)
                    .WithMany(t => t.Documents)
                    .HasForeignKey(x => x.TagId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(x => x.TagId)
                    .HasDatabaseName("IX_DocumentTags_TagId");
            });


            b.Entity<DocumentShare>(e => {
                e.ToTable("DocumentShares");
                e.HasKey(x => x.ShareId);

                e.Property(x => x.UserId).HasMaxLength(128).IsRequired();
                e.Property(x => x.CreatedBy).HasMaxLength(128).IsRequired();
                e.Property(x => x.CreatedAt)
                    .HasColumnType("datetime2(3)")
                    .HasDefaultValueSql("SYSUTCDATETIME()");
                e.Property(x => x.ExpiresAt).HasColumnType("datetime2(3)");

                e.Property(x => x.AccessLevel)
                    .HasConversion<string>()
                    .HasMaxLength(10)
                    .IsRequired();

                e.HasOne(x => x.Document)
                    .WithMany(d => d.Shares)
                    .HasForeignKey(x => x.DocumentId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(x => new { x.DocumentId, x.UserId })
                    .IsUnique()
                    .HasDatabaseName("UX_DocumentShares_Doc_User");

                e.HasIndex(x => x.UserId)
                    .HasDatabaseName("IX_DocumentShares_UserId");

                e.HasIndex(x => x.ExpiresAt)
                    .HasDatabaseName("IX_DocumentShares_Expires");
            });

            b.Entity<AuditLog>(e => {
                e.ToTable("AuditLogs");
                e.HasKey(x => x.LogId);

                e.Property(x => x.OccurredAt).HasColumnType("datetime2(3)");
                e.Property(x => x.UserId).HasMaxLength(128);
                e.Property(x => x.Action).HasMaxLength(64).IsRequired();
                e.Property(x => x.EntityType).HasMaxLength(32).IsRequired();
                e.Property(x => x.EntityId).HasMaxLength(128).IsRequired();
                e.Property(x => x.Summary).HasMaxLength(4000);
                e.Property(x => x.IpAddress).HasMaxLength(64);
                e.Property(x => x.UserAgent).HasMaxLength(256);

                e.HasIndex(x => new { x.EntityType, x.EntityId })
                    .HasDatabaseName("IX_AuditLogs_Entity");

                e.HasIndex(x => new { x.OccurredAt, x.LogId })
                    .HasDatabaseName("IX_AuditLogs_Recent");

                e.HasIndex(x => new { x.UserId, x.OccurredAt })
                    .HasDatabaseName("IX_AuditLogs_User_Time");
            });
        }
    }
}
