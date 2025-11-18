using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyRecipeBook.Domain.Repositories;
using MyRecipeBook.Infra.DataAccess;
using MyRecipeBook.Infra.DataAccess.Respositories;

namespace MyRecipeBook.Infra
{
    public static class DependencyInjectionExtension
    {
        public static void AddInfra(this IServiceCollection services)
        {
            AddRepositories(services);
            AddDbContext(services);
        }

        private static void AddRepositories(IServiceCollection services)
        {
            services.AddScoped<IUserReadOnlyRepository, UserRepository>();
            services.AddScoped<IUserWriteOnlyRepository, UserRepository>();
        }

        private static void AddDbContext(this IServiceCollection services) {
            var connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=meulivrodereceitas;User ID=zezinho;Password=zezinho;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

            services.AddDbContext<MyRecipeBookDbContext>(dbContextOptions =>
            {
                dbContextOptions.UseSqlServer(connectionString);
            });
        }
    }
}
