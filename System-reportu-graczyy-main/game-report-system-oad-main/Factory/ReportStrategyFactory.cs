using GameReportSystem.Enums;
using GameReportSystem.Strategies;

namespace GameReportSystem.Factory;

public class ReportStrategyFactory
{
    public IReportStrategy Create(ReportType reportType)
    {
        return reportType switch
        {
            ReportType.Text => new TextReportStrategy(),
            ReportType.Json => new JsonReportStrategy(),
            ReportType.Csv => new CsvReportStrategy(),
            _ => throw new ArgumentOutOfRangeException(nameof(reportType), reportType, "Nieznany typ raportu.")
        };
    }
}
