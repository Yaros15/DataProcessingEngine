using DataProcessingEngine.Controller;
using DataProcessingEngine.Expressions;
using DataProcessingEngine.Model;
using DataProcessingEngine.Reflections;
using DataProcessingEngine.Service;
using System.Diagnostics;

class Program
{
    static async Task Main(string[] args) {

        Console.WriteLine("=== Data Processing Engine ===\n");

        // 1. Генерируем данные
        var processor = new LinqProcessor();
        var people = processor.LoadMockData();
        Console.WriteLine($"Загружено {people.Count} записей");

        // 2. LINQ анализ
        var avgSalaryByCity = processor.AverageSalaryByCity(people);
        foreach (var city in avgSalaryByCity)
            Console.WriteLine($"Средняя зарплата в {city.Key}: {city.Value:C}");

        // 3. Асинхронная обработка
        var loader = new AsyncDataLoader();
        Console.WriteLine("\n=== Асинхронная загрузка данных ===");
        var csvData = await loader.LoadFromCsvAsync("data.csv");
        Console.WriteLine($"Загружено из CSV: {csvData.Count} записей");
        await loader.ProcessWithThrottlingAsync(people.Take(20).ToList(), maxConcurrent: 5);


        // 4. Reflection отчет
        ReflectionHelper.PrintMetadata<Person>();
        var csvLine = ReflectionHelper.ToCsv(people.First());
        Console.WriteLine($"Первый объект в CSV: {csvLine}");

        // 5. Dynamic Expression Filter
        Console.WriteLine("\n=== Dynamic Filter (Age > 40) ===");
        var predicate = DynamicFilter<Person>.BuildPredicate("Age", ">", 40);
        var olderPeople = people.Where(predicate.Compile()).ToList();
        Console.WriteLine($"Найдено {olderPeople.Count} человек старше 40");

        // 6. Комбинируем всё вместе: асинхронно применяем динамический фильтр
        Console.WriteLine("\n=== Async + Expression + LINQ ===");
        var stopwatch = Stopwatch.StartNew();

        var filteredAsync = people.Where(predicate.Compile())
                                  .GroupBy(p => p.City)
                                  .Select(g => new { City = g.Key, Count = g.Count() });

        await Task.Delay(100); // симуляция записи результата в БД
        foreach (var item in filteredAsync)
            Console.WriteLine($"{item.City}: {item.Count} человек >40 лет");

        Console.WriteLine($"Выполнено за {stopwatch.ElapsedMilliseconds}ms");
    }
}
