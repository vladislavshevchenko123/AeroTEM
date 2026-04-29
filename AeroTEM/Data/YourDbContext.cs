using System;
using System.Collections.Generic;
using AeroTEM.Models.Tables;
using Microsoft.EntityFrameworkCore;

namespace AeroTEM.Data;

public partial class YourDbContext : DbContext
{
    public YourDbContext()
    {
    }

    public YourDbContext(DbContextOptions<YourDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Area> Areas { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<Measurement> Measurements { get; set; }

    public virtual DbSet<MeasurementPoint> MeasurementPoints { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<Receiver> Receivers { get; set; }

    public virtual DbSet<SurveyLine> SurveyLines { get; set; }

    public virtual DbSet<Transmitter> Transmitters { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=SHEFOVLAD-PC;Database=AeroTEM;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Area>(entity =>
        {
            entity.HasKey(e => e.AreaId).HasName("PK__Area__70B82028071E6B26");

            entity.HasOne(d => d.Project).WithMany(p => p.Areas).HasConstraintName("FK__Area__ProjectID__797309D9");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.EquipmentId).HasName("PK__Equipmen__344745994C55708B");

            entity.HasOne(d => d.Receiver).WithMany(p => p.Equipment)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Equipment__Recei__72C60C4A");

            entity.HasOne(d => d.Transmitter).WithMany(p => p.Equipment)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Equipment__Trans__71D1E811");
        });

        modelBuilder.Entity<Measurement>(entity =>
        {
            entity.HasKey(e => e.MeasurementId).HasName("PK__Measurem__85599F98E13D1DCA");

            entity.HasOne(d => d.MeasurementPoint).WithMany(p => p.Measurements)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Measureme__Measu__06CD04F7");
        });

        modelBuilder.Entity<MeasurementPoint>(entity =>
        {
            entity.HasKey(e => e.MeasurementPointId).HasName("PK__Measurem__CB68B20F0F0313E3");

            entity.HasOne(d => d.SurveyLine).WithMany(p => p.MeasurementPoints)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Measureme__Surve__02FC7413");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjectId).HasName("PK__Project__761ABED08EE0E878");
        });

        modelBuilder.Entity<Receiver>(entity =>
        {
            entity.HasKey(e => e.ReceiverId).HasName("PK__Receiver__FEBB5F071D1D5DB5");
        });

        modelBuilder.Entity<SurveyLine>(entity =>
        {
            entity.HasKey(e => e.SurveyLineId).HasName("PK__SurveyLi__71E9544F8A7C4665");

            entity.HasOne(d => d.Equipment).WithMany(p => p.SurveyLines).HasConstraintName("FK__SurveyLin__Equip__7E37BEF6");

            entity.HasOne(d => d.Project).WithMany(p => p.SurveyLines)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__SurveyLin__Proje__7D439ABD");
        });

        modelBuilder.Entity<Transmitter>(entity =>
        {
            entity.HasKey(e => e.TransmitterId).HasName("PK__Transmit__328A41629268B3A1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CCACC2F4C6C6");

            entity.HasMany(d => d.Areas).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserAreaAccess",
                    r => r.HasOne<Area>().WithMany()
                        .HasForeignKey("AreaId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .HasConstraintName("FK__UserAreaA__AreaI__0C85DE4D"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .HasConstraintName("FK__UserAreaA__UserI__0B91BA14"),
                    j =>
                    {
                        j.HasKey("UserId", "AreaId").HasName("PK__UserArea__80834EAE18FCC16B");
                        j.ToTable("UserAreaAccess");
                        j.IndexerProperty<int>("UserId").HasColumnName("UserID");
                        j.IndexerProperty<int>("AreaId").HasColumnName("AreaID");
                    });

            entity.HasMany(d => d.Projects).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserProjectAccess",
                    r => r.HasOne<Project>().WithMany()
                        .HasForeignKey("ProjectId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .HasConstraintName("FK__UserProje__Proje__10566F31"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .HasConstraintName("FK__UserProje__UserI__0F624AF8"),
                    j =>
                    {
                        j.HasKey("UserId", "ProjectId").HasName("PK__UserProj__00E9674185F8255E");
                        j.ToTable("UserProjectAccess");
                        j.IndexerProperty<int>("UserId").HasColumnName("UserID");
                        j.IndexerProperty<int>("ProjectId").HasColumnName("ProjectID");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
