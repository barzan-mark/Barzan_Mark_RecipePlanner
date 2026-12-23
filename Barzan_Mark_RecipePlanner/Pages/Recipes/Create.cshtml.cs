using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Barzan_Mark_RecipePlanner.Data;
using Barzan_Mark_RecipePlanner.Models;

namespace Barzan_Mark_RecipePlanner.Pages.Recipes
{
    public class CreateModel : PageModel
    {
        private readonly Barzan_Mark_RecipePlanner.Data.RecipePlannerContext _context;

        public CreateModel(Barzan_Mark_RecipePlanner.Data.RecipePlannerContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["CuisineID"] = new SelectList(_context.Cuisine, "ID", "Name");
            return Page();
        }

        [BindProperty]
        public Recipe Recipe { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Recipe.Add(Recipe);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
