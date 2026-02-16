using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblUser
    {
        public TblUser()
        {
            TblArchivedGameGuestUser = new HashSet<TblArchivedGame>();
            TblArchivedGameHostUser = new HashSet<TblArchivedGame>();
            TblGameRequestGuestUser = new HashSet<TblGameRequest>();
            TblGameRequestHostUser = new HashSet<TblGameRequest>();
            TblTRoundPlanFirstUser = new HashSet<TblTRoundPlan>();
            TblTRoundPlanSeccondUser = new HashSet<TblTRoundPlan>();
            TblTRoundPlanWinnerUser = new HashSet<TblTRoundPlan>();
            TblTournomentUser = new HashSet<TblTournomentUser>();
        }

        public int ID { get; set; }
        [Required]
        [StringLength(128)]
        public string UserName { get; set; }
        [Required]
        [StringLength(1024)]
        public string Password { get; set; }
        [Required]
        [StringLength(128)]
        public string Email { get; set; }
        [StringLength(128)]
        public string FirstName { get; set; }
        [StringLength(128)]
        public string LastName { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? RegisterDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastLoginDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastFaildTryDate { get; set; }
        public int? FaildTryCount { get; set; }
        [StringLength(50)]
        public string Mobile { get; set; }
        public bool IsBot { get; set; }
        public int? DifficultyLevel { get; set; }
        public int? WinPoint { get; set; }
        public int? ScorePoint { get; set; }
        public int Coin { get; set; }
        public bool IsAdmin { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }

        [InverseProperty("GuestUser")]
        public virtual ICollection<TblArchivedGame> TblArchivedGameGuestUser { get; set; }
        [InverseProperty("HostUser")]
        public virtual ICollection<TblArchivedGame> TblArchivedGameHostUser { get; set; }
        [InverseProperty("GuestUser")]
        public virtual ICollection<TblGameRequest> TblGameRequestGuestUser { get; set; }
        [InverseProperty("HostUser")]
        public virtual ICollection<TblGameRequest> TblGameRequestHostUser { get; set; }
        [InverseProperty("FirstUser")]
        public virtual ICollection<TblTRoundPlan> TblTRoundPlanFirstUser { get; set; }
        [InverseProperty("SeccondUser")]
        public virtual ICollection<TblTRoundPlan> TblTRoundPlanSeccondUser { get; set; }
        [InverseProperty("WinnerUser")]
        public virtual ICollection<TblTRoundPlan> TblTRoundPlanWinnerUser { get; set; }
        [InverseProperty("User")]
        public virtual ICollection<TblTournomentUser> TblTournomentUser { get; set; }
    }
}
