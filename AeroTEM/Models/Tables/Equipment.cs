using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AeroTEM.Models.Tables;

public partial class Equipment
{
    [Key]
    [Column("EquipmentID")]
    public int EquipmentId { get; set; }

    [StringLength(100)]
    public string EquipmentName { get; set; } = null!;

    [Column("TransmitterID")]
    public int TransmitterId { get; set; }

    [Column("ReceiverID")]
    public int ReceiverId { get; set; }

    public DateOnly? InstallationDate { get; set; }

    public string? Comment { get; set; }

    [ForeignKey("ReceiverId")]
    [InverseProperty("Equipment")]
    public virtual Receiver Receiver { get; set; } = null!;

    [InverseProperty("Equipment")]
    public virtual ICollection<SurveyLine> SurveyLines { get; set; } = new List<SurveyLine>();

    [ForeignKey("TransmitterId")]
    [InverseProperty("Equipment")]
    public virtual Transmitter Transmitter { get; set; } = null!;
}
