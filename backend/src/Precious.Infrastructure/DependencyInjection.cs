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
        services.AddScoped<IQuestionBankRepository, QuestionBankRepository>();
        services.AddScoped<IExamOperationsRepository, ExamOperationsRepository>();
        services.AddScoped<IResultAndCertificateRepository, ResultAndCertificateRepository>();
        services.AddScoped<IFeeAndVoucherRepository, FeeAndVoucherRepository>();
        services.AddScoped<IFranchiseeWalletRepository, FranchiseeWalletRepository>();
        services.AddScoped<IStockRepository, StockRepository>();
        services.AddScoped<IHrPayrollRepository, HrPayrollRepository>();
        services.AddScoped<ICrmRepository, CrmRepository>();
        services.AddScoped<ISupportRepository, SupportRepository>();

        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IPaymentVerificationService, PaymentVerificationService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IGeoService, GeoService>();
        services.AddScoped<IPublicPortalService, PublicPortalService>();
        services.AddScoped<IEnquiryService, EnquiryService>();
        services.AddScoped<IMetaTagService, MetaTagService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IQuestionBankService, QuestionBankService>();
        services.AddScoped<IExamOperationsService, ExamOperationsService>();
        services.AddScoped<IResultAndCertificateService, ResultAndCertificateService>();
        services.AddScoped<IFeeAndVoucherService, FeeAndVoucherService>();
        services.AddScoped<IFranchiseeWalletService, FranchiseeWalletService>();
        services.AddScoped<IStockService, StockService>();
        services.AddScoped<IHrPayrollService, HrPayrollService>();
        services.AddScoped<ICrmService, CrmService>();
        services.AddScoped<ISupportService, SupportService>();

        return services;
    }
}
