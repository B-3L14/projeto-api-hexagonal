using api_hexagonal.Aplication.Services;
using api_hexagonal.Domain;
using api_hexagonal.Infrastructure.Data;
using api_hexagonal.Infrastructure.Repositories;
using api_hexagonal.Interfaces.IServices;
using Microsoft.EntityFrameworkCore;

namespace api_hexagonal
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped<IAlunoService, AlunoService>();
            builder.Services.AddScoped<IAlunoRepository, AlunoRepository>();

            builder.Services.AddDbContext<Context>(options =>
                options.UseInMemoryDatabase("AlunoDb"));

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
