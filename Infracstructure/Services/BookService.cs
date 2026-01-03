using Domain.Entities;
using Infracstructure.Interfaces;
using Npgsql;

namespace Infracstructure.Services;

public class BookService : IBookService
{
    private  const string a =
        "Server=localhost;Port=5432;Database=MyBook_db;UserName=postgres;Password=12345;";
    #region CreateBook
    public bool CreateBook(Book book)
    {
        NpgsqlConnection connection = new NpgsqlConnection(a);
        connection.Open();
        const string query = @"insert into books(id,title,description,published_year,page_count)
                values (@bookId,@title,@description,@published_Year,@page_Count)";
        var command = new NpgsqlCommand(query, connection);
        command.Parameters.AddWithValue("@bookId", book.Id);
        command.Parameters.AddWithValue("@title", book.Title);
        command.Parameters.AddWithValue("@description", book.Description);
        command.Parameters.AddWithValue("@published_Year", book.Published_Year);
        command.Parameters.AddWithValue("@page_Count", book.Page_Count);
        var res = command.ExecuteNonQuery();
        connection.Close();
        if (res > 0)
        {
            return true;
        }
        else
        {
         return false;  
        }
    }
    #endregion
    
    #region UpdateBook
    public bool UpdateBook(Book book)
    {
        NpgsqlConnection connection = new NpgsqlConnection(a);
        connection.Open();
        const string query = @"update books set title = @title,description = @description,published_year = @published_year,page_Count = @page_Count ,where id = id";
        var command = new NpgsqlCommand(query, connection);
        command.Parameters.AddWithValue("@title", book.Title);
        command.Parameters.AddWithValue("@description", book.Description);
        command.Parameters.AddWithValue("@published_Year", book.Published_Year);
        command.Parameters.AddWithValue("@page_Count", book.Page_Count);
        var res = command.ExecuteNonQuery();
        connection.Close();
        if (res > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    #endregion
    
    #region DeleteBook
    public bool DeleteBook(int bookId)
    {
        NpgsqlConnection connection = new NpgsqlConnection(a);
        connection.Open();
        const string query = @"delete from books where id = @id";
        var command = new NpgsqlCommand(query, connection);
        command.Parameters.AddWithValue("@id", bookId);
        var res = command.ExecuteNonQuery();
        connection.Close();
        if (res > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    #endregion
     
    #region GetBookById
    public Book GetBookById(int bookId)
    {
        var connection = new NpgsqlConnection(a);
        connection.Open();
        const string query = @"select * from books where id = @id";
        var command = new NpgsqlCommand(query, connection);
        command.Parameters.AddWithValue("@id", bookId);
        var reader = command.ExecuteReader();
        Book book = new Book();
        if (reader.Read())
        {
            new Book()
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Description = reader.GetString(reader.GetOrdinal("description")),
                Page_Count = reader.GetInt32(reader.GetOrdinal("page_Count")),
                Published_Year = reader.GetInt32(reader.GetOrdinal("published_Year")),
                Title = reader.GetString(reader.GetOrdinal("title"))
            };
        }

        return book;
    }
    #endregion
    
    #region GetAllBooks   
    public List<Book> GetAllBooks()
    {
        var connection = new NpgsqlConnection(a);
        connection.Open();
        const string query = @"select * from books";
        var command = new NpgsqlCommand(query, connection);
        var reader = command.ExecuteReader();
        var books = new List<Book>();
        while (reader.Read())
        {
            var book = new Book()
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Description = reader.GetString(reader.GetOrdinal("description")),
                Page_Count = reader.GetInt32(reader.GetOrdinal("page_Count")),
                Published_Year = reader.GetInt32(reader.GetOrdinal("published_Year")),
                Title = reader.GetString(reader.GetOrdinal("title"))
            };
                books.Add(book);
        }

        return books;
    }
    #endregion
    
    #region SearchBooks
    public List<Book> SearchBooks(string search)
    {
        var connection = new NpgsqlConnection(a);
        connection.Open();
        const string query =
            @"SELECT * FROM books WHERE title LIKE '%' || @title || '%'";
        var command = new NpgsqlCommand(query, connection);
        command.Parameters.AddWithValue("title", search);
        var res = command.ExecuteReader();
        List<Book> books = new List<Book>();
        while (res.Read())
        {
            var book = new Book()
            {
                Id = res.GetInt32(res.GetOrdinal("id")),
                Title = res.GetString(res.GetOrdinal("title")),
                Description = res.GetString(res.GetOrdinal("description")),
                Published_Year = res.GetInt32(res.GetOrdinal("published_year")),
                Page_Count = res.GetInt32(res.GetOrdinal("page_count"))
            };
            books.Add(book);
        }
        res.Close();
        return books;
    }
    }
    #endregion
