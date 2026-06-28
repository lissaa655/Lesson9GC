using System;

public class BigMemoryObject : IDisposable
{
    // Великий масив
    private byte[] data;

    // Прапорець, що показує, чи очищено об'єкт
    private bool disposed = false;

    // Конструктор
    public BigMemoryObject(int sizeMB)
    {
        data = new byte[sizeMB * 1024 * 1024];
        Console.WriteLine($"Створено об'єкт розміром {sizeMB} MB");
    }

    // Метод роботи з об'єктом
    public void ShowInfo()
    {
        if (disposed)
        {
            throw new ObjectDisposedException("BigMemoryObject");
        }

        Console.WriteLine($"Масив займає {data.Length / 1024 / 1024} MB");
    }

    // Метод Dispose
    public void Dispose()
    {
        Dispose(true);

        // Забороняємо виклик фіналізатора
        GC.SuppressFinalize(this);
    }

    // Основний метод очищення
    protected virtual void Dispose(bool disposing)
    {
        if (!disposed)
        {
            if (disposing)
            {
                // Звільняємо пам'ять
                data = null;

                Console.WriteLine("Пам'ять очищено.");
            }

            disposed = true;
        }
    }

    // Фіналізатор
    ~BigMemoryObject()
    {
        Dispose(false);
    }
}

class Program
{
    static void Main(string[] args)
    {
        using (BigMemoryObject obj = new BigMemoryObject(100))
        {
            obj.ShowInfo();
        }

        Console.WriteLine("Об'єкт успішно очищений.");

        Console.ReadLine();
    }
}