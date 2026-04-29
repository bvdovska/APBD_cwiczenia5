using System.ComponentModel.DataAnnotations;
namespace cwiczenia4.DTOs;

public class CreateReservationDto : IValidatableObject
{
    [Required] public int RoomId { get; set; }
    [Required] public string OrganizerName { get; set; } = string.Empty;
    [Required] public string Topic { get; set; } = string.Empty;
    [Required] public DateOnly Date { get; set; }
    [Required] public TimeSpan StartTime { get; set; }
    [Required] public TimeSpan EndTime { get; set; }
    public string Status { get; set; } = "planned";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult("EndTime must be later than StartTime.", new[] { nameof(EndTime) });
        }
    }
}