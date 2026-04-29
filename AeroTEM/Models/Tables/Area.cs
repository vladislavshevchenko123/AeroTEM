using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AeroTEM.Models.Tables;

[Table("Area")]
public partial class Area
{
    [Key]
    [Column("AreaID")]
    public int AreaId { get; set; }

    [StringLength(255)]
    public string AreaName { get; set; } = null!;

    [StringLength(255)]
    public string? Client { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? AreaArea { get; set; }

    [Column("ProjectID")]
    public int? ProjectId { get; set; }

    public DateOnly? WorkStartDate { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    public string? Notes { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("Areas")]
    public virtual Project? Project { get; set; }

    [ForeignKey("AreaId")]
    [InverseProperty("Areas")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
