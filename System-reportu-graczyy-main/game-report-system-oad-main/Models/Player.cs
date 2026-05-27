namespace GameReportSystem.Models;

public class Player
{
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public string CharacterClass { get; set; } = string.Empty;
    public int Gold { get; set; }
    public int AchievementsCount { get; set; }
}
