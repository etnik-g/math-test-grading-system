using MathTestGrading.Application.Abstractions;
using MathTestGrading.Application.Grading;
using MathTestGrading.Infrastructure.Grading;
using MathTestGrading.Infrastructure.Persistence;
using MathTestGrading.Infrastructure.Xml;
using MathTestGrading.MathProcessor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MathTestGrading.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? "Data Source=mathtestgrading.db";

        services.AddDbContext<MathTestGradingDbContext>(options => options.UseSqlite(connectionString));

        services.AddSingleton<IExpressionEvaluator, ExpressionEvaluator>();
        services.AddScoped<IExamXmlParser, ExamXmlParser>();
        services.AddScoped<IExamGradingService, ExamGradingService>();

        return services;
    }
}
