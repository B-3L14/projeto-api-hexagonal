using api_hexagonal.Domain;
using Microsoft.EntityFrameworkCore;

namespace api_hexagonal.Infrastructure.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        public DbSet<Aluno> Alunos { get; set; }
    }
}
