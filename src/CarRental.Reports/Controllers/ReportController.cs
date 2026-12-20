using CarRental.Reports.Interfaces;
using CarRental.Reports.Models;
using CarRental.Reports.Views;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using Microsoft.Extensions.Logging;
using RentalFramework.Core.MVC;

namespace CarRental.Reports.Controllers;

public sealed class ReportController : IController
{
    private readonly IReportService _service;
    private readonly ReportView _view;
    private readonly ConsoleMenu _menu;
    private readonly ICurrentUser _session;
    private readonly TimeProvider _clock;
    private readonly ILogger<ReportController> _logger;

    public ReportController(
        IReportService service,
        ReportView view,
        ConsoleMenu menu,
        ICurrentUser session,
        TimeProvider clock,
        ILogger<ReportController> logger)
    {
        _service = service;
        _view = view;
        _menu = menu;
        _session = session;
        _clock = clock;
        _logger = logger;
    }

    public void Run()
    {
        if (!_session.IsAuthenticated ||
            _session.Role != UserRole.Administrator)
        {
            _view.ShowMessage(
                "Administrator access is required.");
            return;
        }

        var period = GetPreviousMonth();

        _view.ShowPeriod(period);

        _menu.Run(
            "REPORTS AND ANALYTICS",
            new MenuItem[]
            {
                new("1", "Management dashboard", () =>
                    Safe(() => {
                        _view.RenderDashboard(
                            _service.GetDashboard(period));
                    })),

                new("2", "Vehicle utilization", () =>
                    Safe(() => {
                        _view.ShowPeriod(period);
                        _view.RenderUsage(
                            _service.GetVehicleUsage(period));
                    })),

                new("3", "Revenue by category", () =>
                    Safe(() => {
                        _view.ShowPeriod(period);
                        _view.RenderCategoryRevenue(
                            _service.GetCategoryRevenue(period));
                    })),

                new("4", "Revenue by vehicle", () =>
                    Safe(() => {
                        _view.ShowPeriod(period);
                        _view.RenderVehicleRevenue(
                            _service.GetVehicleRevenue(period));
                    })),

                new("5", "Rental status distribution", () =>
                    Safe(() => {
                        _view.ShowPeriod(period);
                        _view.RenderStatusDistribution(
                            _service.GetRentalStatusDistribution(period));
                    })),

                new("6", "Change reporting period", () =>
                    Safe(() => {
                        var selected = _view.ReadPeriod();

                        if (selected is not null)
                        {
                            period = selected;
                            _view.ShowPeriod(period);
                        }
                    })),

                new("7", "Reset to previous month", () =>
                    Safe(() => {
                        period = GetPreviousMonth();
                        _view.ShowPeriod(period);
                    }))
            });
    }

    private ReportPeriod GetPreviousMonth()
    {
        var now = _clock.GetLocalNow();

        var currentMonth = new DateTime(
            now.Year, now.Month, 1);

        var previousMonth =
            currentMonth.AddMonths(-1);

        var zone = _clock.LocalTimeZone;

        return new ReportPeriod(
            new DateTimeOffset(
                previousMonth,
                zone.GetUtcOffset(previousMonth)),
            new DateTimeOffset(
                currentMonth,
                zone.GetUtcOffset(currentMonth)));
    }

    private void Safe(Action action)
    {
        try
        {
            if (!_session.IsAuthenticated ||
                _session.Role != UserRole.Administrator)
            {
                throw new UnauthorizedAccessException(
                    "Administrator access is required.");
            }

            action();
        }
        catch (Exception ex) when (
            ex is ArgumentException or
            InvalidOperationException or
            UnauthorizedAccessException or
            IOException)
        {
            _logger.LogWarning(
                "Report operation failed: {ErrorType}",
                ex.GetType().Name);

            _view.ShowMessage(ex.Message);
        }
    }
}
