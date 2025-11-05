using Data_Table.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Data_Table
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
                builder.Services.AddDbContext<AppDbContext>(Options=>Options.UseSqlServer(builder.Configuration.GetConnectionString("dbcs")));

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
                //pattern: "{controller=Home}/{action=Index}/{id?}");
                pattern: "{controller=Employees}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
