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
    [Table("Functions")]
    public class Function : DomainEntity<string>, ISwitchable , ISortable
    {
        public Function() { }
        public Function(string name, string url, string parentId, string iconCss, Status status, int sortOder)
        {
            this.Name = name;
            this.Url = url;
            this.ParentId = parentId;
            this.IconCss = iconCss;
            this.Status = Status.Active;
            this.SortOder = sortOder;
        }

        [Required]
        [StringLength(128)]
        public string Name { get; set; }

        [Required]
        [StringLength(250)]
        public string Url { get; set; }

        [StringLength(128)]
        public string ParentId { get; set; }

        [StringLength(128)]
        public string IconCss { get; set; }

        public Status Status { get ; set; }
        public int SortOder { get ; set; }
    }
}
