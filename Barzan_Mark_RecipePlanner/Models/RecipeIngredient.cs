using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Barzan_Mark_RecipePlanner.Models;

public class RecipeIngredient
{
    
    public int ID { get; set; }
    
    [Display(Name = "Recipe")]
    public int RecipeID { get; set; }
    public Recipe? Recipe { get; set; }
    
    [Display(Name = "Ingredient")]
    public int IngredientID { get; set; }
    public Ingredient? Ingredient { get; set; }
    
    [Range(0.01, 10000)]
    [Column(TypeName = "decimal(8,2)")]
    [DisplayFormat(DataFormatString = "{0:0.##}")]
    public decimal Quantity { get; set; }

    [Required, StringLength(20)] 
    public string Unit { get; set; } = string.Empty;

}