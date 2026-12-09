using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        Console.WriteLine("Введите 10 целых чисел:");
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Число {i + 1}: ");
            numbers.Add(int.Parse(Console.ReadLine()));
        }
        Console.Write("Исходный список: ");
        foreach (int n in numbers)
            Console.Write(n + " ");
        Console.WriteLine();
        int max = numbers[0];
        int min = numbers[0];
        int sum = 0;
        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] > max) max = numbers[i];
            if (numbers[i] < min) min = numbers[i];
            sum += numbers[i];
        }
        double average = (double)sum / numbers.Count;
        Console.WriteLine($"Максимум: {max}");
        Console.WriteLine($"Минимум: {min}");
        Console.WriteLine($"Среднее значение: {average}");
        numbers.RemoveAll(x => x % 2 == 0);
        numbers.Sort();
        Console.Write("Итоговый список: ");
        foreach (int n in numbers)
            Console.Write(n + " ");
        Console.WriteLine();
    }
}
/*
class Program
{
    static Dictionary<string, string> contacts = new Dictionary<string, string>();
    static void Main()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n1. Добавить контакт");
            Console.WriteLine("2. Удалить контакт");
            Console.WriteLine("3. Найти контакт по имени");
            Console.WriteLine("4. Изменить номер телефона");
            Console.WriteLine("5. Вывести все контакты");
            Console.WriteLine("0. Выйти из программы");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1": AddContact(); break;
                case "2": RemoveContact(); break;
                case "3": FindContact(); break;
                case "4": UpdateContact(); break;
                case "5": ShowAll(); break;
                case "0":
                    running = false;
                    Console.WriteLine("Выход из программы.");
                    break;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }
    static void AddContact()
    {
        Console.Write("Введите имя: ");
        string name = Console.ReadLine();
        if (contacts.ContainsKey(name))
        {
            Console.WriteLine("Контакт с таким именем уже существует.");
            return;
        }
        Console.Write("Введите номер телефона: ");
        string phone = Console.ReadLine();
        contacts.Add(name, phone);
        Console.WriteLine("Контакт добавлен.");
    }
    static void RemoveContact()
    {
        Console.Write("Введите имя для удаления: ");
        string name = Console.ReadLine();
        if (contacts.ContainsKey(name))
        {
            contacts.Remove(name);
            Console.WriteLine("Контакт удалён.");
        }
        else
        {
            Console.WriteLine("Контакт не найден.");
        }
    }
    static void FindContact()
    {
        Console.Write("Введите имя: ");
        string name = Console.ReadLine();
        if (contacts.TryGetValue(name, out string phone))
            Console.WriteLine($"{name}: {phone}");
        else
            Console.WriteLine("Контакт не найден.");
    }
    static void UpdateContact()
    {
        Console.Write("Введите имя: ");
        string name = Console.ReadLine();
        if (contacts.ContainsKey(name))
        {
            Console.Write("Введите новый номер: ");
            contacts[name] = Console.ReadLine();
            Console.WriteLine("Номер изменён.");
        }
        else
        {
            Console.WriteLine("Контакт не найден.");
        }
    }
    static void ShowAll()
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("Список контактов пуст.");
            return;
        }
        foreach (var pair in contacts)
            Console.WriteLine($"{pair.Key}: {pair.Value}");
    }
}
/*
class Program
{
    static Queue<string> waiting = new Queue<string>();
    static Stack<string> served = new Stack<string>();
    static void Main()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n1. Добавить клиента в очередь");
            Console.WriteLine("2. Обслужить следующего клиента");
            Console.WriteLine("3. Показать текущую очередь");
            Console.WriteLine("4. Показать историю обслуживания");
            Console.WriteLine("5. Отменить последнее обслуживание");
            Console.WriteLine("6. Показать количество ожидающих клиентов");
            Console.WriteLine("0. Выйти из программы");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1": AddClient(); break;
                case "2": ServeClient(); break;
                case "3": ShowQueue(); break;
                case "4": ShowHistory(); break;
                case "5": CancelLastService(); break;
                case "6":
                    Console.WriteLine($"Ожидающих клиентов: {waiting.Count}");
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Выход из программы.");
                    break;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }
    static void AddClient()
    {
        Console.Write("Введите имя клиента: ");
        string name = Console.ReadLine();
        waiting.Enqueue(name);
        Console.WriteLine($"Клиент {name} добавлен в очередь.");
    }
    static void ServeClient()
    {
        if (waiting.Count == 0)
        {
            Console.WriteLine("Очередь пуста — обслуживать некого.");
            return;
        }
        string client = waiting.Dequeue();
        served.Push(client);
        Console.WriteLine($"Обслужен клиент: {client}");
    }
    static void ShowQueue()
    {
        if (waiting.Count == 0)
        {
            Console.WriteLine("Очередь пуста.");
            return;
        }
        Console.WriteLine("Текущая очередь:");
        foreach (string client in waiting)
            Console.WriteLine(client);
    }
    static void ShowHistory()
    {
        if (served.Count == 0)
        {
            Console.WriteLine("История обслуживания пуста.");
            return;
        }
        Console.WriteLine("История обслуживания (последний — сверху):");
        foreach (string client in served)
            Console.WriteLine(client);
    }
    static void CancelLastService()
    {
        if (served.Count == 0)
        {
            Console.WriteLine("История пуста — отменять нечего.");
            return;
        }
        string last = served.Pop();
        Queue<string> temp = new Queue<string>();
        temp.Enqueue(last);
        while (waiting.Count > 0)
            temp.Enqueue(waiting.Dequeue());
        waiting = temp;
        Console.WriteLine($"Обслуживание клиента {last} отменено. Он возвращён в начало очереди.");
    }
}
*/