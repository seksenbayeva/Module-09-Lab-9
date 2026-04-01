namespace Lab9.Facade;

public class TV
{
    public void TurnOn() => Console.WriteLine("[TV] Телевизор включён");
    public void TurnOff() => Console.WriteLine("[TV] Телевизор выключен");
    public void SetChannel(int channel) => Console.WriteLine($"[TV] Канал переключён на {channel}");
    public void SetAudioInput(string input) => Console.WriteLine($"[TV] Аудиовход установлен: {input}");
}