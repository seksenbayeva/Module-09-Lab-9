namespace Lab9.Composite;

public class File : FileSystemComponent
{
    public long Size { get; private set; }

    public File(string name, long sizeInBytes) : base(name)
    {
        Size = sizeInBytes;
    }

    public override void Display(int depth = 0)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine($"{indent} {Name} ({FormatSize(Size)})");
    }

    public override long GetSize() => Size;

    private static string FormatSize(long bytes)
    {
        if (bytes >= 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} МБ";
        if (bytes >= 1024) return $"{bytes / 1024.0:F1} КБ";
        return $"{bytes} Б";
    }
}
