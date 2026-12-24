namespace Bibliotheque.Api.Data;

public class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public bool IsRead { get; set; }
    public int? Rating { get; set; }
    public int Copies { get; set; } = 1;
}