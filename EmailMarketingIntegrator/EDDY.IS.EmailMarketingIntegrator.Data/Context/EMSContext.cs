using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace EDDY.IS.EmailMarketingIntegrator.Data.Context
{
    public partial class EMSContext : DbContext
    {
        public EMSContext()
        {
        }

        public EMSContext(DbContextOptions<EMSContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ActiveCampaignIntegrationDetail> ActiveCampaignIntegrationDetail { get; set; }
        public virtual DbSet<Correspondent> Correspondent { get; set; }
        public virtual DbSet<ExternalIntegration> ExternalIntegration { get; set; }
        public virtual DbSet<ExternalIntegrationList> ExternalIntegrationList { get; set; }
        public virtual DbSet<ExternalIntegrationLog> ExternalIntegrationLog { get; set; }
        public virtual DbSet<Lead> Lead { get; set; }
        public virtual DbSet<VwEvergladesActiveCampaignCustomFieldValues> VwEvergladesActiveCampaignCustomFieldValues { get; set; }
        public virtual DbSet<VwPostActiveCampaignCustomFieldValues> VwPostActiveCampaignCustomFieldValues { get; set; }
        public virtual DbSet<VwCHCPActiveCampaignCustomFieldValues> VwCHCPActiveCampaignCustomFieldValues { get; set; }
        public virtual DbSet<VW_ExternalIntegrationLead> VW_ExternalIntegrationLeads { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ActiveCampaignIntegrationDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("ActiveCampaignIntegrationDetail", "email");

                entity.HasIndex(e => e.ExternalIntegrationId)
                    .HasName("UQ__ActiveCa__4B01FE11C61D4848")
                    .IsUnique();

                entity.Property(e => e.AccountName)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Apikey)
                    .IsRequired()
                    .HasColumnName("APIKey")
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.HasOne(d => d.ExternalIntegration)
                    .WithOne()
                    .HasForeignKey<ActiveCampaignIntegrationDetail>(d => d.ExternalIntegrationId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__ActiveCam__Exter__47C69FAC");
            });

            modelBuilder.Entity<Correspondent>(entity =>
            {
                entity.ToTable("Correspondent", "email");

                entity.HasOne(d => d.ExternalIntegration)
                    .WithMany(p => p.Correspondent)
                    .HasForeignKey(d => d.ExternalIntegrationId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Correspon__Exter__44EA3301");

                entity.HasOne(d => d.Lead)
                    .WithMany(p => p.Correspondent)
                    .HasForeignKey(d => d.LeadId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Correspon__LeadI__43F60EC8");
            });

            modelBuilder.Entity<ExternalIntegration>(entity =>
            {
                entity.ToTable("ExternalIntegration", "email");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<ExternalIntegrationList>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("ExternalIntegrationList", "email");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

                entity.HasOne(d => d.ExternalIntegration)
                    .WithMany()
                    .HasForeignKey(d => d.ExternalIntegrationId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__ExternalI__Exter__4AA30C57");
            });

            modelBuilder.Entity<ExternalIntegrationLog>(entity =>
            {
                entity.HasKey(e => e.LogId)
                    .HasName("PK__External__5E54864881A023F3");

                entity.ToTable("ExternalIntegrationLog", "email");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.LogCategory)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Message).IsUnicode(false);

                entity.Property(e => e.Request).IsUnicode(false);

                entity.Property(e => e.Response).IsUnicode(false);
            });

            modelBuilder.Entity<Lead>(entity =>
            {
                entity.Property(e => e.Address1)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Address2)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.City)
                    .HasMaxLength(64)
                    .IsUnicode(false);

                entity.Property(e => e.ClosedReasonCode)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.CountryCode)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Cpl)
                    .HasColumnName("CPL")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.ExternalId)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.FirstName)
                    .HasMaxLength(64)
                    .IsUnicode(false);

                entity.Property(e => e.IsleadId)
                    .HasColumnName("ISLeadId")
                    .HasColumnType("numeric(18, 0)");

                entity.Property(e => e.IsprogramProductId).HasColumnName("ISProgramProductId");

                entity.Property(e => e.LastName)
                    .HasMaxLength(64)
                    .IsUnicode(false);

                entity.Property(e => e.LeadGuid)
                    .HasColumnName("LeadGUID")
                    .HasDefaultValueSql("(newid())");

                entity.Property(e => e.LeadOwner)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.LeadStateId).HasDefaultValueSql("((1))");

                entity.Property(e => e.LeadStatusId).HasDefaultValueSql("((1))");

                entity.Property(e => e.LegacyGpleadId)
                    .HasColumnName("LegacyGPLeadId")
                    .HasMaxLength(18)
                    .IsFixedLength();

                entity.Property(e => e.Phone1)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Phone2)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PostalCode)
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.SalesforceId)
                    .HasMaxLength(18)
                    .IsFixedLength();

                entity.Property(e => e.SfupdatedDate)
                    .HasColumnName("SFUpdatedDate")
                    .HasColumnType("datetime");

                entity.Property(e => e.StartTerm)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.StateProvince)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SystemCreatedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

                entity.Property(e => e.UtmCampaign)
                    .HasColumnName("utm_campaign")
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.UtmChannel)
                    .HasColumnName("utm_channel")
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.UtmVendor)
                    .HasColumnName("utm_vendor")
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VwEvergladesActiveCampaignCustomFieldValues>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_EvergladesActiveCampaignCustomFieldValues", "email");

                entity.Property(e => e.Address1)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.CampusName)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.City)
                    .HasMaxLength(64)
                    .IsUnicode(false);

                entity.Property(e => e.CountryCode)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.InstitutionName)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Phone1)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PostalCode)
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.ProgramName).HasMaxLength(255);

                entity.Property(e => e.StateProvince)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VwPostActiveCampaignCustomFieldValues>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_PostActiveCampaignCustomFieldValues", "email");

                entity.Property(e => e.Program)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.currentlyhighschool)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.MobilePhone)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.parentEmail)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.parentfname)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.parentlname)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.parentPhone)
                    .HasMaxLength(50)
                    .IsUnicode(false);

            });

            modelBuilder.Entity<VwCHCPActiveCampaignCustomFieldValues>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_CHCPActiveCampaignCustomFieldValues", "email");

            });

            modelBuilder.Entity<VW_ExternalIntegrationLead>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_ExternalIntegrationLead", "email");

            });



            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
