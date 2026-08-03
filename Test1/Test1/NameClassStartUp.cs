using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http;

namespace Test1
{
    public class NameClassStartUp
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Thêm các service nếu cần
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("Home");
                });
                endpoints.MapGet("/about.html", async context =>
                {
                    await context.Response.WriteAsync("About");
                });
                endpoints.MapGet("/contact", async context =>
                {
                    await context.Response.WriteAsync("Contact");
                });
            });

            app.Map("/abc", app1 =>
            {
                app1.Run(async (context) =>
                {
                    await context.Response.WriteAsync("Hello from abc");
                });
            });

            app.Run(async (context) =>
            {
                await context.Response.WriteAsync("My start up 30/10/2023");
            });
        }
    }
}