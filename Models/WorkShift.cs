using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.Models;

[Table("WorkRecord")]
public class WorkShift
{
    //Properties:
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("WorkShiftID")]
    public int WorkShiftID { get; set; }

    [Required]
    [Column("ShiftNo")]
    [MaxLength(10)]
    public string Number { get; set; }

    [Column("Location")]
    public string? Location { get; set; }

    [Required]
    [Column("StartTime", TypeName = "datetime2(0)")]
    public DateTime StartTime { get; set; }

    [Required]
    [Column("EndTime", TypeName = "datetime2(0)")]
    public DateTime EndTime { get; set; }

    [Required]
    [Column("EmployeeID")]
    public int EmployeeID { get; set; }

    [ForeignKey("EmployeeID")]
    public virtual Employee Employee { get; set; }
}
