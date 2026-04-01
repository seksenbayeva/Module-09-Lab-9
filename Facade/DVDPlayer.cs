namespace Lab9.Facade;

public class DVDPlayer
{
    public void Play(string movie) => Console.WriteLine($"[DVD] Воспроизведение: {movie}");
    public void Pause() => Console.WriteLine("[DVD] Пауза");
    public void Stop() => Console.WriteLine("[DVD] Остановка");
}
