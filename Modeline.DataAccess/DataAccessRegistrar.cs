using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modeline.DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace Modeline.DataAccess;

public static class DataAccessRegistrar
{
    public static void AddDataAccess(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicatonDbContext>(opt =>
        {
            opt.UseSqlServer(configuration.GetConnectionString("SqlServer"));
        });
    }
}
