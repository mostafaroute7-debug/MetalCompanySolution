using MetalCompanyDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Entities
{
    public class Product:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public Unit Unit { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal? CostPerUnit { get; set; }
        public decimal StockQuantity { get; set; }
        public decimal ReorderLevel { get; set; }
        public ProductType ProductType { get; set; }
        public decimal? LossPercentage { get; set; }

        #region RelationShip

        #region Product - Stock
        [ForeignKey(nameof(Stock))]
        public int StockId { get; set; }
        public Stock Stock { get; set; } = default!;

        #endregion

        #region Product - SalesOrderLine
        public ICollection<SalesOrderLine> SalesOrderLines { get; set; } = default!;
        #endregion

        #region Product - WorkOrder
        public ICollection<WorkOrder> WorkOrders { get; set; } = default!;
        #endregion

        #endregion
    }
}
