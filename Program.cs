using System.Text.Json;
using MumbaiTrainRouter.Controllers;
using static MumbaiTrainRouter.Models.StationViewModel;

namespace MumbaiTrainRouter
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Load the rail network once at startup and build both graphs.
            var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "network.json"));
            var data = JsonSerializer.Deserialize<NetworkData>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
            builder.Services.AddSingleton(new RouteService(data));

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapGet("/api/stations", (RouteService svc) => svc.AllStations());

            app.MapGet("/api/route", (string from, string to, string? mode, RouteService svc) => Results.Ok(svc.Find(from, to, mode ?? "fastest")));

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
