// Donne accès aux attributs de validation
using System.ComponentModel.DataAnnotations;

// Range la classe dans le dossier logique "Contracts"
namespace Bibliotheque.Api.Contracts;

// Ce que le client a le droit d'envoyer (pas d'Id)
public class CreateBookRequest : IValidatableObject
{
    // Obligatoire : refuse absent, vide ou seulement des espaces
    [Required]
    // 200 caractères maximum
    [StringLength(200)]
    public string Title { get; set; } = "";

    // Mêmes règles, avec 100 caractères maximum
    [Required]
    [StringLength(100)]
    public string Author { get; set; } = "";

    // Vaut false si le client ne l'envoie pas
    public bool IsRead { get; set; }

    // Entre 1 et 5 ; le "?" rend la note facultative
    [Range(1, 5)]
    public int? Rating { get; set; }

    // Méthode pour les règles qui croisent plusieurs champs
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        // S'il y a une note alors que le livre n'est pas lu
        if (Rating is not null && !IsRead)
        {
            // Signale une erreur
            yield return new ValidationResult(
                // Le message
                "Seul un livre lu peut être noté.",
                // Le champ concerné
                [nameof(Rating)]);
        }
    }
}