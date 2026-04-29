using System.ComponentModel.DataAnnotations;

namespace cwiczenia4.DTOs;

public class CreateRoomDto
{
    [Required] [StringLength(100)] public string Name { get; set; } = string.Empty;
    [Required] public string BuildingCode { get; set; } = string.Empty;
    public int Floor { get; set; }
    [Range(1, 1000)] public int Capacity { get; set; }
    public bool HasProjector { get; set; }
    public bool IsActive { get; set; } = true;
}