using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Barzan_Mark_RecipePlanner.Data;
using Barzan_Mark_RecipePlanner.Models;

namespace Barzan_Mark_RecipePlanner.Pages.Cuisines
{
    public class DeleteModel : PageModel
    {
        private readonly Barzan_Mark_RecipePlanner.Data.RecipePlannerContext _context;

        public DeleteModel(Barzan_Mark_RecipePlanner.Data.RecipePlannerContext context)
        {
            _context = context;
        }

        [BindProperty] public Cuisine Cuisine { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cuisine = await _context.Cuisine.FirstOrDefaultAsync(m => m.ID == id);

            if (cuisine is not null)
            {
                Cuisine = cuisine;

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

            var cuisine = await _context.Cuisine.FindAsync(id);
            if (cuisine != null)
            {
                if (await _context.Recipe.AnyAsync(r => r.CuisineID == cuisine.ID))
                {
                    Cuisine = cuisine;
                    ModelState.AddModelError(string.Empty,
                        "This cuisine is used by a recipe already and cannot be removed!");
                    return Page();
                }

                Cuisine = cuisine;
                _context.Cuisine.Remove(Cuisine);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}