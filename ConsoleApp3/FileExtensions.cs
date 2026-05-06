using System;
public static class FileExtensions
{
    public static double GetSizeInKB(this File file)
    {
        return file.Size * 1024; 
    }
}