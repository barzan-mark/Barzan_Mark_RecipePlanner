using System.ComponentModel.DataAnnotations;

namespace Barzan_Mark_RecipePlanner.Models;

public class Recipe
{
    
    public int ID { get; set; }

    [Required, StringLength(100)] 
    public string Title { get; set; } = string.Empty;
    
    [Required, StringLength(4000)]
    public string Instructions { get; set; } = string.Empty;
    
    [Range(1, 1440)]
    [Display(Name = "Preparation time (minutes)")]
    public int PreparationTime { get; set; }
    
    [Range(1, 100)]
    public int Servings { get; set; }
    
    [Display(Name = "Cuisine")]
    public int CuisineID { get; set; }
    public Cuisine? Cuisine { get; set; }
    
    public ICollection<RecipeIngredient>? RecipeIngredients { get; set; }

}