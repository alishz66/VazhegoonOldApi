using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblTRoundPlan
    {
        public int ID { get; set; }
        public int TRoundID { get; set; }
        public int FirstUserID { get; set; }
        public int SeccondUserID { get; set; }
        public int FirstUScore { get; set; }
        public int SeccondUScore { get; set; }
        public int? WinnerUserID { get; set; }

        [ForeignKey("FirstUserID")]
        [InverseProperty("TblTRoundPlanFirstUser")]
        public virtual TblUser FirstUser { get; set; }
        [ForeignKey("SeccondUserID")]
        [InverseProperty("TblTRoundPlanSeccondUser")]
        public virtual TblUser SeccondUser { get; set; }
        [ForeignKey("TRoundID")]
        [InverseProperty("TblTRoundPlan")]
        public virtual TblTournomentRound TRound { get; set; }
        [ForeignKey("WinnerUserID")]
        [InverseProperty("TblTRoundPlanWinnerUser")]
        public virtual TblUser WinnerUser { get; set; }
    }
}
