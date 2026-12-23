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
    public class DetailsModel : PageModel
    {
        private readonly Barzan_Mark_RecipePlanner.Data.RecipePlannerContext _context;

        public DetailsModel(Barzan_Mark_RecipePlanner.Data.RecipePlannerContext context)
        {
            _context = context;
        }

        public Cuisine Cuisine { get; set; } = default!;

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
    }
}
