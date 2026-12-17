using Microsoft.Extensions.Logging.Abstractions;

namespace AT_DOTNET.Services;

public class LogService
{
    private readonly Action<string> _log;
    private readonly List<string> _memoria = [];

    public LogService()
    {
        _log = LogToConsole;
        _log += LogToFile;
        _log += LogToMemory;
    }

    public void Log(string mensagem) => _log(mensagem);

    public List<string> Memoria => _memoria;

    private void LogToConsole(string msg) => Console.WriteLine(msg);

    private void LogToFile(string msg) => File.AppendAllText("log.txt", msg + Environment.NewLine);

    private void LogToMemory(string msg) => _memoria.Add(msg);
}