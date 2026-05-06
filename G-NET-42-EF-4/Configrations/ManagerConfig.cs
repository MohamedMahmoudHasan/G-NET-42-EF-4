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
    public class ManagerConfig : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.ToTable("Branches").HasKey(b => b.BranchCode);

            builder.HasOne(m => m.Branch)
                   .WithOne(c => c.Manager)
                   .HasForeignKey<Manager>(m => m.BranchCode);
        }
    }
}
