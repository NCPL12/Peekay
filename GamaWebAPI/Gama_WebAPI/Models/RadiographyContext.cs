using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class RadiographyContext : DbContext
    {
        public RadiographyContext()
        {
        }

        public RadiographyContext(DbContextOptions<RadiographyContext> options)
            : base(options)
        {
            this.ChangeTracker.LazyLoadingEnabled = false;
        }

        public virtual DbSet<AcceptanceAsPer> AcceptanceAsPers { get; set; }
        public virtual DbSet<Change> Changes { get; set; }
        public virtual DbSet<Company> Companies { get; set; }
        public virtual DbSet<Coverage> Coverages { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Defect> Defects { get; set; }
        public virtual DbSet<Direction> Directions { get; set; }
        public virtual DbSet<Energy> Energies { get; set; }
        public virtual DbSet<FilmAreaRow> FilmAreaRows { get; set; }
        public virtual DbSet<FilmConsumptionReportRow> FilmConsumptionReportRows { get; set; }
        public virtual DbSet<FilmSize> FilmSizes { get; set; }
        public virtual DbSet<FilmStockReportRow> FilmStockReportRows { get; set; }
        public virtual DbSet<FilmTransaction> FilmTransactions { get; set; }
        public virtual DbSet<FinalRTReport> FinalRTReports { get; set; }
        public virtual DbSet<FinalRTReportRow> FinalRtreportRows { get; set; }
        public virtual DbSet<FixedPattern> FixedPatterns { get; set; }
        public virtual DbSet<FixedPatternPerformanceRow> FixedPatternPerformanceRows { get; set; }
        public virtual DbSet<FixedPatternTemplate> FixedPatternTemplates { get; set; }
        public virtual DbSet<Foundry> Foundries { get; set; }
        public virtual DbSet<FPTemplateRow> FPTemplateRows { get; set; }
        public virtual DbSet<LocationClass> LocationClasses { get; set; }
        public virtual DbSet<Observation> Observations { get; set; }
        public virtual DbSet<Period> Periods { get; set; }
        public virtual DbSet<ProcedureReference> ProcedureReferences { get; set; }
        public virtual DbSet<Remark> Remarks { get; set; }
        public virtual DbSet<RetakeReason> RetakeReasons { get; set; }
        public virtual DbSet<RetakeReasonReportRow> RetakeReasonReportRows { get; set; }
        public virtual DbSet<RGReport> RGReports { get; set; }
        public virtual DbSet<RGReportRow> RGReportRows { get; set; }
        public virtual DbSet<RGReportRowType> RGReportRowTypes { get; set; }
        public virtual DbSet<RGStatus> RGStatuses { get; set; }
        public virtual DbSet<RTStatusReportRow> RTStatusReportRows { get; set; }
        public virtual DbSet<SegmentClass> SegmentClasses { get; set; }
        public virtual DbSet<Shift> Shifts { get; set; }
        public virtual DbSet<ShiftWisePerformanceRow> ShiftWisePerformanceRows { get; set; }
        public virtual DbSet<Specification> Specifications { get; set; }
        public virtual DbSet<Technician> Technicians { get; set; }
        public virtual DbSet<ThicknessRangeForEnergy> ThicknessRangeForEnergies { get; set; }
        public virtual DbSet<UploadedFile> UploadedFiles { get; set; }
        public virtual DbSet<Welder> Welders { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<UserRoleMapping> UserRoleMappings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

                optionsBuilder.UseSqlServer(configuration.GetConnectionString("RadiographyDatabase"), o => o.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));

                new SqlServerDbContextOptionsBuilder(optionsBuilder).UseRelationalNulls(true);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Latin1_General_CI_AI");

            modelBuilder.Entity<AcceptanceAsPer>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<Change>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.When).HasColumnType("datetime");

                entity.Property(e => e.Why).IsRequired();
            });

            modelBuilder.Entity<Company>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.Address).IsRequired();

                entity.Property(e => e.LogoID).HasColumnName("LogoID");

                entity.Property(e => e.Name).IsRequired();

                entity.Property(e => e.ShortName).IsRequired();

                entity.HasOne(d => d.Logo)
                    .WithMany(p => p.Companies)
                    .HasForeignKey(d => d.LogoID);
            });

            modelBuilder.Entity<Coverage>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasIndex(e => e.FoundryID, "Customers_FoundryId");

                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.Address).IsRequired();

                entity.Property(e => e.CustomerName).IsRequired();

                entity.Property(e => e.FoundryID).HasColumnName("FoundryID");

                entity.Property(e => e.LogoID).HasColumnName("LogoID");

                entity.Property(e => e.ShortName).IsRequired();

                entity.HasOne(d => d.Foundry)
                    .WithMany(p => p.Customers)
                    .HasForeignKey(d => d.FoundryID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("Foundry_Customers");

                entity.HasOne(d => d.Logo)
                    .WithMany(p => p.Customers)
                    .HasForeignKey(d => d.LogoID);
            });

            modelBuilder.Entity<Defect>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<Direction>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<Energy>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.Name).IsRequired();
            });

            modelBuilder.Entity<FilmAreaRow>(entity =>
            {
                entity.Property(e => e.ID)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");
            });

            modelBuilder.Entity<FilmConsumptionReportRow>(entity =>
            {
                entity.Property(e => e.ID)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");
            });

            modelBuilder.Entity<FilmSize>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<FilmStockReportRow>(entity =>
            {
                entity.Property(e => e.ID)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");
            });

            modelBuilder.Entity<FilmTransaction>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DirectionID).HasColumnName("DirectionID");

                entity.Property(e => e.FoundryID).HasColumnName("FoundryID");

                entity.HasOne(d => d.Direction)
                    .WithMany(p => p.FilmTransactions)
                    .HasForeignKey(d => d.DirectionID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FilmTransaction_Direction");

                entity.HasOne(d => d.Foundry)
                    .WithMany(p => p.FilmTransactions)
                    .HasForeignKey(d => d.FoundryID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FilmTransaction_Foundry");
            });

            modelBuilder.Entity<FinalRTReport>(entity =>
            {
                entity.ToTable("FinalRTReports");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CoverageID).HasColumnName("CoverageID");

                entity.Property(e => e.FixedPatternID).HasColumnName("FixedPatternID");

                entity.Property(e => e.ShiftID).HasColumnName("ShiftID");

                entity.Property(e => e.StatusID).HasColumnName("StatusID");

                entity.HasOne(d => d.Coverage)
                    .WithMany(p => p.FinalRTReports)
                    .HasForeignKey(d => d.CoverageID);

                entity.HasOne(d => d.FixedPattern)
                    .WithMany(p => p.FinalRTReports)
                    .HasForeignKey(d => d.FixedPatternID);

                entity.HasOne(d => d.Shift)
                    .WithMany(p => p.FinalRTReports)
                    .HasForeignKey(d => d.ShiftID);

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.FinalRTReports)
                    .HasForeignKey(d => d.StatusID);
            });

            modelBuilder.Entity<FinalRTReportRow>(entity =>
            {
                entity.ToTable("FinalRTReportRows");

                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.EnergyID).HasColumnName("EnergyID");

                entity.Property(e => e.FilmSizeID).HasColumnName("FilmSizeID");

                entity.HasOne(d => d.Energy)
                    .WithMany(p => p.FinalRTReportRows)
                    .HasForeignKey(d => d.EnergyID);

                entity.HasOne(d => d.FilmSize)
                    .WithMany(p => p.FinalRTReportRows)
                    .HasForeignKey(d => d.FilmSizeID);
            });

            modelBuilder.Entity<FixedPattern>(entity =>
            {
                entity.HasIndex(e => e.CustomerID, "FixedPattern_CustomerId");

                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.CustomerID).HasColumnName("CustomerID");

                entity.Property(e => e.FPNo).HasColumnName("FPNo");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.FixedPatterns)
                    .HasForeignKey(d => d.CustomerID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FixedPattern_Customer");
            });

            modelBuilder.Entity<FixedPatternPerformanceRow>(entity =>
            {
                entity.Property(e => e.ID)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");
            });

            modelBuilder.Entity<FixedPatternTemplate>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.CoverageID).HasColumnName("CoverageID");

                entity.Property(e => e.FixedPatternID).HasColumnName("FixedPatternID");

                entity.HasOne(d => d.Coverage)
                    .WithMany(p => p.FixedPatternTemplates)
                    .HasForeignKey(d => d.CoverageID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FixedPatternTemplate_Coverage");

                entity.HasOne(d => d.FixedPattern)
                    .WithMany(p => p.FixedPatternTemplates)
                    .HasForeignKey(d => d.FixedPatternID)
                    .HasConstraintName("FixedPatternTemplate_FixedPattern");
            });

            modelBuilder.Entity<Foundry>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.NextResetDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ReportNumberPrefix).IsRequired();
            });

            modelBuilder.Entity<FPTemplateRow>(entity =>
            {
                entity.ToTable("FPTemplateRows");

                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.FilmCount).HasDefaultValueSql("((1))");

                entity.Property(e => e.FilmSizeID).HasColumnName("FilmSizeID");

                entity.Property(e => e.FixedPatternTemplateID).HasColumnName("FixedPatternTemplateID");

                entity.Property(e => e.SFD).HasColumnName("SFD");

                entity.HasOne(d => d.FilmSize)
                    .WithMany(p => p.FPTemplateRows)
                    .HasForeignKey(d => d.FilmSizeID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FPTemplateRow_FilmSize");

                entity.HasOne(d => d.FixedPatternTemplate)
                    .WithMany(p => p.FPTemplateRows)
                    .HasForeignKey(d => d.FixedPatternTemplateID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FPTemplateRow_FixedPatternTemplate");
            });

            modelBuilder.Entity<LocationClass>(entity =>
            {
                entity.Property(e => e.ID)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");
            });

            modelBuilder.Entity<Observation>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<Period>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.FoundryID).HasColumnName("FoundryID");

                entity.Property(e => e.StartDate).HasColumnType("datetime");

                entity.HasOne(d => d.Foundry)
                    .WithMany(p => p.Periods)
                    .HasForeignKey(d => d.FoundryID);
            });

            modelBuilder.Entity<ProcedureReference>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<Remark>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<RetakeReason>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<RetakeReasonReportRow>(entity =>
            {
                entity.Property(e => e.ID)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");
            });

            modelBuilder.Entity<RGReport>(entity =>
            {
                entity.ToTable("RGReports");

                entity.HasIndex(e => new { e.ReportDate, e.FixedPatternID, e.CoverageID }, "RGReport_ReportDate");

                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.CoverageID).HasColumnName("CoverageID");

                entity.Property(e => e.DateOfTest).HasColumnType("datetime");

                entity.Property(e => e.FixedPatternID).HasColumnName("FixedPatternID");

                entity.Property(e => e.ReportDate).HasColumnType("datetime");

                entity.Property(e => e.RTNo).HasColumnName("RTNo");

                entity.Property(e => e.ShiftID).HasColumnName("ShiftID");

                entity.Property(e => e.StatusID).HasColumnName("StatusID");

                entity.HasOne(d => d.Coverage)
                    .WithMany(p => p.RGReports)
                    .HasForeignKey(d => d.CoverageID)
                    .HasConstraintName("RGReport_Coverage");

                entity.HasOne(d => d.FixedPattern)
                    .WithMany(p => p.RGReports)
                    .HasForeignKey(d => d.FixedPatternID)
                    .HasConstraintName("RGReport_FixedPattern");

                entity.HasOne(d => d.Shift)
                    .WithMany(p => p.RGReports)
                    .HasForeignKey(d => d.ShiftID)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("RGReport_Shift");

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.RGReports)
                    .HasForeignKey(d => d.StatusID)
                    .HasConstraintName("RGReport_Status");
            });

            modelBuilder.Entity<RGReportRow>(entity =>
            {
                entity.ToTable("RGReportRows");

                entity.HasIndex(e => e.RGReportID, "RGReportRows_RGReportId");

                entity.HasIndex(e => e.RemarkID, "RGReportRows_RemarkId");

                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.EnergyID).HasColumnName("EnergyID");

                entity.Property(e => e.FilmCount).HasDefaultValueSql("((1))");

                entity.Property(e => e.FilmSizeID).HasColumnName("FilmSizeID");

                entity.Property(e => e.FPSLNo).HasColumnName("FPSLNo");

                entity.Property(e => e.RemarkID).HasColumnName("RemarkID");

                entity.Property(e => e.RetakeReasonID).HasColumnName("RetakeReasonID");

                entity.Property(e => e.RGReportID).HasColumnName("RGReportID");

                entity.Property(e => e.RowTypeID).HasColumnName("RowTypeID");

                entity.Property(e => e.SFD).HasColumnName("SFD");

                entity.Property(e => e.TechnicianID).HasColumnName("TechnicianID");

                entity.Property(e => e.WelderID).HasColumnName("WelderID");

                entity.HasOne(d => d.Energy)
                    .WithMany(p => p.RGReportRows)
                    .HasForeignKey(d => d.EnergyID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("RGReportRow_Energy");

                entity.HasOne(d => d.FilmSize)
                    .WithMany(p => p.RGReportRows)
                    .HasForeignKey(d => d.FilmSizeID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("RGReportRow_FilmSize");

                entity.HasOne(d => d.Remark)
                    .WithMany(p => p.RGReportRows)
                    .HasForeignKey(d => d.RemarkID)
                    .HasConstraintName("RGReportRow_Remark");

                entity.HasOne(d => d.RetakeReason)
                    .WithMany(p => p.RGReportRows)
                    .HasForeignKey(d => d.RetakeReasonID);

                entity.HasOne(d => d.RGReport)
                    .WithMany(p => p.RGReportRows)
                    .HasForeignKey(d => d.RGReportID)
                    .HasConstraintName("RGReportRow_RGReport");

                entity.HasOne(d => d.RowType)
                    .WithMany(p => p.RgreportRows)
                    .HasForeignKey(d => d.RowTypeID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("RGReportRow_RowType");

                entity.HasOne(d => d.Technician)
                    .WithMany(p => p.RGReportRows)
                    .HasForeignKey(d => d.TechnicianID)
                    .HasConstraintName("RGReportRow_Technician");

                entity.HasOne(d => d.Welder)
                    .WithMany(p => p.RGReportRows)
                    .HasForeignKey(d => d.WelderID)
                    .HasConstraintName("RGReportRow_Welder");
            });

            modelBuilder.Entity<RGReportRowType>(entity =>
            {
                entity.ToTable("RGReportRowTypes");

                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<RGStatus>(entity =>
            {
                entity.ToTable("RGStatus");

                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<RTStatusReportRow>(entity =>
            {
                entity.ToTable("RTStatusReportRows");

                entity.Property(e => e.ID)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");
            });

            modelBuilder.Entity<SegmentClass>(entity =>
            {
                entity.Property(e => e.ID)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");
            });

            modelBuilder.Entity<Shift>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<ShiftWisePerformanceRow>(entity =>
            {
                entity.Property(e => e.ID)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");
            });

            modelBuilder.Entity<Specification>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<Technician>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<ThicknessRangeForEnergy>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.EnergyID).HasColumnName("EnergyID");

                entity.HasOne(d => d.Energy)
                    .WithMany(p => p.ThicknessRangeForEnergies)
                    .HasForeignKey(d => d.EnergyID)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("ThicknessRangeForEnergy_Energy");
            });

            modelBuilder.Entity<UploadedFile>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<Welder>(entity =>
            {
                entity.Property(e => e.ID).HasColumnName("ID");
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(e => e.RoleId).ValueGeneratedNever();

                entity.Property(e => e.RoleName).HasMaxLength(256);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.UserId).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Email).HasMaxLength(256);

                entity.Property(e => e.FriendlyName).HasMaxLength(256);

                entity.Property(e => e.LastLoginDate).HasColumnType("datetime");

                entity.Property(e => e.PhoneNumber).HasMaxLength(15);

                entity.Property(e => e.UserName).HasMaxLength(256);
            });

            modelBuilder.Entity<UserRoleMapping>(entity =>
            {
                entity.HasKey(e => e.UserRoleId);

                entity.ToTable("UserRoleMapping");

                entity.Property(e => e.UserRoleId).ValueGeneratedNever();

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.UserRoleMappings)
                    .HasForeignKey(d => d.RoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_UserRoleMapping_Roles");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.UserRoleMappings)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_UserRoleMapping_User");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
