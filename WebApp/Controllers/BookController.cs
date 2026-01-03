using Domain.Entities;
using Infracstructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace WebApp.Controllers;
[ApiController]
[Route("api/controller")]
public class BookController(IBookService service) : ControllerBase
{
    [HttpPost]
    public IActionResult CreateBook(Book book)
    {
        var res = service.CreateBook(book);
        return Ok(res);
    }

    [HttpPut]
    public IActionResult UpdateBook(Book book)
    {
        var res = service.UpdateBook(book);
        return Ok(res);
    }

    [HttpDelete]
    public IActionResult DeleteBook(int id)
    {
        var res = service.DeleteBook(id);
        return Ok();
    }

    [HttpGet("id")]
    public IActionResult GetBookById(int id)
    {
        var re = service.GetBookById( id);
        return Ok(re);
    }
    

    [HttpGet]
    public IActionResult GetAllBooks()
    {
        var re = service.GetAllBooks();
        return Ok(re);
    }

    [HttpGet("search")]
    public IActionResult SearchBooks(string search)
    {
        var res = service.SearchBooks(search);
        return Ok();
    }
}