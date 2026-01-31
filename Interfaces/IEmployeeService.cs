using Informatics.TimeStampingProgram.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.Interfaces;

public interface IEmployeeService
{
    Task<IEnumerable<Employee>> GetEmployeesAsync();
    Task<Employee?> GetEmployeeByNoAsync(string number);
    Task<int> SaveEmployeeAsync(Employee employee);
    Task<int> DeleteEmployeeAsync(Employee employee);
}
