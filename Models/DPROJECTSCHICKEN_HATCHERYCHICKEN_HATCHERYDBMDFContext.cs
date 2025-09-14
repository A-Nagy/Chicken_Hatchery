using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Chicken_Hatchery.Models
{
    public partial class DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext : DbContext
    {
        public DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext()
        {
        }

        public DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext(DbContextOptions<DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ChickenCycle> ChickenCycle { get; set; }
        public virtual DbSet<Hatchery> Hatchery { get; set; }
        public virtual DbSet<Relationship> Relationship { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=D:\\Projects\\Chicken_Hatchery\\Chicken_HatcheryDB.mdf;Integrated Security=True;Connect Timeout=30");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "2.2.6-servicing-10079");

            modelBuilder.Entity<ChickenCycle>(entity =>
            {
                entity.HasKey(e => e.Number)
                    .HasName("PK__Chicken___78A1A19C22DF3491");

                entity.ToTable("Chicken_Cycle");

                entity.Property(e => e.Number).ValueGeneratedNever();

                entity.Property(e => e.CycleDuration).HasColumnName("Cycle_Duration");

                entity.Property(e => e.DudeDate)
                    .HasColumnName("Dude_Date")
                    .HasColumnType("date");

                entity.Property(e => e.DudeWeight).HasColumnName("Dude_Weight");

                entity.Property(e => e.ReceivedDate)
                    .HasColumnName("Received_Date")
                    .HasColumnType("date");

                entity.Property(e => e.ReceivedWeight).HasColumnName("Received_Weight");

                entity.Property(e => e.Type)
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Hatchery>(entity =>
            {
                entity.HasKey(e => e.Number)
                    .HasName("PK__Hatchery__78A1A19CA7CFD8AF");

                entity.Property(e => e.Number).ValueGeneratedNever();

                entity.Property(e => e.LastCheck)
                    .HasColumnName("Last_check")
                    .HasColumnType("date");

                entity.Property(e => e.Location)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.ProcessingType)
                    .HasColumnName("Processing_type")
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Relationship>(entity =>
            {
                entity.HasKey(e => new { e.HNumber, e.CcNumber })
                    .HasName("PK__Relation__67E5E38A8B448D5B");

                entity.Property(e => e.HNumber).HasColumnName("H_Number");

                entity.Property(e => e.CcNumber).HasColumnName("CC_Number");

                entity.Property(e => e.DayCount).HasColumnName("Day_Count");

                entity.Property(e => e.DayLoss).HasColumnName("Day_Loss");

                entity.Property(e => e.FeedQuantity).HasColumnName("Feed_quantity");

                entity.Property(e => e.Vaccination)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.HasOne(d => d.CcNumberNavigation)
                    .WithMany(p => p.Relationship)
                    .HasForeignKey(d => d.CcNumber)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Relations__CC_Nu__286302EC");

                entity.HasOne(d => d.HNumberNavigation)
                    .WithMany(p => p.Relationship)
                    .HasForeignKey(d => d.HNumber)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Relations__H_Num__276EDEB3");
            });
        }
    }
}
