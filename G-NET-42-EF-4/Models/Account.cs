using G_NET_42_EF_4.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_4.Models
{
    public class Account
    {
        public int AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime OpeningDate { get; set; }
        public AccountType AccountType { get; set; }
        public int BranchCode { get; set; }
        public virtual Branch Branch { get; set; }
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public virtual ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
    }
}
