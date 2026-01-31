using System;
using Microsoft.EntityFrameworkCore;

namespace Informatics.TimeStampingProgram.Helpers
{
    [Keyless]
    public class SalaryResult
    {
        public decimal SalaryAmount { get; set; }
    }
}
