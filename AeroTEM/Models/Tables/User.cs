using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AeroTEM.Models.Tables;

[Table("User")]
[Index("Login", Name = "UQ__User__5E55825BB568F95F", IsUnique = true)]
public partial class User
{
    [Key]
    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(50)]
    public string Login { get; set; } = null!;

    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(255)]
    public string FullName { get; set; } = null!;

    [StringLength(100)]
    public string? Position { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    public DateOnly RegistrationDate { get; set; }

    [StringLength(20)]
    public string AccountStatus { get; set; } = null!;

    [StringLength(50)]
    public string Role { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Users")]
    public virtual ICollection<Area> Areas { get; set; } = new List<Area>();

    [ForeignKey("UserId")]
    [InverseProperty("Users")]
    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
