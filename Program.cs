using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Collections.Generic;

class Program
{
    const string PRODUCTS_FILE = "products.csv";
    const string USERS_FILE = "users.csv";

    //main
    static void Main()
    {
        EnsureCsvFile(PRODUCTS_FILE, "Id,Name,Price");
        EnsureCsvFile(USERS_FILE, "Id,Email,PasswordHash");

        if (!AuthMenu())
        {
            Console.WriteLine("Завершення програми");
            return;
        }

        MainMenu();
    }

    //меню
    static void MainMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Магазин музичних iнструментiв ===");
            Console.WriteLine("1. Додати товар");
            Console.WriteLine("2. Вивести всi товари");
            Console.WriteLine("3. Пошук товару");
            Console.WriteLine("4. Видалити товар");
            Console.WriteLine("5. Статистика");
            Console.WriteLine("0. Вихiд");
            Console.Write("Ваш вибiр: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
                continue;

            switch (choice)
            {
                case 1: AddProduct(); break;
                case 2: ShowProducts(); break;
                case 3: SearchProduct(); break;
                case 4: DeleteProduct(); break;
                case 5: ShowStatistics(); break;
                case 0: return;
            }

            Console.WriteLine("\nНатиснiть Enter...");
            Console.ReadLine();
        }
    }

    //csv сервіс
    static void EnsureCsvFile(string path, string header)
    {
        if (!File.Exists(path))
            File.WriteAllText(path, header + Environment.NewLine, Encoding.UTF8);
    }

    static int GenerateNextId(string path)
    {
        int maxId = 0;
        var lines = File.ReadAllLines(path);

        for (int i = 1; i < lines.Length; i++)
        {
            var parts = lines[i].Split(',');
            if (parts.Length > 0 && int.TryParse(parts[0], out int id))
                if (id > maxId) maxId = id;
        }

        return maxId + 1;
    }

    //products
    static void AddProduct()
    {
        Console.Write("Назва: ");
        string name = Console.ReadLine();

        Console.Write("Цiна: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            Console.WriteLine("Некоректна цiна");
            return;
        }

        int id = GenerateNextId(PRODUCTS_FILE);
        File.AppendAllText(PRODUCTS_FILE, $"{id},{name},{price}\n");
        Console.WriteLine("Товар додано");
    }

    static void ShowProducts()
    {
        var lines = File.ReadAllLines(PRODUCTS_FILE);

        Console.WriteLine($"{"ID",-5} {"Назва",-20} {"Ціна",10}");
        Console.WriteLine(new string('-', 40));

        for (int i = 1; i < lines.Length; i++)
        {
            var p = lines[i].Split(',');
            if (p.Length == 3)
                Console.WriteLine($"{p[0],-5} {p[1],-20} {p[2],10}");
        }
    }

    static void SearchProduct()
    {
        Console.Write("Введiть назву: ");
        string search = Console.ReadLine().ToLower();

        var lines = File.ReadAllLines(PRODUCTS_FILE);
        bool found = false;

        for (int i = 1; i < lines.Length; i++)
        {
            var p = lines[i].Split(',');
            if (p.Length == 3 && p[1].ToLower().Contains(search))
            {
                Console.WriteLine($"{p[0]} | {p[1]} | {p[2]} грн");
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("Нiчого не знайдено");
    }

    static void DeleteProduct()
    {
        Console.Write("ID для видалення: ");
        if (!int.TryParse(Console.ReadLine(), out int deleteId))
            return;

        var lines = File.ReadAllLines(PRODUCTS_FILE);
        var result = new List<string> { lines[0] };

        for (int i = 1; i < lines.Length; i++)
        {
            var p = lines[i].Split(',');
            if (p.Length > 0 && int.TryParse(p[0], out int id) && id != deleteId)
                result.Add(lines[i]);
        }

        File.WriteAllLines(PRODUCTS_FILE, result);
        Console.WriteLine("Товар видалено (якщо iснував)");
    }

    static void ShowStatistics()
    {
        var lines = File.ReadAllLines(PRODUCTS_FILE);

        int count = 0;
        decimal min = decimal.MaxValue;
        decimal max = 0;
        decimal sum = 0;

        for (int i = 1; i < lines.Length; i++)
        {
            var p = lines[i].Split(',');
            if (p.Length == 3 && decimal.TryParse(p[2], out decimal price))
            {
                count++;
                sum += price;
                if (price < min) min = price;
                if (price > max) max = price;
            }
        }

        Console.WriteLine($"Кiлькiсть товарiв: {count}");
        Console.WriteLine($"Мiнiмальна цiна: {min}");
        Console.WriteLine($"Максимальна цiна: {max}");
        Console.WriteLine($"Сума цiн: {sum}");
        Console.WriteLine($"Середня цiна: {(count > 0 ? sum / count : 0)}");
    }

    //auth
    static bool AuthMenu()
    {
        Console.WriteLine("1. Реєстрацiя");
        Console.WriteLine("2. Вхiд");
        Console.Write("Вибiр: ");

        if (!int.TryParse(Console.ReadLine(), out int choice))
            return false;

        return choice == 1 ? Register() : Login();
    }

    static bool Register()
    {
        Console.Write("Email: ");
        string email = Console.ReadLine();

        var lines = File.ReadAllLines(USERS_FILE);
        foreach (var line in lines)
            if (line.Contains(email))
            {
                Console.WriteLine("Email вже iснує");
                return false;
            }

        Console.Write("Пароль: ");
        string pass = Console.ReadLine();

        int id = GenerateNextId(USERS_FILE);
        File.AppendAllText(USERS_FILE, $"{id},{email},{Hash(pass)}\n");
        Console.WriteLine("Реєстрацiя успiшна");
        return true;
    }

    static bool Login()
    {
        Console.Write("Email: ");
        string email = Console.ReadLine();

        Console.Write("Пароль: ");
        string pass = Console.ReadLine();

        string hash = Hash(pass);
        var lines = File.ReadAllLines(USERS_FILE);

        foreach (var line in lines)
        {
            var p = line.Split(',');
            if (p.Length == 3 && p[1] == email && p[2] == hash)
            {
                Console.WriteLine("Вхiд виконано");
                return true;
            }
        }

        Console.WriteLine("Невiрнi данi");
        return false;
    }

    static string Hash(string input)
    {
        using var md5 = MD5.Create();
        byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
        return BitConverter.ToString(bytes).Replace("-", "");
    }
}
