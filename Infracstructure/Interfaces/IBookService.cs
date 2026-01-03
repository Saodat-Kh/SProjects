using Domain.Entities;

namespace Infracstructure.Interfaces;

public interface IBookService
{
    public bool CreateBook(Book book);
    public bool UpdateBook(Book book);
    public bool DeleteBook(int bookId);
    public Book GetBookById(int bookId);
    public List<Book> GetAllBooks();
    public List<Book>  SearchBooks(string search);
}