using Microsoft.EntityFrameworkCore;
using RaceDay.API.Services;
using RaceDay.Data;


namespace RaceDay
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddControllers();

            // Register the DbContext 
            builder.Services.AddDbContext<RaceDayDBContext>(options=>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Configure Swagger/OpenAPI for API documentation
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Registering Azure Blob Service
            builder.Services.AddScoped<IBlobStorageService, BlobStorageService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            // Seed roles in the database
            using ( var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<RaceDayDBContext>();
                DbInitializer.SeedRoles(context);
            }
            app.Run();
        }
    }
}
