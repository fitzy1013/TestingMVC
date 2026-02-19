namespace WebApplication2.Dtos
{
    public class GetBookResponseDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public decimal Price { get; set; }
        public bool isAvailable { get; set; }
    }
}
