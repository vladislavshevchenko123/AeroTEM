using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AeroTEM.Models.Tables;

[Table("Measurement")]
public partial class Measurement
{
    [Key]
    [Column("MeasurementID")]
    public int MeasurementId { get; set; }

    [Column("MeasurementPointID")]
    public int MeasurementPointId { get; set; }

    public int? CycleNumber { get; set; }

    public DateTime? MeasurementTime { get; set; }

    [Column(TypeName = "decimal(8, 3)")]
    public decimal? RecordDuration { get; set; }

    public int? StacksCount { get; set; }

    public int? DataQuality { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [ForeignKey("MeasurementPointId")]
    [InverseProperty("Measurements")]
    public virtual MeasurementPoint MeasurementPoint { get; set; } = null!;
}
