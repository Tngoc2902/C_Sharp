using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebCoreApp.Domain.Sharedkernel;

namespace MSCoreApp.Data.Entities
{
    [Table("BillDetails")]
    public class BillDetails : DomainEntity<int>
    {
        public BillDetails() { }
        public BillDetails(int id,int billId, int productId, int quantityId, decimal price,int colorId,int sizeId)
        {
            Id = id;
            BillId = billId;
            ProductId = productId;
            QuantityId = quantityId;
            Price = price;
            ColorId = colorId;
            SizeId = sizeId;
        }
        public BillDetails( int billId, int productId, int quantityId, decimal price, int colorId, int sizeId)
        {
            BillId = billId;
            ProductId = productId;
            QuantityId = quantityId;
            Price = price;
            ColorId = colorId;
            SizeId = sizeId;
        }
        public int BillId { get; set; }
        public int ProductId { get; set; }
        public int QuantityId { get; set; }
        public decimal Price { get; set; }
        public int ColorId { get; set; }
        public int SizeId { get; set; }

        [ForeignKey("BillId")]
        public virtual Bill Bill { get; set; }
    }
}
