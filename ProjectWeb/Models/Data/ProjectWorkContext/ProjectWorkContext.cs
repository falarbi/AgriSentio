using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProjectWeb.Models.Data.ViewModels;

namespace ProjectWeb.Models.Data.ProjectWorkContext;

public partial class ProjectWorkContext : DbContext
{
    public ProjectWorkContext()
    {
    }

    public ProjectWorkContext(DbContextOptions<ProjectWorkContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Crop> Crops { get; set; }

    public virtual DbSet<Diagnosis> Diagnoses { get; set; }

    public virtual DbSet<Disease> Diseases { get; set; }

    public virtual DbSet<Farmer> Farmers { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public virtual DbSet<Officer> Officers { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=AWESOME\\SQLEXPRESS;Database=ProjectWork; Integrated Security = true; MultipleActiveResultSets=true; TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Crop>(entity =>
        {
            entity.HasKey(e => e.Cropid)
                .HasName("PK12")
                .IsClustered(false);

            entity.ToTable("CROP");

            entity.Property(e => e.Cropid).HasColumnName("CROPID");
            entity.Property(e => e.Cropname)
                .HasMaxLength(255)
                .HasColumnName("CROPNAME");
            entity.Property(e => e.Farmerid).HasColumnName("FARMERID");

            entity.HasOne(d => d.Farmer).WithMany(p => p.Crops)
                .HasForeignKey(d => d.Farmerid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefFARMER13");
        });

        modelBuilder.Entity<Diagnosis>(entity =>
        {
            entity.HasKey(e => e.Diagnosisid)
                .HasName("PK15")
                .IsClustered(false);

            entity.ToTable("DIAGNOSIS");

            entity.Property(e => e.Diagnosisid).HasColumnName("DIAGNOSISID");
            entity.Property(e => e.Diagnosisnote)
                .HasColumnType("text")
                .HasColumnName("DIAGNOSISNOTE");
            entity.Property(e => e.Diseaseid).HasColumnName("DISEASEID");
            entity.Property(e => e.Farmerid).HasColumnName("FARMERID");
            entity.Property(e => e.Officerid).HasColumnName("OFFICERID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasColumnName("STATUS");

            entity.HasOne(d => d.Disease).WithMany(p => p.Diagnoses)
                .HasForeignKey(d => d.Diseaseid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefDISEASE18");

            entity.HasOne(d => d.Farmer).WithMany(p => p.Diagnoses)
                .HasForeignKey(d => d.Farmerid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefFARMER16");

            entity.HasOne(d => d.Officer).WithMany(p => p.Diagnoses)
                .HasForeignKey(d => d.Officerid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefOFFICER17");
        });

        modelBuilder.Entity<Disease>(entity =>
        {
            entity.HasKey(e => e.Diseaseid)
                .HasName("PK16")
                .IsClustered(false);

            entity.ToTable("DISEASE");

            entity.Property(e => e.Diseaseid).HasColumnName("DISEASEID");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Diseasename)
                .HasMaxLength(255)
                .HasColumnName("DISEASENAME");
            entity.Property(e => e.Prevention)
                .HasColumnType("text")
                .HasColumnName("PREVENTION");
            entity.Property(e => e.Symptoms)
                .HasColumnType("text")
                .HasColumnName("SYMPTOMS");
        });

        modelBuilder.Entity<Farmer>(entity =>
        {
            entity.HasKey(e => e.Farmerid)
                .HasName("PK11")
                .IsClustered(false);

            entity.ToTable("FARMER");

            entity.Property(e => e.Farmerid).HasColumnName("FARMERID");
            entity.Property(e => e.Firstname)
                .HasMaxLength(255)
                .HasColumnName("FIRSTNAME");
            entity.Property(e => e.Lastname)
                .HasMaxLength(255)
                .HasColumnName("LASTNAME");
            entity.Property(e => e.Location)
                .HasMaxLength(255)
                .HasColumnName("LOCATION");
            entity.Property(e => e.Region)
                .HasMaxLength(50)
                .HasColumnName("REGION");
            entity.Property(e => e.Userid).HasColumnName("USERID");

            entity.HasOne(d => d.User).WithMany(p => p.Farmers)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefUSERS11");
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(e => e.Feedbackid)
                .HasName("PK13")
                .IsClustered(false);

            entity.ToTable("FEEDBACK");

            entity.Property(e => e.Feedbackid).HasColumnName("FEEDBACKID");
            entity.Property(e => e.Comment)
                .HasColumnType("text")
                .HasColumnName("COMMENT");
            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasColumnName("DATE");
            entity.Property(e => e.Farmerid).HasColumnName("FARMERID");
            entity.Property(e => e.Officerid).HasColumnName("OFFICERID");

            entity.HasOne(d => d.Farmer).WithMany(p => p.Feedbacks)
                .HasForeignKey(d => d.Farmerid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefFARMER14");

            entity.HasOne(d => d.Officer).WithMany(p => p.Feedbacks)
                .HasForeignKey(d => d.Officerid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefOFFICER15");
        });

        modelBuilder.Entity<Officer>(entity =>
        {
            entity.HasKey(e => e.Officerid)
                .HasName("PK14")
                .IsClustered(false);

            entity.ToTable("OFFICER");

            entity.Property(e => e.Officerid).HasColumnName("OFFICERID");
            entity.Property(e => e.Department)
                .HasMaxLength(255)
                .HasColumnName("DEPARTMENT");
            entity.Property(e => e.Region)
                .HasMaxLength(255)
                .HasColumnName("REGION");
            entity.Property(e => e.Userid).HasColumnName("USERID");

            entity.HasOne(d => d.User).WithMany(p => p.Officers)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefUSERS12");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Roleid)
                .HasName("PK9")
                .IsClustered(false);

            entity.ToTable("ROLES");

            entity.Property(e => e.Roleid).HasColumnName("ROLEID");
            entity.Property(e => e.Rolename)
                .HasMaxLength(10)
                .HasColumnName("ROLENAME");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Userid)
                .HasName("PK10")
                .IsClustered(false);

            entity.ToTable("USERS");

            entity.Property(e => e.Userid).HasColumnName("USERID");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Firstname)
                .HasMaxLength(255)
                .HasColumnName("FIRSTNAME");
            entity.Property(e => e.Lastname)
                .HasMaxLength(255)
                .HasColumnName("LASTNAME");
            entity.Property(e => e.Password)
                .HasMaxLength(70)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.Phonenumber)
                .HasMaxLength(16)
                .HasColumnName("PHONENUMBER");
            entity.Property(e => e.Roleid).HasColumnName("ROLEID");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.Roleid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RefROLES10");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

public DbSet<ProjectWeb.Models.Data.ViewModels.DiseaseViewModel> DiseaseViewModel { get; set; } = default!;
}
