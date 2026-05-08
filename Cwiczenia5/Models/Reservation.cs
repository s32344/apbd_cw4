using System.ComponentModel.DataAnnotations;

namespace Cwiczenia5.Models;

public class Reservation : IValidatableObject
{
    public int Id { get; set; }
    
    [Required]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "Imię organizatora jest wymagane.")]
    public string OrganizerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Temat jest wymagany.")]
    public string Topic { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }

    [Required]
    public string Status { get; set; } = "planned";

    // Niestandardowa walidacja czasu
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult("Czas zakończenia musi być późniejszy niż czas rozpoczęcia.", [nameof(EndTime)]);
        }
    } 
}