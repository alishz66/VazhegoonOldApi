using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblKnockoutTournoment
    {
        public TblKnockoutTournoment()
        {
            TblTournomentRound = new HashSet<TblTournomentRound>();
            TblTournomentUser = new HashSet<TblTournomentUser>();
        }

        public int ID { get; set; }
        [Required]
        [StringLength(100)]
        public string Title { get; set; }
        [Required]
        [StringLength(500)]
        public string Description { get; set; }
        public int MinPlayerCount { get; set; }
        public int MaxPlayerCount { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime StartDate { get; set; }
        public bool IsStart { get; set; }
        public bool IsEnd { get; set; }
        public int RoundTime { get; set; }
        public int Price { get; set; }
        public int RoundRestTime { get; set; }

        [InverseProperty("Tournoment")]
        public virtual ICollection<TblTournomentRound> TblTournomentRound { get; set; }
        [InverseProperty("Tournoment")]
        public virtual ICollection<TblTournomentUser> TblTournomentUser { get; set; }
    }
}
