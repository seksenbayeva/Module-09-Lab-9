namespace Lab9.Facade;

public class GameConsole
{
    public void TurnOn() => Console.WriteLine("[Console] Игровая консоль включена");
    public void LaunchGame(string game) => Console.WriteLine($"[Console] Запуск игры: {game}");
}