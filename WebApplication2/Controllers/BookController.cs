using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Dtos;
using WebApplication2.Interfaces;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase  // Use ControllerBase, not Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService service)
        {
            _bookService = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<GetBookResponseDto>> GetAllBooks()
        {
            var books = _bookService.GetAllBooks();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public ActionResult<GetBookResponseDto> GetBookById(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpGet("available")]
        public ActionResult<IEnumerable<GetBookResponseDto>> GetAvailableBooks()
        {
            var availableBooks = _bookService.GetAvailableBooks();
            return Ok(availableBooks);
        }

        [HttpGet("searchAuthor")]

        public ActionResult<IEnumerable<GetBookResponseDto>> SearchBooksByAuthor(string author)
        {
            var booksByAuthor = _bookService.SearchBooksByAuthor(author);
            return Ok(booksByAuthor);
        }

        [HttpPost]
        public ActionResult<GetBookResponseDto> CreateBook(CreateBookRequestDto createBookDto)
        {
            var createdBook = _bookService.CreateBook(createBookDto);
            return createdBook;
        }
    }
}