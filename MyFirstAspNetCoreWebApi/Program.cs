using Microsoft.EntityFrameworkCore;
using MyFirstAspNetCoreWebApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    //SuppressModelStateInvalidFilter stops ASP.NET Core from automatically returning errors when model validation fails,
    //so you can handle validation yourself.
    options.SuppressModelStateInvalidFilter = true;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ShopContext>(options =>{  
    options.UseInMemoryDatabase("Shop");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


//Minimal API endpoint to check if the API is running
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShopContext>();
    await db.Database.EnsureCreatedAsync();
}

app.MapGet("/products",async(ShopContext _context) =>
{ 
    return Results.Ok(await _context.Products.ToArrayAsync()); }
).WithName("GetProducta");

app.MapGet("/products/{Id}", async (int Id, ShopContext _context) =>
{
    var product = await _context.Products.FindAsync(Id);
    if (product == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(product);
}
);

app.MapGet(app.Environment.IsDevelopment() ? "/available-products" : "/products/available",
    async (ShopContext _context) =>
{
    var availableProducts = await _context.Products.Where(p => p.IsAvailable).ToArrayAsync();
    return Results.Ok(availableProducts);
}
);
app.Run();
