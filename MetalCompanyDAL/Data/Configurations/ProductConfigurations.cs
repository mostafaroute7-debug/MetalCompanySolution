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
    public class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(X => X.Name)
                   .HasColumnType("nvarchar")
                   .HasMaxLength(200);

            builder.Property(X => X.PricePerUnit)
                .HasPrecision(18, 2);

            builder.Property(X => X.CostPerUnit)
                .HasPrecision(18, 2);

            builder.Property(X => X.StockQuantity)
                    .HasDefaultValue(0)
                    .HasPrecision(18, 3);

            builder.Property(X => X.ReorderLevel)
                   .HasDefaultValue(0)
                   .HasPrecision(18, 3);
            builder.Property(X => X.CreatedAt)
                  .HasDefaultValueSql("GETDATE()");


        }
    }
}
