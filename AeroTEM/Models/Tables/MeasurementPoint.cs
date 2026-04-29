using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AeroTEM.Models.Tables;

[Table("MeasurementPoint")]
public partial class MeasurementPoint
{
    [Key]
    [Column("MeasurementPointID")]
    public int MeasurementPointId { get; set; }

    [Column("SurveyLineID")]
    public int SurveyLineId { get; set; }

    public int PointNumber { get; set; }

    [Column(TypeName = "decimal(8, 2)")]
    public decimal? DistanceFromStart { get; set; }

    [Column("Coordinate_X", TypeName = "decimal(10, 2)")]
    public decimal? CoordinateX { get; set; }

    [Column("Coordinate_Y", TypeName = "decimal(10, 2)")]
    public decimal? CoordinateY { get; set; }

    [Column("Coordinate_Z", TypeName = "decimal(6, 2)")]
    public decimal? CoordinateZ { get; set; }

    public DateTime? MeasurementTime { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    public string? Notes { get; set; }

    [InverseProperty("MeasurementPoint")]
    public virtual ICollection<Measurement> Measurements { get; set; } = new List<Measurement>();

    [ForeignKey("SurveyLineId")]
    [InverseProperty("MeasurementPoints")]
    public virtual SurveyLine SurveyLine { get; set; } = null!;
}
