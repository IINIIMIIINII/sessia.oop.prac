using System.Text;
using System.Text.Json;
using sessia.oop.prac;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
Provider provider = new Provider();
string file = "data.json";

while (true) {
    Console.WriteLine("\n1. Додати тариф");
    Console.WriteLine("2. Зареєструвати клієнта");
    Console.WriteLine("3. Додати трафік клієнту");
    Console.WriteLine("4. Загальна вартість реалізованого трафіку");
    Console.WriteLine("5. Клієнт із найбільшою оплатою");
    Console.WriteLine("6. Зберегти у JSON");
    Console.WriteLine("7. Завантажити з JSON");
    Console.WriteLine("0. Вихід");
    Console.Write("Вибір: ");
    string choice = Console.ReadLine()!;

    if (choice == "0") break;

    switch (choice) {
        case "1":
            // Введення параметрів та додавання нового тарифу
            Console.Write("Назва тарифу: ");
            string tName = Console.ReadLine()!;
            Console.Write("Абонплата: ");
            double fee = double.Parse(Console.ReadLine()!);
            Console.Write("Ціна за 1 ГБ: ");
            double price = double.Parse(Console.ReadLine()!);
            provider.Tariffs.Add(new Tariff(tName, fee, price));
            Console.WriteLine("Тариф додано.");
            break;

        case "2":
            // Реєстрація клієнта з прив'язкою до обраного тарифу
            if (provider.Tariffs.Count == 0) {
                Console.WriteLine("Спочатку створіть тариф!");
                break;
            }
            Console.Write("Ім'я клієнта: ");
            string cName = Console.ReadLine()!;
            for (int i = 0; i < provider.Tariffs.Count; i++)
                Console.WriteLine($"{i}. {provider.Tariffs[i]}");
            Console.Write("Номер тарифу: ");
            int index = int.Parse(Console.ReadLine()!);
            provider.Clients.Add(new Client(cName, provider.Tariffs[index]));
            Console.WriteLine("Клієнта зареєстровано.");
            break;

        case "3":
            // Додавання спожитого трафіку конкретному користувачу
            for (int i = 0; i < provider.Clients.Count; i++)
                Console.WriteLine($"{i}. {provider.Clients[i]}");
            Console.Write("Номер клієнта: ");
            int cIndex = int.Parse(Console.ReadLine()!);
            Console.Write("Скільки ГБ витратив: ");
            double gb = double.Parse(Console.ReadLine()!);
            provider.Clients[cIndex].AddTraffic(gb);
            Console.WriteLine("Трафік додано.");
            break;

        case "4":
            // Підрахунок та виведення загальної вартості реалізованого трафіку
            Console.WriteLine($"Загальна вартість трафіку: {provider.GetTotalTrafficRevenue()} грн");
            break;

        case "5":
            // Пошук клієнта, який заплатив найбільше
            Client? best = provider.GetBestClient();
            Console.WriteLine(best != null ? $"Максимум заплатив: {best}" : "Клієнтів немає.");
            break;

        case "6":
            // Запис даних у JSON-файл (введення/виведення реалізовано поза класами)
            string jsonOut = JsonSerializer.Serialize(provider);
            File.WriteAllText(file, jsonOut);
            Console.WriteLine("Збережено у data.json");
            break;

        case "7":
            // Зчитування даних із JSON-файлу
            if (File.Exists(file)) {
                string jsonIn = File.ReadAllText(file);
                provider = JsonSerializer.Deserialize<Provider>(jsonIn)!;
                Console.WriteLine("Завантажено з data.json");
            }
            break;
    }
}