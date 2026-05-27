using GameReportSystem.External;

namespace GameReportSystem.Adapters;

public class FileSaverAdapter : IReportSaver
{
    private readonly ExternalFileSaver _externalFileSaver;
    private readonly string _filePath;

    public FileSaverAdapter(ExternalFileSaver externalFileSaver, string filePath)
    {
        _externalFileSaver = externalFileSaver;
        _filePath = filePath;
    }

    public void Save(string content)
    {
        _externalFileSaver.SaveToFile(_filePath, content);
    }
}
