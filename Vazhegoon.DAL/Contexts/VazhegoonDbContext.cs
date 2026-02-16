using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Vazhegoon.DAL.Interop.Entities;

namespace Vazhegoon.DAL.Contexts
{
    public partial class VazhegoonDbContext : DbContext
    {
        public VazhegoonDbContext()
        {
        }

        public VazhegoonDbContext(DbContextOptions<VazhegoonDbContext> options)
            : base(options)
        {
        }
        public DbQuery<vwUserGameStatistics> vwUserGameStatistics { get; set; }
        public DbQuery<vwWord> vwWord { get; set; }
        public DbQuery<vwGameRequest> vwGameRequest { get; set; }
        public virtual DbSet<TblArchivedGame> TblArchivedGame { get; set; }
        public virtual DbSet<TblContactUs> TblContactUs { get; set; }
        public virtual DbSet<TblFreeCoin> TblFreeCoin { get; set; }
        public virtual DbSet<TblGameRequest> TblGameRequest { get; set; }
        public virtual DbSet<TblGameType> TblGameType { get; set; }
        public virtual DbSet<TblGameWord> TblGameWord { get; set; }
        public virtual DbSet<TblKnockoutTournoment> TblKnockoutTournoment { get; set; }
        public virtual DbSet<TblNewWord> TblNewWord { get; set; }
        public virtual DbSet<TblSetting> TblSetting { get; set; }
        public virtual DbSet<TblSiteStatistic> TblSiteStatistic { get; set; }
        public virtual DbSet<TblTRoundPlan> TblTRoundPlan { get; set; }
        public virtual DbSet<TblTotalStatistic> TblTotalStatistic { get; set; }
        public virtual DbSet<TblTournomentRound> TblTournomentRound { get; set; }
        public virtual DbSet<TblTournomentUser> TblTournomentUser { get; set; }
        public virtual DbSet<TblUser> TblUser { get; set; }
        public virtual DbSet<TblUserFreeCoin> TblUserFreeCoin { get; set; }
        public virtual DbSet<TblUserToken> TblUserToken { get; set; }
        public virtual DbSet<TblWord> TblWord { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Infra.Connection.GetMainConnectionString(),
               sqlServerOptions => { sqlServerOptions.CommandTimeout(60 * 15); });
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "2.2.6-servicing-10079");

            modelBuilder.Query<vwGameRequest>().Ignore(c => c.GameWords);

            modelBuilder.Query<vwUserGameStatistics>().Ignore(c => c.LastGames);

            modelBuilder.Entity<TblUser>().HasData(
             new TblUser()
             {
                 FirstName = "علی",
                 LastName = "شیرازی",
                 Mobile = "09124754661",
                 ID = 1,
                 UserName = "ali",
                 Coin = 20000,
                 Email = "ali.shirazi.zand@gmail.com",
                 IsAdmin = true,
                 IsBot = false,
                 Password = "",
                 RegisterDate = DateTime.Now,
                 PasswordHash = Convert.FromBase64String("hL4XVVwhEnplJWDQttnTUDhVQz3hbaskvlV9EH4WNkXh/nwXMzIVCWMEYad12QlkdlrrMkc8pe7IzCHK9WS3lQ=="),
                 PasswordSalt = Convert.FromBase64String("5UKlbo72Ny1kPakqBv3fpfTVlPSsCcLI7ysNSuiYxzKmwGbg2sGyvVGN3MNxo96bCVP+mf9yBrsnLQKmx715NyL4M40pGmUzMlwPuMJi5sFaD++YGSXes+8aQ+T6LR/EIEOIvG6QKyvF+P8NLs0MjWngyLgjGagr3iVDIg27kDc=")
             }
             );

            modelBuilder.Entity<TblArchivedGame>(entity =>
            {
                entity.HasOne(d => d.GuestUser)
                    .WithMany(p => p.TblArchivedGameGuestUser)
                    .HasForeignKey(d => d.GuestUserID)
                    .HasConstraintName("FK_TblArchivedGame_TblUser1");

                entity.HasOne(d => d.HostUser)
                    .WithMany(p => p.TblArchivedGameHostUser)
                    .HasForeignKey(d => d.HostUserID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TblArchivedGame_TblUser");
            });

            modelBuilder.Entity<TblContactUs>(entity =>
            {
                entity.Property(e => e.Number).IsUnicode(false);
            });

            modelBuilder.Entity<TblFreeCoin>(entity =>
            {
                entity.Property(e => e.ID).ValueGeneratedNever();
            });

            modelBuilder.Entity<TblGameRequest>(entity =>
            {
                entity.Property(e => e.GuestExtraWord).HasDefaultValueSql("(N'')");

                entity.Property(e => e.GuestLetHelpCount).HasDefaultValueSql("((0))");

                entity.Property(e => e.HostExtraWord).HasDefaultValueSql("('')");

                entity.Property(e => e.HostLetHelpCount).HasDefaultValueSql("((0))");

                entity.HasOne(d => d.GuestUser)
                    .WithMany(p => p.TblGameRequestGuestUser)
                    .HasForeignKey(d => d.GuestUserID)
                    .HasConstraintName("FK_TblGameRequest_TblUser1");

                entity.HasOne(d => d.HostUser)
                    .WithMany(p => p.TblGameRequestHostUser)
                    .HasForeignKey(d => d.HostUserID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TblGameRequest_TblUser");
            });

            modelBuilder.Entity<TblGameType>(entity =>
            {
                entity.Property(e => e.ID).ValueGeneratedNever();

                entity.Property(e => e.ExtraWordCoin).HasDefaultValueSql("((5))");

                entity.Property(e => e.MaxWordCount).HasDefaultValueSql("((10))");

                entity.Property(e => e.MinLetterCount).HasDefaultValueSql("((5))");
            });

            modelBuilder.Entity<TblGameWord>(entity =>
            {
                entity.Property(e => e.WordsNotInGame).HasDefaultValueSql("(N'')");

                entity.HasOne(d => d.GameRequest)
                    .WithMany(p => p.TblGameWord)
                    .HasForeignKey(d => d.GameRequestID)
                    .HasConstraintName("FK_TblGameWord_TblGameRequest");
            });

            modelBuilder.Entity<TblNewWord>(entity =>
            {
                entity.Property(e => e.ChooseCount).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<TblSetting>(entity =>
            {
                entity.Property(e => e.Title).ValueGeneratedNever();

                entity.Property(e => e.id).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<TblTRoundPlan>(entity =>
            {
                entity.HasOne(d => d.FirstUser)
                    .WithMany(p => p.TblTRoundPlanFirstUser)
                    .HasForeignKey(d => d.FirstUserID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TblTRoundPlan_TblUser");

                entity.HasOne(d => d.SeccondUser)
                    .WithMany(p => p.TblTRoundPlanSeccondUser)
                    .HasForeignKey(d => d.SeccondUserID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TblTRoundPlan_TblUser1");

                entity.HasOne(d => d.TRound)
                    .WithMany(p => p.TblTRoundPlan)
                    .HasForeignKey(d => d.TRoundID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TblTRoundPlan_TblTournomentRound");

                entity.HasOne(d => d.WinnerUser)
                    .WithMany(p => p.TblTRoundPlanWinnerUser)
                    .HasForeignKey(d => d.WinnerUserID)
                    .HasConstraintName("FK_TblTRoundPlan_TblUser2");
            });

            modelBuilder.Entity<TblTournomentRound>(entity =>
            {
                entity.HasOne(d => d.Tournoment)
                    .WithMany(p => p.TblTournomentRound)
                    .HasForeignKey(d => d.TournomentID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TblTournomentRound_TblKnockoutTournoment");
            });

            modelBuilder.Entity<TblTournomentUser>(entity =>
            {
                entity.HasOne(d => d.Tournoment)
                    .WithMany(p => p.TblTournomentUser)
                    .HasForeignKey(d => d.TournomentID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TblTournomentUser_TblKnockoutTournoment");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TblTournomentUser)
                    .HasForeignKey(d => d.UserID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TblTournomentUser_TblUser");
            });

            modelBuilder.Entity<TblUser>(entity =>
            {
                entity.Property(e => e.Coin).HasDefaultValueSql("((1000))");

                entity.Property(e => e.WinPoint).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<TblUserToken>(entity =>
            {
                entity.Property(e => e.IsValid).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<TblWord>(entity =>
            {
                entity.HasIndex(e => e.Word)
                    .HasName("IX_TblWord")
                    .IsUnique();
            });
        }
    }
}
