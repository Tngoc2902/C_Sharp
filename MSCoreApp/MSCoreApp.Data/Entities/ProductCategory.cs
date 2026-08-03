using MSCoreApp.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using MSCoreApp.Data.Interfaces;
using WebCoreApp.Domain.Interfaces;
using WebCoreApp.Domain.Sharedkernel;

namespace MSCoreApp.Data.Entities
{
    [Table("ProductCategory")]
    public class ProductCategory : DomainEntity<int>, IHasSeoMetaData, ISwitchable, ISortable, IDateTracking
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int? ParentId { get; set; }
        public int? HomeOder { get;set; }
        public string Image { get; set; }

        public bool? HomeFlag { get; set; }
        public string SeoPageTitle { get; set; }
        public string SeoPageDescription { get; set ; }
        public string SeoKeywords { get; set; }
        public string SeoAlias { get; set; }
        public int SortOder { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set ; }
        public Status Status { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}
