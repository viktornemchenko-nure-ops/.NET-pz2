using System.Collections.Generic;

namespace PlantCatalog.Models;

public class CareLevel
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public int DifficultyRating { get; set; }
    
    public ICollection<Plant> Plants { get; set; } = new List<Plant>();
}
