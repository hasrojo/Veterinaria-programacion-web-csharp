using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



//lee la cadena de conexión del appsettings.json
var connectionString = builder.Configuration.GetConnectionString("ConexionVeterinariaDB");

//registra el dbcontexto usando esa cadena
builder.Services.AddDbContext<VeterinariaWebApi.BaseDatos.DBContexto>(x => x.UseSqlServer(connectionString));




var app = builder.Build();

// Configure the HTTP request pipeline.tambi
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
