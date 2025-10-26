using U3ProyectoAnimales.Models.Entities;
using U3ProyectoAnimales.Repositories;
using U3ProyectoAnimales.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMvc();

builder.Services.AddDbContext<AnimalesContext>();
builder.Services.AddScoped(typeof(Repository<>), typeof(Repository<>));
builder.Services.AddScoped<ClasesServices>();
builder.Services.AddScoped<EspeciesServices>();

var app = builder.Build();
app.MapControllerRoute(
  name: "areas",
  pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapDefaultControllerRoute();
app.UseStaticFiles();

app.Run();
