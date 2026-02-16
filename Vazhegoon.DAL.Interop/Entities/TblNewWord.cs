using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblNewWord
    {
        public int ID { get; set; }
        [Required]
        [StringLength(50)]
        public string Word { get; set; }
        public byte Length { get; set; }
        public int? ChooseCount { get; set; }
        public bool IsConfirmed { get; set; }
        public int UserId { get; set; }
    }
}
