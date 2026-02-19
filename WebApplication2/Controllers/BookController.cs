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

        [HttpGet("debug/count")]
        public ActionResult<object> GetDatabaseStats()
        {
            var stats = new
            {
                TotalBooks = _bookService.GetAllBooks().Count(),
                AvailableBooks = _bookService.GetAvailableBooks().Count(),
                Books = _bookService.GetAllBooks().Select(b => new { b.Id, b.Title, b.Author })
            };

            return Ok(stats);
        }

        [HttpPost("seed")]
        public IActionResult SeedSampleData()
        {
            var sampleBooks = new List<CreateBookRequestDto>
    {
        new CreateBookRequestDto { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Price = 12.99m, IsAvailable = true },
        new CreateBookRequestDto { Title = "To Kill a Mockingbird", Author = "Harper Lee", Price = 14.99m, IsAvailable = true },
        new CreateBookRequestDto { Title = "1984", Author = "George Orwell", Price = 11.99m, IsAvailable = false }
    };

            foreach (var bookDto in sampleBooks)
            {
                _bookService.CreateBook(bookDto);
            }

            return Ok($"Seeded {sampleBooks.Count} books");
        }
    }
}