namespace TechInterview.Api.Models;

public class Book
{
    public int BookId { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }

    //Este modelo corresponde al de la db, esta bien creado?
    public DateTime? PublishedOn { get; set; }

    public int AuthorId { get; set; }
    public Author? Author { get; set; }
}