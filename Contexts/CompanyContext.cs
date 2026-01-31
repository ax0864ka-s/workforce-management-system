using Informatics.TimeStampingProgram.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.Contexts;

public class CompanyContext : DbContext
{
    //Configuration:
    private readonly IConfiguration _config;

    //DbSets:
    public DbSet<Employee> Employees { get; set; }
    public DbSet<WorkRecord> WorkRecords { get; set; }
    public DbSet<WorkShift> WorkShifts { get; set; }

    //Constructor:
    public CompanyContext(DbContextOptions<CompanyContext> options, IConfiguration config)
        : base(options) 
    {
        _config = config;
    }

    //Model creating configuration:
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().ToTable("Employee");
        modelBuilder.Entity<WorkRecord>().ToTable("WorkRecord");
        modelBuilder.Entity<WorkShift>().ToTable("WorkShift");

        modelBuilder.Entity<WorkRecord>()
            .HasOne(w => w.Employee)
            .WithMany(e => e.WorkRecords)
            .HasForeignKey(w => w.EmployeeID)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<WorkShift>()
            .HasOne(ws => ws.Employee)
            .WithMany(e => e.WorkShifts)
            .HasForeignKey(ws => ws.EmployeeID)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Helpers.SalaryResult>().HasNoKey().ToView(null);
    }

    //Switch to Employee DB:
    public void UseEmployeeDatabase() =>
        Database.GetDbConnection().ConnectionString = _config.GetConnectionString("EmployeeDatabase");

    //Switch to Record DB
    public void UseRecordDatabase() =>
        Database.GetDbConnection().ConnectionString = _config.GetConnectionString("RecordDatabase");
}