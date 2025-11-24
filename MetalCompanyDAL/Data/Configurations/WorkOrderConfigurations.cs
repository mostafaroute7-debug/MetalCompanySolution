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
    internal class WorkOrderConfigurations : IEntityTypeConfiguration<WorkOrder>
    {
        public void Configure(EntityTypeBuilder<WorkOrder> builder)
        {
            builder.Property(X => X.WorkOrderNumber)
                   .HasColumnType("nvarchar")
                   .HasMaxLength(50);
            builder.HasIndex(x => x.WorkOrderNumber).IsUnique();
            builder.Property(X => X.Quantity)
                   .HasPrecision(18, 3);
            builder.Property(X => X.Cost)
                   .HasPrecision(18, 2);
            builder.HasOne(X=>X.SalesOrder)
                .WithMany()
                .HasForeignKey(X=>X.SalesOrderId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
