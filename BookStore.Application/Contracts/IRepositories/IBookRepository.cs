using BookStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Application.Contracts.IRepositories
{
    public interface IBookRepository
    {
        Book? GetById(int id);

        List<Book> GetAll();
    }
}
