using G_NET_42_EF_4.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_4.Models
{
    public class CustomerAccount
    {
        public int AccountId { get; set; }
        public virtual Account Account { get; set; }
        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; }
        public OwnershipType OwnershipType { get; set; }

        public DateTime OwnershipStartDate { get; set; }

        public AccountStatus AccountStatus { get; set; }

    }
}
