using MetalCompanyDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Entities
{
    public class SalesOrder : BaseEntity
    {
        // Created At => OrderDate
        public string OrderNumber { get; set; } = default!;
        public DateTime? RequiredDeliveryDate { get; set; }
        public Status Status { get; set; }
        public decimal TotalAmount { get; set; }


        #region RelationShip

        #region SalesOrder - Customer
        [ForeignKey(nameof(Customer))]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = default!;

        #endregion

        #region SalesOrder - WorkOrder
        public ICollection<WorkOrder> WorkOrders { get; set; } = default!;
        #endregion

        #endregion

    }
}
