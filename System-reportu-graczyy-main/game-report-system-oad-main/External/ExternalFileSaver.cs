namespace GameReportSystem.External;

public class ExternalFileSaver
{
    public void SaveToFile(string filePath, string data)
    {
        File.WriteAllText(filePath, data);
    }
}
