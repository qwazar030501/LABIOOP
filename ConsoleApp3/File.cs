public abstract class File
{
    private string _name;
    protected double _size;  
    public double Size
    {
        get { return _size; }
        protected set { _size = value; }
    }

    public string Name
    {
        get { return _name; }
        set
        {
            if (!string.IsNullOrEmpty(value))
                _name = value;
            else
                _name = "Без имени";
        }
    }

    public DateTime CreationDate { get; private set; }

    public File(string name, double size)
    {
        Name = name;
        _size = size;
        Size = size;  
        CreationDate = DateTime.Now;
    }

    public virtual string GetInfo()
    {
        return $"Файл: {Name}, Размер: {_size} MB, Создан: {CreationDate.ToShortDateString()}";
    }
    public static bool operator >(File file1, File file2)
    {
        if (ReferenceEquals(file1, null) || ReferenceEquals(file2, null))
            return false;
        return file1._size > file2._size;
    }

    public static bool operator <(File file1, File file2)
    {
        if (ReferenceEquals(file1, null) || ReferenceEquals(file2, null))
            return false;
        return file1._size < file2._size;
    }
}