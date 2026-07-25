using CentroEventos.Aplicacion;
using CentroEventos.Repositorios;
using CentroEventosUI.Components;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddTransient<CasoUsoEliminarUsuario>();
builder.Services.AddTransient<CasoUsoEliminarPermiso>();
builder.Services.AddTransient<CasoUsoBajaEventoDeportivo>();
builder.Services.AddTransient<CasoUsoListadoEventosDeportivo>();
builder.Services.AddTransient<CasoUsoAltaEvento>();
builder.Services.AddTransient<CasoUsoModificacionEventoDeportivo>();
builder.Services.AddTransient<ListarEventoConCupoDisponibleUseCase>();
builder.Services.AddTransient<CasoUsoListarAsistencias>();
builder.Services.AddScoped<IRepositorioEventoDeportivo, RepoEventosDeportivos>();
builder.Services.AddScoped<CasoUsoIniciarSesion>();
builder.Services.AddScoped<IServicioAutorizacion, ServicioAutorizacion>();
builder.Services.AddScoped<ValidadorEventoDeportivo>();
builder.Services.AddScoped<ValidadorPersona>();
builder.Services.AddScoped<ValidadorReserva>();
builder.Services.AddSingleton<InicioDeSesion>();
builder.Services.AddScoped<ValidadorUsuario>();
builder.Services.AddScoped<IRepositorioUsuario, RepoUsuario>();
builder.Services.AddTransient<CasoUsoListarUsuarios>();



builder.Services.AddTransient<CasoAltaReserva>();
builder.Services.AddTransient<CasoUsoBajaReserva>();
builder.Services.AddTransient<CasoUsoListadoReservas>();
builder.Services.AddTransient<CasoUsoModificacionReserva>();
builder.Services.AddScoped<IRepositorioReserva, RepoReservas>();

builder.Services.AddTransient<CasoUsoAltaPersona>();
builder.Services.AddTransient<CasoUsoBajaPersona>();
builder.Services.AddTransient<CasoUsoListadoPersonas>();
builder.Services.AddTransient<CasoUsoModificarPersona>();
builder.Services.AddScoped<IRepositorioPersona, RepoPersonas>();
builder.Services.AddTransient<CasoUsoDarPermiso>();
builder.Services.AddTransient<CasoUsoModificarUsuario>();

builder.Services.AddTransient<Usuario>();

builder.Services.AddDbContext<CentroEventosContext>(options =>
    options.UseSqlite("Data Source=CentroEventos.db"));
var app = builder.Build();
CentroEventosContext.Inicializar();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
