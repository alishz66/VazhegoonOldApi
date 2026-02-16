using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblArchivedGame
    {
        public int ID { get; set; }
        public int HostUserID { get; set; }
        public int? GuestUserID { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? StartDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? EndDate { get; set; }
        public int HScore { get; set; }
        public int GScore { get; set; }
        public byte GameType { get; set; }
        [StringLength(512)]
        public string HostWords { get; set; }
        [StringLength(512)]
        public string GuestWords { get; set; }

        [ForeignKey("GuestUserID")]
        [InverseProperty("TblArchivedGameGuestUser")]
        public virtual TblUser GuestUser { get; set; }
        [ForeignKey("HostUserID")]
        [InverseProperty("TblArchivedGameHostUser")]
        public virtual TblUser HostUser { get; set; }
    }
}
