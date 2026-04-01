namespace Lab9.Composite;

public abstract class FileSystemComponent
{
    public string Name { get; protected set; }

    protected FileSystemComponent(string name)
    {
        Name = name;
    }

    public abstract void Display(int depth = 0);
    public abstract long GetSize();
}