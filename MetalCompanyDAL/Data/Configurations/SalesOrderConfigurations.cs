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
    public class SalesOrderConfigurations : IEntityTypeConfiguration<SalesOrder>
    {
        public void Configure(EntityTypeBuilder<SalesOrder> builder)
        {
            builder.HasIndex(x => x.OrderNumber).IsUnique();

            builder.Property(X => X.CreatedAt)
                   .HasColumnName("OrderDate")
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(X => X.TotalAmount)
                    .HasDefaultValue(0)
                    .HasPrecision(18, 2);
        }
    }
}
