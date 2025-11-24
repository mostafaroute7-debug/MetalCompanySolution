using MetalCompanyDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Data.Configurations
{
    public class SalesOrderLineConfigurations : IEntityTypeConfiguration<SalesOrderLine>
    {
        public void Configure(EntityTypeBuilder<SalesOrderLine> builder)
        {
            builder.Property(X => X.Quantity)
                   .HasPrecision(18, 3);
            builder.Property(X => X.UnitPrice)
                   .HasPrecision(18, 2);
            builder.Property(X => X.LineTotal)
                   .HasPrecision(18, 2);
        }
    }
}
