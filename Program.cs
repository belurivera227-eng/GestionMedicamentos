using Microsoft.EntityFrameworkCore;
using GestionMedicamentos.Data;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor.
builder.Services.AddDbContext<MedicamentosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // Asegúrate de tener la cadena de conexión configurada

builder.Services.AddControllers(); // Registrar controladores

// Construir la aplicación
var app = builder.Build();

// Crear la base de datos si no existe
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MedicamentosContext>();
    context.Database.EnsureCreated();
}

// Configurar el pipeline de solicitudes HTTP
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    // Esta parte se puede configurar con Swagger si se desea documentar la API
    // app.UseSwagger();
    // app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();

app.MapControllers(); // Mapear controladores
app.Run(); // Ejecutar la aplicación