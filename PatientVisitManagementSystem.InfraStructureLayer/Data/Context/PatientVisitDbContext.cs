using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using PatientVisitManagementSystem.DomainLayer.Entites;
using PatientVisitManagementSystem.DomainLayer.Entites.Constants;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;


namespace PatientVisitManagementSystem.InfraStructureLayer.Data.Context
{
    public class PatientVisitDbContext : DbContext
    {

        public PatientVisitDbContext(DbContextOptions<PatientVisitDbContext> options) : base(options)
        {

        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Visit> Visits { get; set; }
        public DbSet<LabResult> LabResults { get; set; }
        public DbSet<Billing> Billings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Visit>()
                  .HasOne(v => v.Billing)
                  .WithOne(b => b.Visit)
                  .HasForeignKey<Billing>(b => b.VisitId);

            modelBuilder.Entity<LabResult>()
                  .HasOne(lr => lr.Visit)
                  .WithMany(v => v.LabResults)
                  .HasForeignKey(lr => lr.visitId);

            modelBuilder.Entity<Billing>().ToTable(t => t.HasCheckConstraint("CK_Billings_Amount_NonNegative", "Amount >= 0"));

            modelBuilder.Entity<Patient>()
                  .Property(p => p.DateOfBirth)
                  .HasConversion(
                      d => d.ToDateTime(TimeOnly.MinValue),   
                      d => DateOnly.FromDateTime(d))         
                  .HasColumnType("date");

            var insuranceConverter = new ValueConverter<string?, string?>(
            v => string.IsNullOrWhiteSpace(v) ? null : v.Trim(),
            v => v
        );
            modelBuilder.Entity<Patient>()
      .Property(p => p.InsuranceNo)
      .HasConversion(insuranceConverter)
      .HasMaxLength(50);

            modelBuilder.Entity<Patient>()
            .HasIndex(p => p.InsuranceNo)
            .IsUnique()
            .HasFilter("[InsuranceNo] IS NOT NULL");


            modelBuilder.Entity<LabResult>().HasIndex(l => l.TestName);
            modelBuilder.Entity<Visit>().HasIndex(v => v.Date);
            modelBuilder.Entity<Visit>().HasIndex(v => v.PatientId);

        }


    }
}
