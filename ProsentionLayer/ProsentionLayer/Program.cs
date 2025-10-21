using Data;
using Microsoft.EntityFrameworkCore;
using PresentationLayer.Middlewares;
using Repository;
using Service;

namespace PresentationLayer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //  Database Context
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"))
                       .UseLazyLoadingProxies());
            //  Dependency Injection - Services
            builder.Services.Scan(scan => scan
                   .FromAssembliesOf(typeof(ICustomerRepository), typeof(ICustomerService))
                   .AddClasses(classes => classes.InNamespaces("Repository", "Service"))
                   .AsImplementedInterfaces()
                   .WithScopedLifetime());


            //  AutoMapper
            builder.Services.AddAutoMapper(typeof(MappingProfile));

            //  Controllers + Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //  Build App
            var app = builder.Build();

            //  Middleware Pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseGlobalException();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
