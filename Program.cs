using Lab9.Facade;
using Lab9.Composite;


Console.OutputEncoding = System.Text.Encoding.UTF8;


// ==================== ПАТТЕРН ФАСАД ====================
Console.WriteLine("========== ПАТТЕРН ФАСАД ==========");

var theater = new HomeTheaterFacade();

theater.WatchMovie("Интерстеллар");
theater.TurnOffAll();
theater.StartGame("FIFA 2025");
theater.ListenToMusic();
theater.SetVolume(25);
theater.TurnOffAll();

// ПАТТЕРН КОМПОНОВЩИК
Console.WriteLine("\n========== ПАТТЕРН КОМПОНОВЩИК ==========");

// Создаём файлы
var file1 = new Lab9.Composite.File("readme.txt", 2048);
var file2 = new Lab9.Composite.File("photo.jpg", 3 * 1024 * 1024);
var file3 = new Lab9.Composite.File("song.mp3", 5 * 1024 * 1024);
var file4 = new Lab9.Composite.File("report.docx", 512 * 1024);
var file5 = new Lab9.Composite.File("video.mp4", 700 * 1024 * 1024);

// Создаём папки
var music = new Lab9.Composite.Directory("Музыка");
music.Add(file3);

var docs = new Lab9.Composite.Directory("Документы");
docs.Add(file4);
docs.Add(file1);

var media = new Lab9.Composite.Directory("Медиа");
media.Add(file2);
media.Add(file5);
media.Add(music);

var root = new Lab9.Composite.Directory("Корень");
root.Add(docs);
root.Add(media);

// Вывод структуры
Console.WriteLine("\n--- Структура файловой системы ---");
root.Display();

// Проверка дублирования
Console.WriteLine("\n--- Проверка дублирования ---");
root.Add(docs); // попытка добавить снова

// Удаление
Console.WriteLine("\n--- Удаление файла ---");
docs.Remove(file1);
Console.WriteLine("После удаления readme.txt:");
docs.Display();