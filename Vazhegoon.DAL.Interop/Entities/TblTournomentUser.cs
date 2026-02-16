using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblTournomentUser
    {
        public int ID { get; set; }
        public int TournomentID { get; set; }
        public int UserID { get; set; }
        public int Rank { get; set; }

        [ForeignKey("TournomentID")]
        [InverseProperty("TblTournomentUser")]
        public virtual TblKnockoutTournoment Tournoment { get; set; }
        [ForeignKey("UserID")]
        [InverseProperty("TblTournomentUser")]
        public virtual TblUser User { get; set; }
    }
}
