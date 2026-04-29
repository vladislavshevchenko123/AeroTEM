using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AeroTEM.Models.Tables;

[Table("Transmitter")]
public partial class Transmitter
{
    [Key]
    [Column("TransmitterID")]
    public int TransmitterId { get; set; }

    [StringLength(100)]
    public string Model { get; set; } = null!;

    [Column(TypeName = "decimal(8, 2)")]
    public decimal? RepetitionRate { get; set; }

    [StringLength(20)]
    public string? Polarity { get; set; }

    public int? PhasesCount { get; set; }

    public DateOnly? CalibrationDate { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    public string? Comment { get; set; }

    [InverseProperty("Transmitter")]
    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
}
