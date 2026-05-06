using System;
using System.Collections.Generic;
public class FileSystem<T> where T : File, IExecutable
{
    public List<T> _files;

    // стат поле
    public static int _totalFileCount = 0;

    // стат св-во
    public static int TotalFileCount
    {
        get { return _totalFileCount; }
        set { _totalFileCount = value; }
    }
    public FileSystem()
    {
        _files = new List<T>();
    }

    public void AddFile(T file)
    {
        if (file == null)
        {
            Console.WriteLine("Ошибка: нельзя добавить null-файл");
            return;
        }

        _files.Add(file);
        _totalFileCount++; // инкремент статического счетчика
        Console.WriteLine($"  + Файл добавлен: {file.Name}. Всего файлов в системе: {_totalFileCount}");
    }
    public void ExecuteAll()
    {
        Console.WriteLine($"\n--- Выполнение всех файлов в FileSystem<{typeof(T).Name}> ---");

        if (_files.Count == 0)
        {
            Console.WriteLine("  Нет файлов для выполнения");
            return;
        }

        foreach (T file in _files)
        {
            file.Execute();
        }
    }
    public List<T> FindBySize(long maxSize)
    {
        List<T> result = new List<T>();

        foreach (T file in _files)
        {
            if (file.Size <= maxSize)
            {
                result.Add(file);
            }
        }

        return result;
    }
    public int FileCount
    {
        get { return _files.Count; }
    }
    public void DisplayAllFiles()
    {
        Console.WriteLine($"\n--- Содержимое FileSystem<{typeof(T).Name}> (всего: {_files.Count}) ---");
        foreach (T file in _files)
        {
            Console.WriteLine($"  {file.GetInfo()}");
        }
    }
}