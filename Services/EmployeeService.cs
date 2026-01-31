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

public class EmployeeService : IEmployeeService
{
    //Context:
    private readonly CompanyContext _context;

    //Constructor:
    public EmployeeService(CompanyContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    //Get all employees:
    public async Task<IEnumerable<Employee>> GetEmployeesAsync()
    {
        _context.UseEmployeeDatabase();

        return await _context.Employees
            .FromSqlRaw("EXEC uspGetAllEmployees")
            .AsNoTracking()
            .ToListAsync();
    }

    //Get employee by number:
    public async Task<Employee?> GetEmployeeByNoAsync(string number)
    {
        _context.UseEmployeeDatabase();

        var employee = (await _context.Employees
             .FromSqlRaw("EXEC uspGetEmployeeByEmpNo @EmpNo = {0}", number)
             .AsNoTracking()
             .ToListAsync())
             .FirstOrDefault();

        if (employee != null)
        {
            _context.UseRecordDatabase();

            employee.WorkRecords = await _context.WorkRecords
                .FromSqlRaw("EXEC uspGetWorkRecordsByEmployeeID @EmployeeID = {0}", employee.EmployeeID)
                .AsNoTracking()
                .ToListAsync();

            employee.WorkShifts = await _context.WorkShifts
                .FromSqlRaw("EXEC uspGetWorkShiftsByEmployeeID @EmployeeID = {0}", employee.EmployeeID)
                .AsNoTracking()
                .ToListAsync();
        }

        return employee;
    }

    //Insert or update employee:
    public async Task<int> SaveEmployeeAsync(Employee employee)
    {
        _context.UseEmployeeDatabase();

        //Check for null:
        if (employee == null)
            throw new ArgumentNullException(nameof(employee));

        //Check if the employee exists:
        if (employee.EmployeeID > 0)
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC uspUpdateEmployee @EmpNo = {0}, @Name = {1}, @HourlyRate = {2}",
                employee.Number, employee.Name, employee.HourlyRate);
        } else
        {
            return await _context.Database.ExecuteSqlRawAsync(
                "EXEC uspInsertEmployee @Name = {0}, @HourlyRate = {1}",
                employee.Name, employee.HourlyRate);
        }
    }

    //Delete employee:
    public async Task<int> DeleteEmployeeAsync(Employee employee)
    {
        _context.UseEmployeeDatabase();

        //Check for null:
        if (employee == null)
            throw new ArgumentNullException(nameof(employee));

        return await _context.Database.ExecuteSqlRawAsync(
            "EXEC uspDeleteEmployee @EmpNo = {0}",
            employee.Number);
    }
}
