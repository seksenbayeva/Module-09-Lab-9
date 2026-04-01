namespace Lab9.Facade;

public class AudioSystem
{
    public void TurnOn() => Console.WriteLine("[Audio] Аудиосистема включена");
    public void TurnOff() => Console.WriteLine("[Audio] Аудиосистема выключена");
    public void SetVolume(int level) => Console.WriteLine($"[Audio] Громкость установлена: {level}");
}
