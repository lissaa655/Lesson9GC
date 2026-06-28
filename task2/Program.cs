using System;

public class ResourceMonitor
{
    // Максимально допустимий обсяг пам'яті (у байтах)
    private long maxMemoryBytes;

    // Відсоток, після якого потрібно показати попередження
    private double warningLevelPercent;

    // Конструктор
    public ResourceMonitor(long maxMemoryBytes, double warningLevelPercent = 80)
    {
        this.maxMemoryBytes = maxMemoryBytes;
        this.warningLevelPercent = warningLevelPercent;
    }

    // Метод перевірки використання пам'яті
    public void CheckMemoryUsage()
    {
        // Отримуємо кількість пам'яті, яку зараз використовує програма
        long usedMemory = GC.GetTotalMemory(false);

        // Обчислюємо відсоток використання пам'яті
        double usedPercent = (double)usedMemory / maxMemoryBytes * 100;

        // Виводимо інформацію у мегабайтах
        Console.WriteLine("Використано пам'яті: " +
                          usedMemory / 1024 / 1024 + " MB");

        // Виводимо відсоток використання
        Console.WriteLine("Рівень використання: " +
                          usedPercent.ToString("F2") + "%");

        // Якщо пам'яті використано забагато
        if (usedPercent >= warningLevelPercent)
        {
            Console.WriteLine("УВАГА!");
            Console.WriteLine("Використання пам'яті наближається до максимально допустимого рівня.");
        }
        else
        {
            Console.WriteLine("Рівень використання пам'яті в нормі.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Максимально допустимий обсяг пам'яті = 100 MB
        long maxMemory = 100 * 1024 * 1024;

        // Створюємо об'єкт монітора
        ResourceMonitor monitor = new ResourceMonitor(maxMemory, 80);

        // Створюємо великий масив, щоб програма використала пам'ять
        int[] numbers = new int[1000000];

        // Заповнюємо масив
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = i;
        }

        // Перевіряємо використання пам'яті
        monitor.CheckMemoryUsage();

        Console.WriteLine();
        Console.WriteLine("Натисніть Enter для завершення...");
        Console.ReadLine();
    }
}