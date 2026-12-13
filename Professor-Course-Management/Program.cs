using Microsoft.EntityFrameworkCore;
using ProfessorManagement.Models; 
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Configure EF Core with SQLite
builder.Services.AddDbContext<ProfessorContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ProfessorContext")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    services.GetRequiredService<ProfessorContext>().Database.Migrate();
    SeedData.Initialize(services);
}

app.Run();

