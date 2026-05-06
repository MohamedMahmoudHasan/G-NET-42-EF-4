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
    public class CustomerAccountConfig : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            builder.HasKey(b => new { b.AccountId, b.CustomerId });

            builder.HasOne(ca => ca.Customer)
                        .WithMany(c => c.CustomerAccounts)
                        .HasForeignKey(ca => ca.CustomerId);
            builder.HasOne(ca => ca.Account)
                        .WithMany(a => a.CustomerAccounts)
                        .HasForeignKey(ca => ca.AccountId);
        }
    }
}
