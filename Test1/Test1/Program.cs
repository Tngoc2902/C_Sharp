using Microsoft.Extensions.Logging;

namespace Test1
{
    public class Program
    {
        public static void Main(string[] args)
        {

            Console.WriteLine("Start App");

            IHostBuilder builder = Host.CreateDefaultBuilder(args);
            builder.ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseWebRoot("public");
                webBuilder.UseStartup<NameClassStartUp>();
            });
            IHost host = builder.Build();
            host.Run();

            //var builder = WebApplication.CreateBuilder(args);
            //// Add services to the container.
            //builder.Services.AddControllers();
            //// Configure logging
            //builder.Logging.ClearProviders();
            //builder.Logging.AddConsole();
            //var app = builder.Build();
            //// Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
            //    app.UseDeveloperExceptionPage();
            //}
            //app.UseHttpsRedirection();
            //app.UseAuthorization();
            //app.MapControllers();
            //app.Run();
        }
        // public static IHostBuilder  CreateHostBuilder(string[] args) =>
        //     Host.CreateDefaultBuilder(args)
        //         .ConfigureWebHostDefaults(webBuilder =>
        //         {
        //             webBuilder.UseStartup<NameClassStartUp>();
        //         });
    }
}