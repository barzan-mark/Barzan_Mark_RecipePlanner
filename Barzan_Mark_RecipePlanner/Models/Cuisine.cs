using System.ComponentModel.DataAnnotations;

namespace Barzan_Mark_RecipePlanner.Models;

public class Cuisine
{
    
    public int ID { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "Cuisine")]
    public string Name { get; set; } = string.Empty;
    
    public ICollection<Recipe>? Recipes { get; set; }
    
}