using Microsoft.EntityFrameworkCore;
using Sabiha_Mannan_Era_1291250.Models;

var builder = WebApplication.CreateBuilder ( args );
builder.Services.AddDbContext<DonorDbContext> ( opt => opt.UseSqlServer ( builder.Configuration.GetConnectionString ( "appCon" ) ) );


// Add services to the container.
builder.Services.AddControllersWithViews ( );
builder.Services.AddControllersWithViews ( )
    .AddJsonOptions ( options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    } );

var app = builder.Build ( );

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment ( ))
{
    app.UseExceptionHandler ( "/Home/Error" );
}
app.UseRouting ( );

app.UseAuthorization ( );

app.MapStaticAssets ( );

app.MapControllerRoute (
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}" )
    .WithStaticAssets ( );


app.Run ( );
