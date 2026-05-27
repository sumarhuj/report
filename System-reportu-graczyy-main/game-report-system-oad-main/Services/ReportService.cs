using GameReportSystem.Adapters;
using GameReportSystem.Models;
using GameReportSystem.Strategies;

namespace GameReportSystem.Services;

public class ReportService
{
    private readonly IReportStrategy _reportStrategy;
    private readonly IReportSaver _reportSaver;

    public ReportService(IReportStrategy reportStrategy, IReportSaver reportSaver)
    {
        _reportStrategy = reportStrategy;
        _reportSaver = reportSaver;
    }

    public void GenerateAndSave(Player player)
    {
        var report = _reportStrategy.Generate(player);

        Console.WriteLine(report);
        Console.WriteLine();

        _reportSaver.Save(report);
    }
}
