
using Microsoft.EntityFrameworkCore;
using WebAPIGG3.Models;

namespace WebAPIGG3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddDbContext<StepsContext>(options => {
                options.UseSqlServer(builder.Configuration.GetConnectionString("cs"));
            });
            //-----------------
            builder.Services.AddCors(option =>
            {
                option.AddPolicy("MyPolicy", optionbuilder => {
                    optionbuilder.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod();
                });
            });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseStaticFiles();//wwroot
            //-------------------
            app.UseCors("MyPolicy");//midddleware open req front web
            
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
