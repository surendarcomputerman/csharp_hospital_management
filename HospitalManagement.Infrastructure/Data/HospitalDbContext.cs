
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using HospitalManagement.Domain.Entities;
using HospitalManagement.Infrastructure.Identity;

namespace HospitalManagement.Infrastructure.Data;

public class HospitalDbContext : IdentityDbContext<ApplicationUser>
{
    public HospitalDbContext(
        DbContextOptions<HospitalDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Patient>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(patient => patient.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
