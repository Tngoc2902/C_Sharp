using MSCoreApp.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    [Table("Bills")]
    public class Bill : DomainEntity<int>, ISwitchable, IDateTracking
    {

        public Bill() { }
        public Bill(string customerName, string customerAddress, string customerMobile,string customerMessage,
            BillStatus billStatus, PaymentMethod paymentMethod, Status status,string customerId) 
        {
            CustomerName = customerName;
            CustomerAddress = customerAddress;
            CustomerMobile = customerMobile;
            CustomerMessage = customerMessage;
            BillStatus = billStatus;
            PaymentMethod = paymentMethod;
            Status = status;
            CustomerId = customerId;
        }

        public Bill(int id,string customerName, string customerAddress, string customerMobile, string customerMessage,
            BillStatus billStatus, PaymentMethod paymentMethod, Status status, string customerId)
        {
            Id = id;
            CustomerName = customerName;
            CustomerAddress = customerAddress;
            CustomerMobile = customerMobile;
            CustomerMessage = customerMessage;
            BillStatus = billStatus;
            PaymentMethod = paymentMethod;
            Status = status;
            CustomerId = customerId;
        }

        [Required]
        [MaxLength(255)]
        public string CustomerName { get; set; }
        [Required] [MaxLength(255)]
        public string CustomerAddress { get; set; }
        [Required] [MaxLength(255)]
        public string CustomerMobile { get; set; }
        [Required] [MaxLength(255)]
        public string CustomerMessage { get; set; }
        [Required] [MaxLength(255)]

        public PaymentMethod PaymentMethod { get; set; }
        public BillStatus BillStatus { get; set; }
        [DefaultValue(Status.Active)]
        public Status Status { get ; set ; } = Status.Active;
        public DateTime DateCreated { get; set ; }
        public DateTime DateModified { get; set; }

        [StringLength(450)]
        public string CustomerId { get; set; }

        public virtual AppUser User { get; set; }

        public virtual ICollection<BillDetails> BillDetails { get; set; }
    }

}
