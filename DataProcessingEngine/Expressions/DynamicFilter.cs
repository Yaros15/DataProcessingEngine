using System.Linq.Expressions;

namespace DataProcessingEngine.Expressions
{
    public class DynamicFilter<T>
    {

        // Пользователь говорит: "Age > 30" (строка), а мы создаем Expression<Func<T, bool>>
        public static Expression<Func<T, bool>> BuildPredicate(string propertyName, string operation, object value)
        {
            // 1. Создаём параметр лямбды: (T param и именем "param" для отладки)
            var parameter = Expression.Parameter(typeof(T), "param");
            // 2. Формируем выражение доступа к свойству: param.PropertyName
            var property = Expression.Property(parameter, propertyName);
            // 3. Приводим входящее значение к точному типу свойства и оборачиваем в константу
            // Convert.ChangeType работает для типов, реализующих IConvertible (int, string, DateTime и т.д.)
            var constant = Expression.Constant(Convert.ChangeType(value, property.Type));

            // 4. Строим дерево сравнения в зависимости от переданного оператора
            Expression comparison = operation switch
            {
                ">" => Expression.GreaterThan(property, constant),
                "<" => Expression.LessThan(property, constant),
                "==" => Expression.Equal(property, constant),
                "!=" => Expression.NotEqual(property, constant),
                _ => throw new NotSupportedException($"Операция '{operation}' не поддерживается")
            };

            // 5. Оборачиваем выражение сравнения в лямбду и указываем её тип
            // Итоговый вид: param => param.PropertyName [операция] значение
            return Expression.Lambda<Func<T, bool>>(comparison, parameter);

        }
    }
}
