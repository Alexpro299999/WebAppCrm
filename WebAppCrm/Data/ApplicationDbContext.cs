// Data/ApplicationDbContext.cs

using Microsoft.EntityFrameworkCore;
using WebAppCrm.Models;

namespace WebAppCrm.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Client> Clients { get; set; }
    public DbSet<Dogovor> Dogovors { get; set; }
    public DbSet<Oplata> Oplatas { get; set; }

    public DbSet<RecordType> RecordTypes { get; set; }
    public DbSet<Entity> Entities { get; set; }
    public DbSet<RecordField> RecordFields { get; set; }
    public DbSet<FieldValue> FieldValues { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Настройка уникального индекса для EAV, если нужно
        modelBuilder.Entity<RecordField>()
            .HasIndex(rf => new { rf.RecordTypeId, rf.FieldName })
            .IsUnique();
    }
}