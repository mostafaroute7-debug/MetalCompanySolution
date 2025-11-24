using MetalCompanyDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Entities
{
    public class Customer: BaseEntity
    {
        public CustomerType Type { get; set; }
        public string Name { get; set; } = default!;
        public string? TaxNumber { get; set; }
        public string Address { get; set; } = default!;
        public string MainPhone { get; set; } = default!;
        public string BackupPhone { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? Notes { get; set; }

        #region RelationShip

        #region SalesOrder - Customer
        public ICollection<SalesOrder> SalesOrders { get; set; } = default!;
        #endregion

        #region Customer - WorkOrder
        public ICollection<WorkOrder> WorkOrders { get; set; } = default!;
        #endregion
        #endregion
    }
}
