using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Barzan_Mark_RecipePlanner.Models;

namespace Barzan_Mark_RecipePlanner.Data
{
    public class RecipePlannerContext : DbContext
    {
        public RecipePlannerContext (DbContextOptions<RecipePlannerContext> options)
            : base(options)
        {
        }

        public DbSet<Barzan_Mark_RecipePlanner.Models.Cuisine> Cuisine { get; set; } = default!;
        public DbSet<Barzan_Mark_RecipePlanner.Models.Ingredient> Ingredient { get; set; } = default!;
        public DbSet<Barzan_Mark_RecipePlanner.Models.Recipe> Recipe { get; set; } = default!;
        public DbSet<Barzan_Mark_RecipePlanner.Models.RecipeIngredient> RecipeIngredient { get; set; } = default!;
    }
}
