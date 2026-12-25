// Donne accès aux attributs de validation
using System.ComponentModel.DataAnnotations;
// Ajoute en haut du fichier : donne accès à [JsonRequired]
using System.Text.Json.Serialization;

// Même dossier logique que les autres DTO
namespace Bibliotheque.Api.Contracts;

// Ce que le client peut modifier ; IValidatableObject permet une règle sur plusieurs champs
public class UpdateBookRequest : IValidatableObject
{
    // Titre obligatoire
    [Required]
    // 200 caractères maximum
    [StringLength(200)]
    public string Title { get; set; } = "";

    // Auteur obligatoire
    [Required]
    // 100 caractères maximum
    [StringLength(100)]
    public string Author { get; set; } = "";

    // isRead doit être envoyé ; un bool n'accepte que true ou false
    [JsonRequired]
    public bool IsRead { get; set; }

    // rating doit être envoyé, mais peut valoir null (pas de note)
    [JsonRequired]
    // Note facultative, de 1 à 5
    [Range(1, 5)]
    public int? Rating { get; set; }

    // Appelée par ASP.NET Core pendant la validation
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        // Une note sur un livre non lu est interdite
        if (Rating is not null && !IsRead)
        {
            // yield return ajoute une erreur à la liste renvoyée
            yield return new ValidationResult("Seul un livre lu peut être noté.", [nameof(Rating)]);
        }
    }
}