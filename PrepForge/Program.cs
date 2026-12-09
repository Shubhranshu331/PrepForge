using Microsoft.EntityFrameworkCore;
using PrepForge.Data;
using PrepForge.Models;

namespace PrepForge
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllersWithViews();



            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                //Console.WriteLine("DB FILE: " + Path.GetFullPath(db.Database.GetDbConnection().DataSource)); // testing as the db old fies were making issues with migrations, so this is to check if the db file is being created in the right place
                //Console.WriteLine("KNOWN: " + string.Join(", ", db.Database.GetPendingMigrations()));
                //Console.WriteLine("PENDING: " + string.Join(", ", db.Database.GetPendingMigrations()));
                db.Database.Migrate();
                //Console.WriteLine("MIGRATE DONT");

            }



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

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
