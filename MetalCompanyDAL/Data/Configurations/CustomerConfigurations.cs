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
    internal class CustomerConfigurations : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.Property(X => X.Name)
                    .HasColumnType("nvarchar")
                    .HasMaxLength(200);
            builder.Property(X => X.TaxNumber)
                    .HasColumnType("nvarchar")
                    .HasMaxLength(100);
            builder.Property(X => X.TaxNumber)
                    .HasColumnType("nvarchar")
                    .HasMaxLength(300);
            builder.Property(X => X.MainPhone)
                    .HasColumnType("nvarchar")
                    .HasMaxLength(11);
            builder.Property(X => X.BackupPhone)
                    .HasColumnType("nvarchar")
                    .HasMaxLength(11);
            builder.Property(X => X.Email)
               .HasColumnType("varchar")
               .HasMaxLength(100);
            builder.Property(X => X.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.MainPhone).IsUnique();
            builder.HasIndex(x => x.BackupPhone).IsUnique();


            builder.ToTable(t =>
            {
                t.HasCheckConstraint("GymUser_EmailCheck", "Email LIKE '_%@_%._%'");
            });


        }
    }
}
