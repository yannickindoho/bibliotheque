using System.ComponentModel.DataAnnotations;

namespace Bibliotheque.Api.Configuration;

public class DatabaseOptions
{
    [Required]
    public string Bibliotheque { get; set; } = "";
}