using WebApplication2.Dtos;

namespace WebApplication2.Interfaces;

public interface IBookService
{
    IEnumerable<GetBookResponseDto> GetAllBooks();
    GetBookResponseDto? GetBookById(int id);
    IEnumerable<GetBookResponseDto?> GetAvailableBooks();
    IEnumerable<GetBookResponseDto?> SearchBooksByAuthor(string author);
   GetBookResponseDto CreateBook(CreateBookRequestDto createBookDto);
    // Task<BookResponseDto?> UpdateBookAsync(int id, UpdateBookRequestDto updateBookDto);
    // Task<bool> DeleteBookAsync(int id);
    // Task<bool> BookExistsAsync(int id);
}
