using Microsoft.EntityFrameworkCore;
using Selu383.SP26.Api.Data;
using Selu383.SP26.Api.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DataContext")));  
// Knowledge share: This is how we plug our database into the API. We wire DataContext to SQLserver. Now its accessible in the app to items like controllers. 


var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DataContext>();
    db.Database.Migrate();

    if (!db.Locations.Any())
    {
        db.Locations.AddRange(
            new Location { Name = "Downtown", Address = "100 Main St", TableCount = 12 },
            new Location { Name = "Uptown", Address = "200 Oak Ave", TableCount = 8 },
            new Location { Name = "Midtown", Address = "300 Pine Rd", TableCount = 16 }
        );

        db.SaveChanges();
    }
}
// Knowledge share: When the API starts, this block checks the DB and applies missing migrations. If the DB doesn't exist, it creates it and seeds data. 


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

//see: https://docs.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-8.0
// Hi 383 - this is added so we can test our web project automatically
public partial class Program { }
