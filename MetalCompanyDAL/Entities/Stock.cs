using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Entities
{
    public class Stock :BaseEntity
    {
        public decimal QuantityAvailable { get; set; }
        public string Location { get; set; } = default!;
        #region RelationShip

        #region Stock - Product
        public ICollection<Product> Products { get; set; } = default!;

        #endregion

        #endregion
    }
}
