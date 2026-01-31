using Informatics.TimeStampingProgram.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.Interfaces;

public interface IWorkShiftService
{
    Task<IEnumerable<WorkShift>> GetWorkShiftsAsync();
    Task<IEnumerable<WorkShift>> GetWorkShiftsByEmpNoAndDateAsync(string empNo, DateTime date);
    Task<IEnumerable<WorkShift>> GetWorkShiftsByEmpNoAndMonthAsync(string empNo, DateTime monthDate);
    Task<WorkShift?> GetWorkShiftByNoAsync(string number);
    Task<int> SaveWorkShiftAsync(WorkShift workShift);
    Task<int> DeleteWorkShiftAsync(WorkShift workShift);
    Task<List<WorkShift>> GetNextThreeShiftsByEmployeeIDAsync(int employeeId);
}
