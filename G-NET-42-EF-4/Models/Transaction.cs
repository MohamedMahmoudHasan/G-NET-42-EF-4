using G_NET_42_EF_4.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_4.Models
{
    public class Transaction
    {
        public int TransactionNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public TransactionType TransactionType { get; set; }
        public string Note { get; set; }

        public int AccountNumber { get; set; }
        public virtual Account Account { get; set; }




    }
}
