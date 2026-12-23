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

namespace Barzan_Mark_RecipePlanner.Pages.Cuisines
{
    public class EditModel : PageModel
    {
        private readonly Barzan_Mark_RecipePlanner.Data.RecipePlannerContext _context;

        public EditModel(Barzan_Mark_RecipePlanner.Data.RecipePlannerContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Cuisine Cuisine { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cuisine =  await _context.Cuisine.FirstOrDefaultAsync(m => m.ID == id);
            if (cuisine == null)
            {
                return NotFound();
            }
            Cuisine = cuisine;
            LoadDropdown();
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid && await _context.Cuisine.AnyAsync(c =>
                    c.Name.ToLower() == Cuisine.Name.ToLower() && 
                    c.ID != Cuisine.ID))
            {
                ModelState.AddModelError(string.Empty, "This cuisine already exists.");
            }
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Cuisine).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CuisineExists(Cuisine.ID))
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

        private bool CuisineExists(int id)
        {
            return _context.Cuisine.Any(e => e.ID == id);
        }

        private void LoadDropdown()
        {
            ViewData["CuisineID"] = new SelectList(_context.Cuisine, "ID", "Name");
        }
    }
}
