using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.Models;

[Table("WorkRecord")]
public class WorkRecord
{
    //Properties:
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("WorkRecordID")]
    public int WorkRecordID { get; set; }

    [Required]
    [Column("LogNo")]
    [MaxLength(10)]
    public string Number { get; set; }

    [Required]
    [Column("ClockInTime", TypeName = "datetime2(0)")]
    public DateTime ClockInTime { get; set; }

    [Column("ClockOutTime", TypeName = "datetime2(0)")]
    public DateTime? ClockOutTime { get; set; }

    [Required]
    [Column("EmployeeID")]
    public int EmployeeID { get; set; }

    [ForeignKey("EmployeeID")]
    public virtual Employee Employee { get; set; }

}
