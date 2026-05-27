using GameReportSystem.Adapters;
using GameReportSystem.Enums;
using GameReportSystem.External;
using GameReportSystem.Factory;
using GameReportSystem.Models;
using GameReportSystem.Services;

namespace GameReportSystem.Facades;

public class ReportFacade
{
    private readonly ReportStrategyFactory _strategyFactory;
    private readonly ExternalFileSaver _externalFileSaver;

    public ReportFacade()
    {
        _strategyFactory = new ReportStrategyFactory();
        _externalFileSaver = new ExternalFileSaver();
    }

    public void GenerateAndSave(Player player, ReportType reportType)
    {
        var strategy = _strategyFactory.Create(reportType);
        var saver = new FileSaverAdapter(_externalFileSaver, CreateFilePath(reportType));
        var reportService = new ReportService(strategy, saver);

        reportService.GenerateAndSave(player);
    }

    private static string CreateFilePath(ReportType reportType)
    {
        Directory.CreateDirectory("Reports");

        var extension = reportType.ToString().ToLowerInvariant();
        return Path.Combine("Reports", $"player-report.{extension}");
    }
}
