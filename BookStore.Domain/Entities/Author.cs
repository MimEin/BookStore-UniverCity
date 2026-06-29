using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Domain.Entities
{
    public class Author : BaseEntity
    {
        public string FullName { get; set; }
        public int BirthYear { get; set; }
        public string Country { get; set; }

        public ICollection<Book> Books { get; set; }

    }
}
