using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Precious.Application.Interfaces;
using Precious.Application.Services;
using Precious.Infrastructure.Data;
using Precious.Infrastructure.Repositories;

namespace Precious.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPreciousServices(this IServiceCollection services)
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        services.AddSingleton<IDbConnectionFactory, NpgsqlConnectionFactory>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IGeoRepository, GeoRepository>();
        services.AddScoped<IPublicPortalRepository, PublicPortalRepository>();
        services.AddScoped<IEnquiryRepository, EnquiryRepository>();
        services.AddScoped<IMetaTagRepository, MetaTagRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();

        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IGeoService, GeoService>();
        services.AddScoped<IPublicPortalService, PublicPortalService>();
        services.AddScoped<IEnquiryService, EnquiryService>();
        services.AddScoped<IMetaTagService, MetaTagService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IStudentService, StudentService>();

        return services;
    }
}
