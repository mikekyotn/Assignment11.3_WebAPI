
using Microsoft.EntityFrameworkCore;
using Assignment11._3_WebAPI.Data;

namespace Assignment11._3_WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            //Add this to let the builder setup the db service know I'm using SQLite
            builder.Services.AddDbContext<PetContext>(options=>options.UseSqlite("Data Source=pets.db"));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            //need to add below to ensure the DB gets created by the service provider
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<PetContext>();
                dbContext.Database.EnsureCreated();
            }
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
