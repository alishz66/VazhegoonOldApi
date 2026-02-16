using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblFreeCoin
    {
        public int ID { get; set; }
        public int ChanceCount { get; set; }
        [StringLength(500)]
        public string Choices { get; set; }
    }
}
