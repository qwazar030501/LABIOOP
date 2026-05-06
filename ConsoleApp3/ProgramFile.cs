using System;

public class ProgramFile : File, IExecutable
{
    private string _platform;

    public string Platform
    {
        get { return _platform; }
        set { _platform = value; }
    }

    public ProgramFile(string name, double size, string platform)
        : base(name, size)
    {
        _platform = platform;
    }

    public override string GetInfo()
    {
        return $"Программа: {Name}, {_size} MB, Платформа: {_platform}";
    }

    public void Execute()
    {
        Console.WriteLine($"  → Запуск программы '{Name}' на платформе {_platform} (размер: {_size} MB)");
    }
}