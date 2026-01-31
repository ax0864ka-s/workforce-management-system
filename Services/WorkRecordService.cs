using Informatics.TimeStampingProgram.Contexts;
using Informatics.TimeStampingProgram.Helpers;
using Informatics.TimeStampingProgram.Interfaces;
using Informatics.TimeStampingProgram.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.Services;

public class WorkRecordService : IWorkRecordService
{
    //Context:
    private readonly CompanyContext _context;

    //Constructor:
    public WorkRecordService(CompanyContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    //Get all work records:
    public async Task<IEnumerable<WorkRecord>> GetWorkRecordsAsync()
    {
        _context.UseRecordDatabase();

        return await _context.WorkRecords
            .FromSqlRaw("EXEC uspGetAllWorkRecords")
            .AsNoTracking()
            .ToListAsync();
    }

    //Get work record by number:
    public async Task<WorkRecord?> GetWorkRecordByNoAsync(string number)
    {
        _context.UseRecordDatabase();

        var workRecord = (await _context.WorkRecords
             .FromSqlRaw("EXEC uspGetWorkRecordByLogNo @LogNo = {0}", number)
             .AsNoTracking()
             .ToListAsync())
             .FirstOrDefault();

        if (workRecord != null)
        {
            _context.UseEmployeeDatabase();

            workRecord.Employee = (await _context.Employees
                .FromSqlRaw("EXEC uspGetEmployeeByID @EmployeeID = {0}", workRecord.EmployeeID)
                .AsNoTracking()
                .ToListAsync())
                .FirstOrDefault();
        }

        return workRecord;
    }

    //Insert or update work record:
    public async Task<int> SaveWorkRecordAsync(WorkRecord workRecord)
    {
        _context.UseRecordDatabase();

        //Check for null:
        if (workRecord == null)
            throw new ArgumentNullException(nameof(workRecord));

        //Check if the work record exists:
        if (workRecord.WorkRecordID > 0)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC uspUpdateWorkRecord @LogNo = {0}, @ClockInTime = {1}, @ClockOutTime = {2}, @EmployeeID = {3}",
                workRecord.Number, workRecord.ClockInTime, workRecord.ClockOutTime, workRecord.EmployeeID);
        }
        else
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC uspInsertWorkRecord @ClockInTime = {0}, @ClockOutTime = {1}, @EmployeeID = {2}",
                workRecord.ClockInTime, workRecord.ClockOutTime, workRecord.EmployeeID);
        }
    }

    //Delete work record:
    public async Task<int> DeleteWorkRecordAsync(WorkRecord workRecord)
    {
        _context.UseRecordDatabase();

        //Check for null:
        if (workRecord == null)
            throw new ArgumentNullException(nameof(workRecord));

        return await _context.Database.ExecuteSqlRawAsync(
            "EXEC uspDeleteWorkRecord @LogNo = {0}",
            workRecord.Number);
    }

    public async Task<WorkRecord?> GetOpenWorkRecordForEmployeeAsync(int employeeID)
    {
        _context.UseRecordDatabase();

        return (await _context.WorkRecords
        .FromSqlRaw("EXEC uspGetOpenWorkRecordByEmployeeID @EmployeeID = {0}", employeeID)
        .AsNoTracking()
        .ToListAsync())
        .FirstOrDefault();
    }

    //Get work records by employee number and date:
    public async Task<IEnumerable<WorkRecord>> GetWorkRecordsByEmpNoAndDateAsync(string empNo, DateTime date)
    {
        _context.UseRecordDatabase();
        return await _context.WorkRecords
            .FromSqlRaw("EXEC uspGetWorkRecordsByEmpNoAndDate @EmpNo = {0}, @Date = {1}, @FilterByMonth = 0", empNo, date.Date)
            .AsNoTracking()
            .ToListAsync();
    }

    //Get work records by employee number and month:
    public async Task<IEnumerable<WorkRecord>> GetWorkRecordsByEmpNoAndMonthAsync(string empNo, DateTime monthDate)
    {
        _context.UseRecordDatabase();
        return await _context.WorkRecords
            .FromSqlRaw("EXEC uspGetWorkRecordsByEmpNoAndDate @EmpNo = {0}, @Date = {1}, @FilterByMonth = 1", empNo, monthDate.Date)
            .AsNoTracking()
            .ToListAsync();
    }
    
    public async Task<IEnumerable<WorkRecord>> GetWorkRecordsByEmployeeIdAsync(int employeeId)
    {
        _context.UseRecordDatabase();

        return await _context.WorkRecords
            .FromSqlRaw("EXEC dbo.uspGetWorkRecordsByEmployeeID @EmployeeID = {0}", employeeId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<decimal> GetComingSalaryByEmployeeIDAsync(int employeeId)
    {
        _context.UseRecordDatabase();

        var rows = await _context.Set<SalaryResult>()
            .FromSqlRaw("EXEC dbo.uspGetComingSalaryByEmployeeID @EmployeeID = {0}", employeeId)
            .AsNoTracking()
            .ToListAsync();

        return rows.FirstOrDefault()?.SalaryAmount ?? 0m;


    }

}
