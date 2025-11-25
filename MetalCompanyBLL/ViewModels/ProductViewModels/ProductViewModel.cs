using MetalCompanyDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyBLL.ViewModels.ProductViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public string Unit { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal? CostPerUnit { get; set; }
        public decimal StockQuantity { get; set; }
        public decimal ReorderLevel { get; set; }
        public decimal? LossPercentage { get; set; }
    }
}
