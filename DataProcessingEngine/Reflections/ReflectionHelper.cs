using System.Reflection;

namespace DataProcessingEngine.Reflections
{
    public static class ReflectionHelper
    {

        public static string ToCsv<T>(T obj) 
        {
            //               возвращает массив всех публичных свойств экземпляра типа T
            var properties = typeof(T) // Получает объект System.Type для обобщённого типа T на этапе выполнения
                .GetProperties // Метод рефлексии, возвращающий PropertyInfo[] (метаданные свойств)
                (BindingFlags.Public // Включить только public-свойства
                | BindingFlags.Instance); // Включить только свойства экземпляра (без static)
            return string.Join // статический метод класса System.String, который объединяет элементы коллекции в одну строку, вставляя заданный разделитель между ними
                (",", properties.Select(p => p.GetValue(obj)?.ToString() ?? ""));

        }

        // Получение метаданных: имена свойств и их типы
        public static void PrintMetadata<T>()
        {
            Console.WriteLine($"\n=== Metadata for {typeof(T).Name} ===");
            foreach (var prop in typeof(T).GetProperties())
            {
                Console.WriteLine($"Property: {prop.Name}, Type: {prop.PropertyType.Name}, CanWrite: {prop.CanWrite}");
            }
        }

                                                    //Обязательное требование: у T должен быть public конструктор без параметров.
        public static T CreateFromDictionary <T>(Dictionary<string, object> values) where T : new()
        {
            T obj = new T();
            var type = typeof(T);
            foreach (var kvp in values)
            {
                var prop = type.GetProperty(kvp.Key);
                if (prop != null && prop.CanWrite)
                {
                    prop.SetValue(obj, Convert.ChangeType(kvp.Value, prop.PropertyType));
                }
            }

            return obj;

        }
                


    }
}
