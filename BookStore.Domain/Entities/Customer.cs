using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Domain.Entities
{
    public class Customer : BaseEntity
    {

        public string FullName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Username { get; set; }

        public string PasswordHash { get; set; }


        public bool IsActive { get; set; }


        public ICollection<Order> Orders { get; set; }

        public ICollection<OtpLog> OtpLogs { get; set; }
    }
}
