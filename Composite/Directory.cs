namespace Lab9.Composite;

public class Directory : FileSystemComponent
{
    private readonly List<FileSystemComponent> _components = new();

    public Directory(string name) : base(name) { }

    public void Add(FileSystemComponent component)
    {
        // Проверка на наличие перед добавлением
        if (_components.Any(c => c.Name == component.Name))
        {
            Console.WriteLine($"[!] '{component.Name}' уже существует в папке '{Name}'");
            return;
        }
        _components.Add(component);
    }

    public void Remove(FileSystemComponent component)
    {
        // Проверка на наличие перед удалением
        if (!_components.Contains(component))
        {
            Console.WriteLine($"[!] '{component.Name}' не найден в папке '{Name}'");
            return;
        }
        _components.Remove(component);
    }

    public override void Display(int depth = 0)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine($"{indent} {Name}/ (всего: {FormatSize(GetSize())})");
        foreach (var component in _components)
            component.Display(depth + 1);
    }

    public override long GetSize() => _components.Sum(c => c.GetSize());

    private static string FormatSize(long bytes)
    {
        if (bytes >= 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} МБ";
        if (bytes >= 1024) return $"{bytes / 1024.0:F1} КБ";
        return $"{bytes} Б";
    }
}
