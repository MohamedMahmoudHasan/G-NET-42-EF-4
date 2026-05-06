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

            builder.HasData(
                new Manager
                {
                    ManagerId = 1,
                    FullName = "Ahmed Ali",
                    Email = "ahmed.ali@bank.com",
                    PhoneNumber = "01012345678",
                    HireDate = new DateTime(2020, 1, 1),
                    BranchCode = 1
                },
                new Manager
                {
                    ManagerId = 2,
                    FullName = "Samy Mohamed",
                    Email = "samy.m@bank.com",
                    PhoneNumber = "01187654321",
                    HireDate = new DateTime(2021, 5, 15),
                    BranchCode = 2
                }
            );
        }
    }
}
