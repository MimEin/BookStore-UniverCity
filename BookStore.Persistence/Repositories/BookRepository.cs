using BookStore.Application.Contracts.IRepositories;
using BookStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Persistence.Repositories
{
    public class BookRepository : IBookRepository
    {
        public List<Book> GetAll()
        {
            throw new NotImplementedException();
        }

        public Book? GetById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
