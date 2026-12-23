using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Barzan_Mark_RecipePlanner.Data;
using Barzan_Mark_RecipePlanner.Models;

namespace Barzan_Mark_RecipePlanner.Pages.Ingredients
{
    public class DeleteModel : PageModel
    {
        private readonly Barzan_Mark_RecipePlanner.Data.RecipePlannerContext _context;

        public DeleteModel(Barzan_Mark_RecipePlanner.Data.RecipePlannerContext context)
        {
            _context = context;
        }

        [BindProperty] public Ingredient Ingredient { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingredient = await _context.Ingredient.FirstOrDefaultAsync(m => m.ID == id);

            if (ingredient is not null)
            {
                Ingredient = ingredient;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingredient = await _context.Ingredient.FindAsync(id);
            if (ingredient != null)
            {
                if (await _context.RecipeIngredient.AnyAsync(ri => ri.IngredientID == ingredient.ID))
                {
                    Ingredient = ingredient;
                    ModelState.AddModelError(string.Empty,
                        "This ingredient is used in a recipe already and cannot be removed! ");
                    return Page();
                }

                Ingredient = ingredient;
                _context.Ingredient.Remove(Ingredient);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}