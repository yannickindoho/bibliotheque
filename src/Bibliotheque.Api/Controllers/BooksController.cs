// Les DTO
using Bibliotheque.Api.Contracts;
// Book et LibraryDbContext
using Bibliotheque.Api.Data;
// Les outils des contrôleurs
using Microsoft.AspNetCore.Mvc;
//Pour ToListAsync
using Microsoft.EntityFrameworkCore;
//Pour SqliteException
using Microsoft.Data.Sqlite;

namespace Bibliotheque.Api.Controllers;

// Active notamment la validation automatique (réponse 400)
[ApiController]
// Adresse de base : /books
[Route("books")]
// Le DbContext est fourni automatiquement (injection de dépendances)
public class BooksController(LibraryDbContext db) : ControllerBase
{
    // Cette méthode répond à POST /books
    [HttpPost]
    public async Task<ActionResult<BookResponse>> Create(
        // Le JSON reçu, déjà converti et validé
        CreateBookRequest request,
        // Permet d'abandonner si le client coupe la connexion
        CancellationToken cancellationToken)
    {
        var title = request.Title.Trim();
        var author = request.Author.Trim();

        if (await db.Books.AnyAsync(b => b.Title == title && b.Author == author))
        {
            return Problem(statusCode: 409, title: "Ce livre existe déjà.");
        }

        // Construit l'entité à partir de la demande
        var book = new Book
        {
            Title = title,
            Author = author,
            IsRead = request.IsRead,
            Rating = request.Rating
        };

        // Prépare l'ajout (rien n'est encore écrit)
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            return Problem(statusCode: 409, title: "Ce livre existe déjà.");
        }
        // Écrit en base ; SQLite attribue l'Id
        await db.SaveChangesAsync(cancellationToken);

        // Construit la réponse
        var response = new BookResponse(
            book.Id, book.Title, book.Author, book.IsRead, book.Rating, book.Copies);

        // 201 Created, avec l'adresse du nouveau livre
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookResponse>>> GetAll([FromQuery] bool? isRead, CancellationToken cancellationToken)
    {
        var query = db.Books.AsQueryable();

        if (isRead is not null)
        {
            query = query.Where(b => b.IsRead == isRead);
        }

        var books = await query
            .OrderBy(b => b.Title)
            .Select(b => new BookResponse(b.Id, b.Title, b.Author, b.IsRead, b.Rating, b.Copies))
            .ToListAsync(cancellationToken);

        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var book = await db.Books
            .Where(b => b.Id == id)
            .Select(b => new BookResponse(b.Id, b.Title, b.Author, b.IsRead, b.Rating, b.Copies))
            .SingleOrDefaultAsync(cancellationToken);

        if (book is null)
        {
            return NotFound();
        }

        return Ok(book);
    }
}