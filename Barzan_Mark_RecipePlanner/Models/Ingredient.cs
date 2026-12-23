using System.ComponentModel.DataAnnotations;

namespace Barzan_Mark_RecipePlanner.Models;

public class Ingredient
{
    
    public int ID { get; set; }

    [Required, StringLength(80)]
    [Display(Name = "Ingredient")]
    public string Name { get; set; } = string.Empty;
    
    public ICollection<RecipeIngredient>? RecipeIngredients { get; set; }

}