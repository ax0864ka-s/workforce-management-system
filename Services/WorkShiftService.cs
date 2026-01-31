using Informatics.TimeStampingProgram.Contexts;
using Informatics.TimeStampingProgram.Interfaces;
using Informatics.TimeStampingProgram.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.Services;

public class WorkShiftService : IWorkShiftService
{
    //Context:
    private readonly CompanyContext _context;

    //Constructor:
    public WorkShiftService(CompanyContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    //Get all work shifts:
    public async Task<IEnumerable<WorkShift>> GetWorkShiftsAsync()
    {
        _context.UseRecordDatabase();

        return await _context.WorkShifts
            .FromSqlRaw("EXEC uspGetAllWorkShifts")
            .AsNoTracking()
            .ToListAsync();
    }

    //Get work shift by number:
    public async Task<WorkShift?> GetWorkShiftByNoAsync(string number)
    {
        _context.UseRecordDatabase();

        var workShift = (await _context.WorkShifts
             .FromSqlRaw("EXEC uspGetWorkShiftByShiftNo @ShiftNo = {0}", number)
             .AsNoTracking()
             .ToListAsync())
             .FirstOrDefault();

        if (workShift != null)
        {
            _context.UseEmployeeDatabase();

            workShift.Employee = (await _context.Employees
                .FromSqlRaw("EXEC uspGetEmployeeById @EmployeeID = {0}", workShift.EmployeeID)
                .AsNoTracking()
                .ToListAsync())
                .FirstOrDefault();
        }   

        return workShift;
    }

    //Insert or update work shift:
    public async Task<int> SaveWorkShiftAsync(WorkShift workShift)
    {
        _context.UseRecordDatabase();

        //Check for null:
        if (workShift == null)
            throw new ArgumentNullException(nameof(workShift));

        //Check if the work shift exists:
        if (workShift.WorkShiftID > 0)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC uspUpdateWorkShift @ShiftNo = {0}, @Location = {1}, @StartTime = {2}, @EndTime = {3}, @EmployeeID = {4}",
                workShift.Number, workShift.Location, workShift.StartTime, workShift.EndTime, workShift.EmployeeID);
        }
        else
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC uspInsertWorkShift @Location = {0}, @StartTime = {1}, @EndTime = {2}, @EmployeeID = {3}",
                workShift.Location, workShift.StartTime, workShift.EndTime, workShift.EmployeeID);
        }
    }

    //Delete work shift:
    public async Task<int> DeleteWorkShiftAsync(WorkShift workShift)
    {
        _context.UseRecordDatabase();

        //Check for null:
        if (workShift == null)
            throw new ArgumentNullException(nameof(workShift));

        return await _context.Database.ExecuteSqlRawAsync(
            "EXEC uspDeleteWorkShift @ShiftNo = {0}",
            workShift.Number);
    }

    //Get work shifts by employee number and date:
    public async Task<IEnumerable<WorkShift>> GetWorkShiftsByEmpNoAndDateAsync(string empNo, DateTime date)
    {
        _context.UseRecordDatabase();
        return await _context.WorkShifts
            .FromSqlRaw("EXEC uspGetWorkShiftsByEmpNoAndDate @EmpNo = {0}, @Date = {1}, @FilterByMonth = 0", empNo, date.Date)
            .AsNoTracking()
            .ToListAsync();
    }

    //Get work shifts by employee number and month:
    public async Task<IEnumerable<WorkShift>> GetWorkShiftsByEmpNoAndMonthAsync(string empNo, DateTime monthDate)
    {
        _context.UseRecordDatabase();
        return await _context.WorkShifts
            .FromSqlRaw("EXEC uspGetWorkShiftsByEmpNoAndDate @EmpNo = {0}, @Date = {1}, @FilterByMonth = 1", empNo, monthDate.Date)
            .AsNoTracking()
            .ToListAsync();
    }

    //coming shift for employee id:
    public Task<List<WorkShift>> GetNextThreeShiftsByEmployeeIDAsync(int employeeId)
    {
        _context.UseRecordDatabase();
        return _context.WorkShifts
            .FromSqlRaw("EXEC uspGetNextThreeShiftsByEmployeeID @EmployeeID = {0}", employeeId)
            .AsNoTracking()
            .ToListAsync();
    }
}
