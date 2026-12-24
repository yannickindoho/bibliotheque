// Même dossier logique
namespace Bibliotheque.Api.Contracts;

// Un "record" : une classe courte faite pour transporter des données
public record BookResponse(int Id, string Title, string Author, bool IsRead, int? Rating, int Copies);