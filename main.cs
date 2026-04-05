using System.Net;
using API_Management;
using DB_Management;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

/*
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=DATABASE/Locations/locations.db"));

*/

builder.Services.AddOpenApi();

var app = builder.Build();
app.UseHttpsRedirection();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()){
    app.MapOpenApi();
}


/*
using(var scope = app.Services.CreateScope()){
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    Location_Management.Location_API.Initialize(db);
}
*/

World_Management.Tile_Manager.Init();

EndPointMapper.MapAll(app);

app.Run();

