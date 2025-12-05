using Microsoft.EntityFrameworkCore;
using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Models.Entities;
using U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();




string connectionString = string.Empty;

try
{
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new Exception("Connessione al database non disponibile");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    Environment.Exit(1);
}


builder.Services.AddDbContext<VerbaliDbContext>(options =>
    options.UseSqlServer(connectionString)
);



builder.Services.AddScoped<VerbaleService>();
builder.Services.AddScoped<TrasgressoreService>();
builder.Services.AddScoped<ViolazioneService>();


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
