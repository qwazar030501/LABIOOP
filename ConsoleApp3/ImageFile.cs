using System;

public class ImageFile : File, IExecutable
{
    private string _resolution;

    public string Resolution
    {
        get { return _resolution; }
        set { _resolution = value; }
    }

    public ImageFile(string name, double size, string resolution)
        : base(name, size)
    {
        _resolution = resolution;
    }

    public override string GetInfo()
    {
        return $"Изображение: {Name}, {_size} MB, Разрешение: {_resolution}";
    }

    public void Execute()
    {
        Console.WriteLine($"  → Открытие '{Name}' в Просмотрщике изображений (разрешение: {_resolution})");
    }
}