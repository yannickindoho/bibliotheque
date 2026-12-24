// Les DTO
using Bibliotheque.Api.Contracts;
// Book et LibraryDbContext
using Bibliotheque.Api.Data;
// Les outils des contrôleurs
using Microsoft.AspNetCore.Mvc;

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
        // Construit l'entité à partir de la demande
        var book = new Book
        {
            Title = request.Title,
            Author = request.Author,
            IsRead = request.IsRead,
            Rating = request.Rating
        };

        // Prépare l'ajout (rien n'est encore écrit)
        db.Books.Add(book);
        // Écrit en base ; SQLite attribue l'Id
        await db.SaveChangesAsync(cancellationToken);

        // Construit la réponse
        var response = new BookResponse(
            book.Id, book.Title, book.Author, book.IsRead, book.Rating);

        // 201 Created, avec l'adresse du nouveau livre
        return Created($"/books/{book.Id}", response);
    }
}