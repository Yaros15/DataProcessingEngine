using DataProcessingEngine.Model;

namespace DataProcessingEngine.Service
{
    public class LinqProcessor
    {

        public List<Person> LoadMockData() => Enumerable
            .Range(1, 1000) // создаем последовательность элементов начиная с 1, в количестве 1 000 элементов
            .Select( i => new Person    // Преобразуем числовой элемент в Person объект
            {
                Id = i,
                Name = $"User{i}",
                Age = Random.Shared.Next(18, 70), // генерирует случайное целое число в диапазоне от 18 до 69
                City = Random.Shared.Next(0, 3) == 0 ? "Moscow" : "SPB", // Добавляем тернарный оператор, если равно 0 вернется Москва
                Salary = Random.Shared.Next(30000, 150000),
                RegisteredAt = DateTime.Now.AddDays(-Random.Shared.Next(0, 365))
            })
            .ToList(); // возвращает List<T> динамический массив (аналог ArrayList в Java)

        // Метод возвращает коллекцию сгруппированных элементов по городам
        public IEnumerable<IGrouping<string, Person>> GroupByCity(List<Person> peopl)
            => peopl.GroupBy(p => p.City);

        public Dictionary<string, decimal> AverageSalaryByCity(List<Person> peopl)
            => peopl.GroupBy(p => p.City)
            .ToDictionary(g => g.Key, g => g.Average(p => p.Salary));

    }
}
