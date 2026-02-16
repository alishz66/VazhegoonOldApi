using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vazhegoon.DAL.Interop.Entities
{
    public partial class TblSiteStatistic
    {
        public long ID { get; set; }
        [Required]
        [StringLength(16)]
        public string IPAddress { get; set; }
        [StringLength(1024)]
        public string PrevPage { get; set; }
        [StringLength(1024)]
        public string VisitPage { get; set; }
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int Hour { get; set; }
        public int Minute { get; set; }
        [StringLength(20)]
        public string Browser { get; set; }
        [StringLength(20)]
        public string OS { get; set; }
    }
}
