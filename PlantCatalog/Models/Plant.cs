using System;

namespace PlantCatalog.Models;

public class Plant
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string? ScientificName { get; set; }
    
    public string? Description { get; set; }
    
    public decimal Price { get; set; }
    
    public bool IsAvailable { get; set; } = true;
    
    public DateTime DateAdded { get; set; } = DateTime.Now;
    
    
    public int CategoryId { get; set; }
    
    public PlantCategory? Category { get; set; }
    
    public int CareLevelId { get; set; }
    
    public CareLevel? CareLevel { get; set; }
}
