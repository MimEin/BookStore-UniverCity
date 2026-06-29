using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Domain.Entities
{
    public class Book : BaseEntity
    {

        public string Title { get; set; }

        public decimal Price { get; set; }

        public int PublishYear { get; set; }


        public int Stock { get; set; }

        public int AuthorId { get; set; }

        public int CategoryId { get; set; }

        public int PublisherId { get; set; }



        //navigation property
        public Author Author { get; set; }

        public Category Category { get; set; }

        public Publisher Publisher { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }

        public ICollection<Tag> Tags { get; set; }


    }
}
