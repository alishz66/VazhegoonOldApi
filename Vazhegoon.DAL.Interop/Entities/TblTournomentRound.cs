using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblTournomentRound
    {
        public TblTournomentRound()
        {
            TblTRoundPlan = new HashSet<TblTRoundPlan>();
        }

        public int ID { get; set; }
        public int TournomentID { get; set; }
        public int RoundLevel { get; set; }
        public bool IsEnd { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime RoundStartTime { get; set; }

        [ForeignKey("TournomentID")]
        [InverseProperty("TblTournomentRound")]
        public virtual TblKnockoutTournoment Tournoment { get; set; }
        [InverseProperty("TRound")]
        public virtual ICollection<TblTRoundPlan> TblTRoundPlan { get; set; }
    }
}
