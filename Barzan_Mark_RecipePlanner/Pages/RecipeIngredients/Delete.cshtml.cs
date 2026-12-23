using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Barzan_Mark_RecipePlanner.Data;
using Barzan_Mark_RecipePlanner.Models;

namespace Barzan_Mark_RecipePlanner.Pages.RecipeIngredients
{
    public class DeleteModel : PageModel
    {
        private readonly Barzan_Mark_RecipePlanner.Data.RecipePlannerContext _context;

        public DeleteModel(Barzan_Mark_RecipePlanner.Data.RecipePlannerContext context)
        {
            _context = context;
        }

        [BindProperty]
        public RecipeIngredient RecipeIngredient { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipeingredient = await _context.RecipeIngredient.FirstOrDefaultAsync(m => m.ID == id);

            if (recipeingredient is not null)
            {
                RecipeIngredient = recipeingredient;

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

            var recipeingredient = await _context.RecipeIngredient.FindAsync(id);
            if (recipeingredient != null)
            {
                RecipeIngredient = recipeingredient;
                _context.RecipeIngredient.Remove(RecipeIngredient);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
