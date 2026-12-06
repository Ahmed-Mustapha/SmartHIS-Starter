using Microsoft.EntityFrameworkCore;
using SmartHIS.Models;

namespace SmartHIS.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Tables are created by database/smarthis_setup.sql, not by EF migrations.
        modelBuilder.Entity<Prescription>()
            .Property(p => p.PrescriptionDate)
            .HasColumnType("timestamp without time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        modelBuilder.Entity<Prescription>()
            .HasOne(p => p.Patient)
            .WithMany(p => p.Prescriptions)
            .HasForeignKey(p => p.PatientId);

        modelBuilder.Entity<PrescriptionItem>()
            .HasOne(i => i.Prescription)
            .WithMany(p => p.Items)
            .HasForeignKey(i => i.PrescriptionId);

        modelBuilder.Entity<PrescriptionItem>()
            .HasOne(i => i.Medication)
            .WithMany()
            .HasForeignKey(i => i.MedicationId);
    }
}
