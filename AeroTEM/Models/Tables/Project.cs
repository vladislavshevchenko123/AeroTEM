using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AeroTEM.Models.Tables;

[Table("Project")]
public partial class Project
{
    [Key]
    [Column("ProjectID")]
    public int ProjectId { get; set; }

    [StringLength(255)]
    public string ProjectName { get; set; } = null!;

    [StringLength(50)]
    public string WorkType { get; set; } = null!;

    [Column("ProjectLeaderID")]
    public int ProjectLeaderId { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal? Budget { get; set; }

    public string? ResearchGoal { get; set; }

    public string? Methodology { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = null!;

    [InverseProperty("Project")]
    public virtual ICollection<Area> Areas { get; set; } = new List<Area>();

    [InverseProperty("Project")]
    public virtual ICollection<SurveyLine> SurveyLines { get; set; } = new List<SurveyLine>();

    [ForeignKey("ProjectId")]
    [InverseProperty("Projects")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
