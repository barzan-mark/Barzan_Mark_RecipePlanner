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

namespace Barzan_Mark_RecipePlanner.Pages.Cuisines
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
            LoadDropdown();
            return Page();
        }

        [BindProperty]
        public Cuisine Cuisine { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid && await _context.Cuisine.AnyAsync(c =>
                    c.Name.ToLower() == Cuisine.Name.ToLower()))
            {
                ModelState.AddModelError(string.Empty, "This cuisine already exists.");
            }
            if (!ModelState.IsValid)
            {
                LoadDropdown();
                return Page();
            }

            _context.Cuisine.Add(Cuisine);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void LoadDropdown()
        {
            ViewData["CuisineID"] = new SelectList(_context.Cuisine, "ID", "Name");
        }
    }
}
