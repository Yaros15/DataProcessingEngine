using DataProcessingEngine.Model;

namespace DataProcessingEngine.Controller
{
    public class AsyncDataLoader
    {

        // Симуляция загрузки из файла
        public async Task<List<Person>> LoadFromCsvAsync(string fileName)
        {
            Console.WriteLine("Метод пока еще синхронизированый и находится в потоке вызывающего кода C# программы");
            Console.WriteLine($"До await: работы выполняет поток {Environment.CurrentManagedThreadId}");
            /* Вот тут передаем управление Операционной системе в калбек
            Создаётся задача-таймер(регистрируется в системной очереди таймеров ОС) 
            Поток освобождается и возвращается в ThreadPool (если это поток пула)
            -->*/
            await Task.Delay(10000);
            /* <-- 
            Через ~1000 мс системный таймер сигнализирует о завершении 
            Когда поток становится доступен, метод возобновляется С ЭТОГО МЕСТА*/
            Console.WriteLine($"[ASYNC] Загружен {fileName}");
            Console.WriteLine($"После await: работы выполняет поток {Environment.CurrentManagedThreadId}");
            return new List<Person>();
        }

        // Параллельная обработка с контролем количества потоков
        // Func<Person, Task> action — это делегат, который принимает аргумент типа Person и возвращает Task
        public async Task ProcessInParallelAsync(List<Person> people, Func<Person, Task> action)
        {
            var tasks = people.Select(action);
            await Task.WhenAll(tasks);          // Ждем все
        }

        // Обработка с ограничением параллелизма (SemaphoreSlim)
        public async Task ProcessWithThrottlingAsync(List<Person> people, int maxConcurrent)
        {
            using var semaphore = new SemaphoreSlim(maxConcurrent); // локально импортируем классConsole.WriteLine("Метод пока еще синхронизированый и находится в потоке вызывающего кода C# программы");
            var tasks = people.Select(async person => {
                await semaphore.WaitAsync(); // неблокирующий способ ограничить количество одновременно выполняемых асинхронных операций.
                try
                {
                    await Task.Delay(10); // имитация работы
                }
                finally { semaphore.Release(); } // освобождения семафора. «пробуждает» задачи или потоки, которые заблокированы в Wait() или WaitAsync().}
            });

        }

    }
}
