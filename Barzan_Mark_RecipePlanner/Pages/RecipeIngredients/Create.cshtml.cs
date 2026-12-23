using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Barzan_Mark_RecipePlanner.Data;
using Barzan_Mark_RecipePlanner.Models;
using Microsoft.EntityFrameworkCore;

namespace Barzan_Mark_RecipePlanner.Pages.RecipeIngredients
{
    public class CreateModel : PageModel
    {
        private readonly Barzan_Mark_RecipePlanner.Data.RecipePlannerContext _context;

        public CreateModel(Barzan_Mark_RecipePlanner.Data.RecipePlannerContext context)
        {
            _context = context;
        }

        public IActionResult OnGet(int? recipeId)
        {
            LoadDropdowns(recipeId);
            return Page();
        }

        [BindProperty] public RecipeIngredient RecipeIngredient { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (await _context.RecipeIngredient.AnyAsync(ri =>
                    ri.RecipeID == RecipeIngredient.RecipeID &&
                    ri.IngredientID == RecipeIngredient.IngredientID))
            {
                ModelState.AddModelError(string.Empty, "This recipe already contains this ingredient once!");
            }

            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return Page();
            }

            _context.RecipeIngredient.Add(RecipeIngredient);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void LoadDropdowns(int? selectedRecipeId = null)
        {
            ViewData["IngredientID"] = new SelectList(_context.Ingredient, "ID", "Name");
            ViewData["RecipeID"] = new SelectList(_context.Recipe, "ID", "Title", selectedRecipeId);
        }
    }
}