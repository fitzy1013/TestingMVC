using System.Collections.Immutable;
using WebApplication2.DBContext;
using WebApplication2.Dtos;
using WebApplication2.Interfaces;
using WebApplication2.Models;

namespace WebApplication2.Services
{
    public class BookService : IBookService
    {
        private readonly BookDbContext _context;

        public BookService(BookDbContext context)
        {
            _context = context;
        }

        public IEnumerable<GetBookResponseDto> GetAllBooks()
        {
            return _context.Books.Select(b => MapToResponseDto(b)).ToImmutableList();
        }

        public GetBookResponseDto? GetBookById(int id)
        {
            var book = _context.Books.Find(id);
            return book == null ? null : MapToResponseDto(book);
        }

        public GetBookResponseDto CreateBook(CreateBookRequestDto createBookDto)
        {
            var book = new Book
            {
                Title = createBookDto.Title,
                Author = createBookDto.Author,
                Price = createBookDto.Price,
                isAvailable = createBookDto.IsAvailable
            };

            _context.Books.Add(book);
            _context.SaveChanges();

            return MapToResponseDto(book);
        }

        public IEnumerable<GetBookResponseDto?> GetAvailableBooks()
        {
            var availableBooks = _context.Books.Where(b => b.isAvailable).ToList();
            return availableBooks.Select(b => MapToResponseDto(b)).ToImmutableList();
        }

        public IEnumerable<GetBookResponseDto?> SearchBooksByAuthor(string author)
        {
            var booksByAuthor = _context.Books.Where(b => b.Author.Contains(author)).ToList();
            return booksByAuthor.Select(b => MapToResponseDto(b)).ToImmutableList();
        }

        private static GetBookResponseDto MapToResponseDto(Book book)
        {
            return new GetBookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                isAvailable = book.isAvailable
            };
        }

    }
}
