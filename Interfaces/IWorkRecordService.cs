using Informatics.TimeStampingProgram.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.Interfaces;

public interface IWorkRecordService
{
    Task<IEnumerable<WorkRecord>> GetWorkRecordsAsync();
    Task<WorkRecord?> GetWorkRecordByNoAsync(string number);
    Task<IEnumerable<WorkRecord>> GetWorkRecordsByEmpNoAndDateAsync(string empNo, DateTime date);
    Task<IEnumerable<WorkRecord>> GetWorkRecordsByEmpNoAndMonthAsync(string empNo, DateTime monthDate);
    Task<int> SaveWorkRecordAsync(WorkRecord workRecord);
    Task<int> DeleteWorkRecordAsync(WorkRecord workRecord);
    Task<WorkRecord?> GetOpenWorkRecordForEmployeeAsync(int employeeID);
    Task<IEnumerable<WorkRecord>> GetWorkRecordsByEmployeeIdAsync(int employeeId);
    Task<decimal> GetComingSalaryByEmployeeIDAsync(int employeeid);
}
