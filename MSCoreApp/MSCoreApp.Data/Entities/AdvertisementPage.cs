using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebCoreApp.Domain.Sharedkernel;

namespace MSCoreApp.Data.Entities
{
    [Table("AdvertisementPage")]
    public class AdvertisementPage : DomainEntity<string>
    {
        public string Name { get; set; }
        public virtual ICollection<AdvertisementPosition> AdvertisementPositions { get; set; }
    }
}
