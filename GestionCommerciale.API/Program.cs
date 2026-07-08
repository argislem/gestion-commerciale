using GestionCommerciale.API.Data;
using Microsoft.EntityFrameworkCore;
using GestionCommerciale.API.Services;
using GestionCommerciale.API.Middleware;
//préparer  l'API avant de la lancer
var builder = WebApplication.CreateBuilder(args);



// Ajouter les contrôleurs
builder.Services.AddControllers();



// Ajouter Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Connexion SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Construire l'application
builder.Services.AddScoped<IClientService, ClientService>();// Injection du service Client  ,(scoped)Une instance du service est créée pour chaque requête HTTP
builder.Services.AddScoped<IProduitService, ProduitService>();
builder.Services.AddScoped<ICommandeService, CommandeService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();
// Swagger uniquement en développement
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");
app.UseAuthorization();
app.MapControllers();
app.Run();