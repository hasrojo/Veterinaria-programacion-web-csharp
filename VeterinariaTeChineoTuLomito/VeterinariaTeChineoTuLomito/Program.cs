var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//---------------------------------------------

///
///inyecta el servicio genérico para clientes
///esto permite que cuando el controller necesite IServicioBase<Cliente>
///automáticamente se cree una instancia del ServicioCliente
///
builder.Services.AddScoped<VeterinariaTeChineoTuLomito.Servicios.IServicioBase<VeterinariaTeChineoTuLomito.Models.Cliente>,
                           VeterinariaTeChineoTuLomito.Servicios.ServicioCliente>();

//---------------------------------------------

///
///inyecta el servicio genérico para empleados
///esto permite que cuando el controller necesite IServicioBase<Empleado>
///automáticamente se cree una instancia del ServicioEmpleado
///
builder.Services.AddScoped<VeterinariaTeChineoTuLomito.Servicios.IServicioBase<VeterinariaTeChineoTuLomito.Models.Empleado>,
                           VeterinariaTeChineoTuLomito.Servicios.ServicioEmpleado>();

//----------------------------------------------

///
/// inyecta el servicio genérico para mascotas
/// esto permite que cuando el controller necesite IServicioBase<Mascota>
/// automáticamente se cree una instancia de ServicioMascota
///
builder.Services.AddScoped<VeterinariaTeChineoTuLomito.Servicios.IServicioBase<VeterinariaTeChineoTuLomito.Models.Mascota>,
                           VeterinariaTeChineoTuLomito.Servicios.ServicioMascota>();

//----------------------------------------------

///
/// inyecta el servicio genérico para procedimientos
/// esto permite que cuando el controller necesite IServicioBase<Procedimiento>
/// automáticamente se cree una instancia de ServicioProcedimiento
///
builder.Services.AddScoped<VeterinariaTeChineoTuLomito.Servicios.IServicioBase<VeterinariaTeChineoTuLomito.Models.Procedimiento>,
                           VeterinariaTeChineoTuLomito.Servicios.ServicioProcedimiento>();

//-----------------------------------------------









var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
