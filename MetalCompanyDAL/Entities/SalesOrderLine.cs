using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Entities
{
    public class SalesOrderLine :BaseEntity
    {

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }


        #region RelationShip

        #region SalesOrderLine - SalesOrder

        [ForeignKey(nameof(SalesOrder))]
        public int SalesOrderId { get; set; }
        public SalesOrder SalesOrder { get; set; } = default!;

        #endregion

        #region SalesOrderLine - Product
        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;

        #endregion

        #endregion

    }
}
