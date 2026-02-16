using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblUserFreeCoin
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime LastFreeCoinDate { get; set; }
    }
}
