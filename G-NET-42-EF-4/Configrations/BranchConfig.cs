using G_NET_42_EF_4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_4.Configrations
{
    public class BranchConfig : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(b => b.Code);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Address).IsRequired().HasMaxLength(200);

            builder.HasMany(b => b.Accounts).WithOne(a => a.Branch).HasForeignKey(a => a.BranchCode);

            builder.HasData(
                new Branch
                {
                    Code = 1,
                    Name = "Cairo Main Branch",
                    Address = "123 Nile St, Cairo",
                    PhoneNumber = "02-22334455",
                },
                new Branch
                {
                    Code = 2,
                    Name = "Alexandria Branch",
                    Address = "456 Corniche, Alex",
                    PhoneNumber = "03-33445566",
                }
            );
        }
    }
}
