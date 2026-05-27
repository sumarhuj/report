using System.Text.Json;
using GameReportSystem.Models;

namespace GameReportSystem.Strategies;

public class JsonReportStrategy : IReportStrategy
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public string Generate(Player player)
    {
        return JsonSerializer.Serialize(player, _options);
    }
}
