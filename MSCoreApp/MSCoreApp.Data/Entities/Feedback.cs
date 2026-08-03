using MSCoreApp.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MSCoreApp.Data.Interfaces;
using WebCoreApp.Domain.Interfaces;
using WebCoreApp.Domain.Sharedkernel;

namespace MSCoreApp.Data.Entities
{
    [Table("Feedbacks")]
    public class Feedback : DomainEntity<int>, ISwitchable, IDateTracking
    {
        [StringLength(250)]
        [Required]
        public string Name { get; set; }
        [StringLength(250)]
        public string Email { get; set; }

        [StringLength(250)]
        public string Phone {  get; set; }

        [StringLength(550)]
        public string Message { get; set; }

        public DateTime DateCreated { get ; set ; }
        public DateTime DateModified { get ; set ; }
        public Status Status { get; set; }
    }
}
