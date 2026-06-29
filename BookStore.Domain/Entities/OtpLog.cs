using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Domain.Entities
{
    public class OtpLog : BaseEntity
    {

        public int CustomerId { get; set; }

        public string Code { get; set; }


        public bool IsUsed { get; set; }

        public Customer Customer { get; set; }
    }
}
