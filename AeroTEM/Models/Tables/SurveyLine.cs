using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AeroTEM.Models.Tables;

[Table("SurveyLine")]
public partial class SurveyLine
{
    [Key]
    [Column("SurveyLineID")]
    public int SurveyLineId { get; set; }

    [Column("ProjectID")]
    public int ProjectId { get; set; }

    [StringLength(100)]
    public string LineName { get; set; } = null!;

    public int? LineNumber { get; set; }

    [StringLength(50)]
    public string LineType { get; set; } = null!;

    [Column(TypeName = "decimal(8, 2)")]
    public decimal? Length { get; set; }

    [Column("StartPoint_X", TypeName = "decimal(10, 2)")]
    public decimal? StartPointX { get; set; }

    [Column("StartPoint_Y", TypeName = "decimal(10, 2)")]
    public decimal? StartPointY { get; set; }

    [Column("EndPoint_X", TypeName = "decimal(10, 2)")]
    public decimal? EndPointX { get; set; }

    [Column("EndPoint_Y", TypeName = "decimal(10, 2)")]
    public decimal? EndPointY { get; set; }

    [Column(TypeName = "decimal(5, 1)")]
    public decimal? FlightHeight { get; set; }

    [Column(TypeName = "decimal(5, 1)")]
    public decimal? FlightSpeed { get; set; }

    public DateOnly? SurveyDate { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    [StringLength(50)]
    public string? WeatherConditions { get; set; }

    [Column(TypeName = "decimal(3, 1)")]
    public decimal? AirTemperature { get; set; }

    [Column(TypeName = "decimal(4, 1)")]
    public decimal? Humidity { get; set; }

    [StringLength(20)]
    public string? AircraftTailNumber { get; set; }

    [Column("EquipmentID")]
    public int? EquipmentId { get; set; }

    [ForeignKey("EquipmentId")]
    [InverseProperty("SurveyLines")]
    public virtual Equipment? Equipment { get; set; }

    [InverseProperty("SurveyLine")]
    public virtual ICollection<MeasurementPoint> MeasurementPoints { get; set; } = new List<MeasurementPoint>();

    [ForeignKey("ProjectId")]
    [InverseProperty("SurveyLines")]
    public virtual Project Project { get; set; } = null!;
}
