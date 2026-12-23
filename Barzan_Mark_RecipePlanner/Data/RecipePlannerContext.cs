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
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cannot delete Cuisine that has Recipes
            modelBuilder.Entity<Barzan_Mark_RecipePlanner.Models.Recipe>()
                .HasOne(r => r.Cuisine)
                .WithMany(c => c.Recipes)
                .HasForeignKey(r => r.CuisineID)
                .OnDelete(DeleteBehavior.Restrict);

            // Cannot delete Ingredients used by Recipes
            modelBuilder.Entity<Barzan_Mark_RecipePlanner.Models.RecipeIngredient>()
                .HasOne(ri => ri.Ingredient)
                .WithMany(i => i.RecipeIngredients)
                .HasForeignKey(ri => ri.IngredientID)
                .OnDelete(DeleteBehavior.Restrict);

            // Cannot have more than one appearance of an Ingredient in a single Recipe
            modelBuilder.Entity<Barzan_Mark_RecipePlanner.Models.RecipeIngredient>()
                .HasIndex(ri => new { ri.RecipeID, ri.IngredientID })
                .IsUnique();
        }
    }
}
