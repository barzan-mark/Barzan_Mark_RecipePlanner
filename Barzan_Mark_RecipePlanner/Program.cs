using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Barzan_Mark_RecipePlanner.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<RecipePlannerContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RecipePlannerContext") ?? throw new InvalidOperationException("Connection string 'RecipePlannerContext' not found.")));

var app = builder.Build();

// Added this line to force formatting (ex. "3.00" instead of "3,00")
app.UseRequestLocalization("en-US");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.Run();