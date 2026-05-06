using System;
using System.Text;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("1. Параметрический полиморфизм (лекция 3)");
        Console.WriteLine("   Создание специализаций FileSystem<TextFile> и FileSystem<ProgramFile>\n");

        FileSystem<TextFile> textFileSystem = new FileSystem<TextFile>();

        FileSystem<ProgramFile> programFileSystem = new FileSystem<ProgramFile>();

        Console.WriteLine("--- Добавление файлов в textFileSystem ---");
        textFileSystem.AddFile(new TextFile("document.txt", 0.5, Encoding.UTF8));
        textFileSystem.AddFile(new TextFile("readme.txt", 2, Encoding.ASCII));
        textFileSystem.AddFile(new TextFile("notes.txt", 1.2, Encoding.Unicode));

        Console.WriteLine("\n--- Добавление файлов в programFileSystem ---");
        programFileSystem.AddFile(new ProgramFile("app.exe", 15.7, ".NET 8.0"));
        programFileSystem.AddFile(new ProgramFile("installer.exe", 25.3, "Windows"));

        Console.WriteLine($"\n--- Статическое поле TotalFileCount (лекция 3) ---");
        Console.WriteLine($"  FileSystem<TextFile>.TotalFileCount: {FileSystem<TextFile>.TotalFileCount}");
        Console.WriteLine($"  FileSystem<ProgramFile>.TotalFileCount: {FileSystem<ProgramFile>.TotalFileCount}");
        Console.WriteLine($"  FileSystem<ImageFile>._totalFileCount: {FileSystem<ImageFile>._totalFileCount}");
        Console.WriteLine($"  Разные счетчики для разных специализаций!");

        Console.WriteLine("\n2. Демонстрация ExecuteAll() - полиморфный вызов");
        textFileSystem.ExecuteAll();
        programFileSystem.ExecuteAll();

        Console.WriteLine("\n3. Демонстрация FindBySize() - поиск по размеру");

        List<TextFile> smallTextFiles = textFileSystem.FindBySize(1); 
        Console.WriteLine($"  Текстовые файлы размером <= 1 MB ({smallTextFiles.Count} шт.):");
        foreach (TextFile file in smallTextFiles)
        {
            Console.WriteLine($"    - {file.Name} ({file.Size} MB)");
        }

        List<ProgramFile> smallPrograms = programFileSystem.FindBySize(20);
        Console.WriteLine($"\n  Программы размером <= 20 MB ({smallPrograms.Count} шт.):");
        foreach (ProgramFile file in smallPrograms)
        {
            Console.WriteLine($"    - {file.Name} ({file.Size} MB)");
        }

        textFileSystem.DisplayAllFiles();
        programFileSystem.DisplayAllFiles();

        Console.WriteLine("\n4. Ограничения обобщений (where T : File, IExecutable)");
        Console.WriteLine("   FileSystem<ImageFile> НЕ СКОМПИЛИРУЕТСЯ, так как ImageFile реализует IExecutable,");
        Console.WriteLine("   но в условии не было указано, что он наследник File (он и так наследник).");
        Console.WriteLine("   На самом деле ImageFile : File, IExecutable - подходит!");
        Console.WriteLine("   Давайте проверим:");


        FileSystem<ImageFile> imageFileSystem = new FileSystem<ImageFile>();
        imageFileSystem.AddFile(new ImageFile("photo1.jpg", 2.3, "1920x1080"));
        imageFileSystem.AddFile(new ImageFile("photo2.png", 3.1, "3840x2160"));
        imageFileSystem.ExecuteAll();
        imageFileSystem.DisplayAllFiles();

        Console.WriteLine("\n=== Демонстрация исходного задания (массив базового типа) ===\n");

        File[] files = new File[5];
        files[0] = new TextFile("original.txt", 0.8, Encoding.UTF8);
        files[1] = new ImageFile("background.jpg", 1.5, "1920x1080");
        files[2] = new ProgramFile("game.exe", 45.2, "Windows");
        files[3] = new TextFile("help.txt", 0.3, Encoding.ASCII);
        files[4] = new ImageFile("icon.png", 0.2, "64x64");

        foreach (File file in files)
        {
            Console.WriteLine(file.GetInfo());


            IExecutable executable = file as IExecutable;
            if (executable != null)
            {
                executable.Execute();
            }
            Console.WriteLine();
        }


        Console.WriteLine("1. Демонстрация операторов > и < (сравнение по размеру):");

        TextFile txt1 = new TextFile("file1.txt", 5.0, Encoding.UTF8);
        TextFile txt2 = new TextFile("file2.txt", 3.0, Encoding.ASCII);
        ImageFile img1 = new ImageFile("pic1.jpg", 8.0, "1920x1080");

        Console.WriteLine($"  {txt1.Name} (размер: {txt1.Size} MB) > {txt2.Name} (размер: {txt2.Size} MB): {txt1 > txt2}");
        Console.WriteLine($"  {txt2.Name} (размер: {txt2.Size} MB) > {txt1.Name} (размер: {txt1.Size} MB): {txt2 > txt1}");
        Console.WriteLine($"  {txt1.Name} (размер: {txt1.Size} MB) < {img1.Name} (размер: {img1.Size} MB): {txt1 < img1}");


        Console.WriteLine("\n2. Демонстрация оператора ++ для TextFile (увеличение размера):");
        Console.WriteLine($"  До операции ++: {txt1.Name} размер = {txt1.Size} MB");
        txt1++;
        Console.WriteLine($"  После операции ++: {txt1.Name} размер = {txt1.Size} MB");


        Console.WriteLine("\n3. Демонстрация метода расширения GetSizeInKB():");
        Console.WriteLine($"  {txt1.Name} размер: {txt1.Size} MB = {txt1.GetSizeInKB()} KB");
        Console.WriteLine($"  {img1.Name} размер: {img1.Size} MB = {img1.GetSizeInKB()} KB");


        Console.WriteLine("\n4. Практическое применение: поиск файлов с использованием сравнения:");

        FileSystem<TextFile> extendedSystem = new FileSystem<TextFile>();
        extendedSystem.AddFile(new TextFile("small.txt", 0.5, Encoding.UTF8));
        extendedSystem.AddFile(new TextFile("medium.txt", 2.0, Encoding.UTF8));
        extendedSystem.AddFile(new TextFile("large.txt", 7.0, Encoding.UTF8));


        TextFile threshold = new TextFile("threshold.txt", 3.0, Encoding.ASCII);
        Console.WriteLine($"\n  Файлы меньше чем '{threshold.Name}' (размер: {threshold.Size} MB):");
        foreach (TextFile file in extendedSystem._files)
        {
            if (file < threshold)
            {
                Console.WriteLine($"    - {file.Name} ({file.Size} MB) < {threshold.Size} MB = true");
            }
        }

        Console.WriteLine("\nНажмите любую клавишу для завершения...");
        Console.ReadKey();
    }
}