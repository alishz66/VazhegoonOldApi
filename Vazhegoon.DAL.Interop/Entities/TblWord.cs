using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblWord
    {
        public int ID { get; set; }
        [Required]
        [StringLength(7)]
        public string Word { get; set; }
        public byte? Length { get; set; }
        public int ChooseCount { get; set; }
    }
}
