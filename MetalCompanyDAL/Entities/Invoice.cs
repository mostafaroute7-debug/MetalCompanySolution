using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Entities
{
    public class Invoice :BaseEntity
    {
        // Created At = IssueDate
        public string InvoiceNumber { get; set; } = default!;
        public DateTime DueDate { get; set; }
        public decimal Total { get; set; }
        public decimal PaidAmount { get; set; }
        public string PaymentMethod { get; set; } = default!;

        #region RelationShip

        #region Invoice - SalesOrder
        [ForeignKey(nameof(SalesOrder))]
        public int SalesOrderId { get; set; }
        public SalesOrder SalesOrder { get; set; } = default!;

        #endregion



        #endregion
    }
}
