using MetalCompanyDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Entities
{
    public class WorkOrder :BaseEntity
    {
        // Start Date => Created At

        public string WorkOrderNumber { get; set; } = default!;
        public bool CustomerProvidedMaterial { get; set; }
        public string Instructions { get; set; } =default!;
        public decimal Quantity { get; set; }
        public StatusWorkOrder StatusWorkOrder { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ActualEndDate { get; set; }
        public decimal Cost { get; set; }
        public WorkOrderType WorkOrderType { get; set; }
        #region RelationShips

        #region WorkOrder - SalesOrder
        [ForeignKey(nameof(SalesOrder))]
        public int SalesOrderId { get; set; }
        public SalesOrder SalesOrder { get; set; } = default!;


        #endregion

        #region WorkOrder - Customer
        [ForeignKey(nameof(Customer))]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = default!;

        #endregion

        #region WorkOrder - Product
        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }
        public Product Product { get; set; }= default!;

        #endregion

        #endregion

    }
}
