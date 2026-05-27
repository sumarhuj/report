using GameReportSystem.Models;

namespace GameReportSystem.Strategies;

public class CsvReportStrategy : IReportStrategy
{
    public string Generate(Player player)
    {
        return string.Join(
            Environment.NewLine,
            "Name,Level,CharacterClass,Gold,AchievementsCount",
            $"{Escape(player.Name)},{player.Level},{Escape(player.CharacterClass)},{player.Gold},{player.AchievementsCount}");
    }

    private static string Escape(string value)
    {
        if (!value.Contains(',') && !value.Contains('"') && !value.Contains(Environment.NewLine))
        {
            return value;
        }

        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
