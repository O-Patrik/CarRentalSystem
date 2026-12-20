using CarRental.Reports.Interfaces;
using CarRental.Reports.Services;
using CarRental.Reports.Views;
using CarRental.Reports.Controllers;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.Reports;

public static class ReportsModule
{
    public static IServiceCollection AddReportsModule(
        this IServiceCollection services)
    {
        services.AddSingleton<VehicleUsageCalculator>();
        services.AddSingleton<RevenueReportCalculator>();

        services.AddTransient<FleetUsageReportBuilder>();
        services.AddTransient<IReportService, ReportService>();

        services.AddTransient<ReportView>();
        services.AddTransient<ReportController>();

        return services;
    }
}
