using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Barzan_Mark_RecipePlanner.Data;
using Barzan_Mark_RecipePlanner.Models;

namespace Barzan_Mark_RecipePlanner.Pages.RecipeIngredients
{
    public class EditModel : PageModel
    {
        private readonly Barzan_Mark_RecipePlanner.Data.RecipePlannerContext _context;

        public EditModel(Barzan_Mark_RecipePlanner.Data.RecipePlannerContext context)
        {
            _context = context;
        }

        [BindProperty] public RecipeIngredient RecipeIngredient { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipeingredient = await _context.RecipeIngredient.FirstOrDefaultAsync(m => m.ID == id);
            if (recipeingredient == null)
            {
                return NotFound();
            }

            RecipeIngredient = recipeingredient;
            LoadDropdown();

            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (await _context.RecipeIngredient.AnyAsync(ri =>
                    ri.ID != RecipeIngredient.ID &&
                    ri.RecipeID == RecipeIngredient.RecipeID &&
                    ri.IngredientID == RecipeIngredient.IngredientID))
            {
                ModelState.AddModelError(string.Empty, 
                    "This recipe already contains this ingredient once!");
            }

            if (!ModelState.IsValid)
            {
                LoadDropdown();
                return Page();
            }

            _context.Attach(RecipeIngredient).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecipeIngredientExists(RecipeIngredient.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool RecipeIngredientExists(int id)
        {
            return _context.RecipeIngredient.Any(e => e.ID == id);
        }

        private void LoadDropdown()
        {
            ViewData["IngredientID"] = new SelectList(_context.Ingredient, "ID", "Name");
            ViewData["RecipeID"] = new SelectList(_context.Recipe, "ID", "Title");
        }
    }
}