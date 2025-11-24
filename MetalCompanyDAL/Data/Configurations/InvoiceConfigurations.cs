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
    public class InvoiceConfigurations : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.Property(X => X.InvoiceNumber)
                  .HasColumnType("nvarchar")
                  .HasMaxLength(50);
            builder.Property(X => X.PaymentMethod)
                  .HasColumnType("nvarchar")
                  .HasMaxLength(50);
            builder.Property(X => X.CreatedAt)
                   .HasColumnName("IssueDate")
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(X => X.Total)
                   .HasPrecision(18, 2);
            builder.Property(X => X.PaidAmount)
                    .HasDefaultValue(0)
                    .HasPrecision(18, 2);
            builder.Property(X => X.PaidAmount)
                    .HasDefaultValue(0)
                    .HasPrecision(18, 2);
        }
    }
}
