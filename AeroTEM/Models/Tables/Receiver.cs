using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AeroTEM.Models.Tables;

[Table("Receiver")]
public partial class Receiver
{
    [Key]
    [Column("ReceiverID")]
    public int ReceiverId { get; set; }

    [StringLength(100)]
    public string Model { get; set; } = null!;

    [StringLength(50)]
    public string SensorType { get; set; } = null!;

    [Column(TypeName = "decimal(8, 2)")]
    public decimal? SamplingRate { get; set; }

    [Column(TypeName = "decimal(6, 2)")]
    public decimal? DynamicRange { get; set; }

    public DateOnly? CalibrationDate { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    public string? Comment { get; set; }

    [InverseProperty("Receiver")]
    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
}
