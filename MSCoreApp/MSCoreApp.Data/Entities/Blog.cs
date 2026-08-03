using MSCoreApp.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebCoreApp.Domain.Interfaces;
using WebCoreApp.Domain.Sharedkernel;

namespace MSCoreApp.Data.Entities
{
    [Table("Blogs")]
    public class Blog : DomainEntity<int>, ISwitchable,IHasSeoMetaData
    {
        [StringLength(250)]
        [Required]

        public string Name { get; set; }

        [StringLength(250)]
        public string Image {  get; set; }

        [StringLength(250)] [Required]
        public string Description { get; set; }

        [StringLength(250)]
        [Required]
        public string Content {  get; set; }

        public Status Status { get; set; }
        public string SeoPageTitle { get; set ; }
        public string SeoPageDescription { get; set ; }
        public string SeoKeywords { get; set; }
        public string SeoAlias { get; set; }
    }
}
