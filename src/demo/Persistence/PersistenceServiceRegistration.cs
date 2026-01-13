using Application.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NArchitecture.Core.Persistence.DependencyInjection;
using Persistence.Contexts;
using Persistence.Repositories;

namespace Persistence;

public static class PersistenceServiceRegistration
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        //services.AddDbContext<BaseDbContext>(options => options.UseInMemoryDatabase("BaseDb"));
        //services.AddDbContext<BaseDbContext>(options => options.UseSqlServer("BaseDb"));

        // PostgreSQL connection string
     
        string connectionString =
                   configuration.GetConnectionString("BaseDb")
                   ?? throw new InvalidOperationException("ConnectionStrings:BaseDb cannot be null or empty.");

        services.AddDbContext<BaseDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions => sqlOptions.MigrationsAssembly("Persistence")));







        services.AddDbMigrationApplier(buildServices => buildServices.GetRequiredService<BaseDbContext>());

        services.AddScoped<IEmailAuthenticatorRepository, EmailAuthenticatorRepository>();
        services.AddScoped<IOperationClaimRepository, OperationClaimRepository>();
        services.AddScoped<IOtpAuthenticatorRepository, OtpAuthenticatorRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserOperationClaimRepository, UserOperationClaimRepository>();


        // Yeni Repository'ler
        services.AddScoped<ICategoryRepository,CategoryRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<ISectionRepository,SectionRepository>();
        services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
        

        return services;
    }
}
