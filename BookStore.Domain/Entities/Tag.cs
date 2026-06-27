using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Domain.Entities
{
    public class Tag :BaseEntiry
    {
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }


    }
}
