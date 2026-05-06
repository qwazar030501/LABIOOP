using System;
using System.Text;

public class TextFile : File, IExecutable
{
    private Encoding _encoding;

    public Encoding Encoding
    {
        get { return _encoding; }
        set { _encoding = value; }
    }
    public TextFile(string name, double size, Encoding encoding)
        : base(name, size) 
    {
        _encoding = encoding;
    }
    public override string GetInfo()
    {
        return $"Текстовый файл: {Name}, {_size} MB, Кодировка: {_encoding.EncodingName}";
    }
    public void Execute()
    {
        Console.WriteLine($"  → Открытие '{Name}' в Блокноте (кодировка: {_encoding.EncodingName})");
    }
    public static TextFile operator ++(TextFile textFile)
    {
        if (textFile != null)
        {
            textFile._size += 0.5; 
            Console.WriteLine($"  ++ Размер файла {textFile.Name} увеличен на 0.5 MB. Новый размер: {textFile._size} MB");
        }
        return textFile;
    }
}