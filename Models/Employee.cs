using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.Models;

[Table("Employee")]
public class Employee
{
    //Properties:
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("EmployeeID")]
    public int EmployeeID { get; set; }

    [Required]
    [Column("EmpNo")]
    [MaxLength(10)]
    public string Number { get; set; }

    [Required]
    [Column("EmpName")]
    [MaxLength(100)]
    public string Name { get; set; }

    [Required]
    [Column("HourlyRate", TypeName = "decimal(10,2)")]
    public decimal HourlyRate { get; set; }

    //Navigation property:
    public virtual ICollection<WorkRecord> WorkRecords { get; set; } = new List<WorkRecord>();
    public virtual ICollection<WorkShift> WorkShifts { get; set; } = new List<WorkShift>();

}
