using GestionEmpleados.Data;
using GestionEmpleados.Servicios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Cadena de conexión: si falta en appsettings.json avisamos con un error claro
var cadenaConexion = builder.Configuration.GetConnectionString("ConexionPrincipal")
    ?? throw new InvalidOperationException("Falta 'ConexionPrincipal' en appsettings.json");

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(opciones => opciones.UseSqlServer(cadenaConexion));

// El controlador no habla con la base de datos: usa este servicio
builder.Services.AddScoped<IEmpleadoServicio, EmpleadoServicio>();

var app = builder.Build();

// Crea la base de datos y las tablas si no existen, y carga datos de ejemplo
using (var alcance = app.Services.CreateScope())
{
    var contexto = alcance.ServiceProvider.GetRequiredService<AppDbContext>();
    contexto.Database.EnsureCreated();
    DatosIniciales.Cargar(contexto);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Empleados/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Empleados}/{action=Index}/{id?}");

app.Run();
