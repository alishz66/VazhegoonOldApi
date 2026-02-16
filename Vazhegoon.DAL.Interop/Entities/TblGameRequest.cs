using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblGameRequest
    {
        public TblGameRequest()
        {
            TblGameWord = new HashSet<TblGameWord>();
        }

        public int ID { get; set; }
        public int HostUserID { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime RequestDate { get; set; }
        public int? GuestUserID { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? StartDate { get; set; }
        public bool IsEnd { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? EndDate { get; set; }
        public int HScore { get; set; }
        public int GScore { get; set; }
        public int GameType { get; set; }
        public string HostWords { get; set; }
        public string GuestWords { get; set; }
        public int? WinnerUserID { get; set; }
        public bool IsReady { get; set; }
        public int Price { get; set; }
        public int? HostLetHelpCount { get; set; }
        public int? GuestLetHelpCount { get; set; }
        public string HostHelp { get; set; }
        public string GuestHelp { get; set; }
        [Required]
        public string HostExtraWord { get; set; }
        [Required]
        public string GuestExtraWord { get; set; }
        public int? LeaverID { get; set; }

        [ForeignKey("GuestUserID")]
        [InverseProperty("TblGameRequestGuestUser")]
        public virtual TblUser GuestUser { get; set; }
        [ForeignKey("HostUserID")]
        [InverseProperty("TblGameRequestHostUser")]
        public virtual TblUser HostUser { get; set; }
        [InverseProperty("GameRequest")]
        public virtual ICollection<TblGameWord> TblGameWord { get; set; }
    }
}
