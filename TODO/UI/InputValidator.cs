namespace TODO.UI
{
    /// <summary>
    /// Обработчик консольного ввода в какие-либо типы.
    /// </summary>
    public static class InputValidator
    {
        /// <summary>
        /// Возвращает числовое значение в диапазоне (включительно).
        /// </summary>
        /// <param name="startRange">Начало числового диапазона.</param>
        /// <param name="endRange">Конец числового диапазона.</param>
        /// <returns>Значение в диапазоне (включительно).</returns>
        public static int GetNumberInRange(int startRange, int endRange)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(startRange, endRange);

            do
            {
                if (int.TryParse(Console.ReadLine(), out int number))
                {
                    // Проверяем, что значение находится в диапазоне.
                    if (number >= startRange && number <= endRange)
                    {
                        return number;
                    }

                    Console.Write("Значение находится вне диапазона! Введите снова: ");
                }
                else
                {
                    Console.Write("Ввод не является целочисленным! Введите снова: ");
                }
            } while (true);
        }

        /// <summary>
        /// Возвращает индекс задачи, исходя из коллекции.
        /// </summary>
        /// <param name="tasks">Инкапсулированная коллекция задач.</param>
        /// <returns>Индекс задачи.</returns>
        public static int GetIndex<T>(IReadOnlyList<T> tasks) => GetNumberInRange(1, tasks.Count) - 1;

        /// <summary>
        /// Возвращает значение перечисления или значение по умолчанию.
        /// </summary>
        /// <typeparam name="TEnum">Значимый тип, являющийся перечислением.</typeparam>
        /// <param name="defaultValue">Значение типа по умолчанию.</param>
        /// <returns>Значение перечисления.</returns>
        public static TEnum GetEnumOrDefault<TEnum>(TEnum defaultValue) where TEnum : struct, Enum
        {
            do
            {
                string? line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    return defaultValue;
                }

                if (byte.TryParse(line, out byte number) && Enum.IsDefined(typeof(TEnum), number))
                {
                    return (TEnum)Enum.ToObject(typeof(TEnum), number);
                }

                Console.Write("Введённое значение не является корректным! Введите снова: ");
            } while (true);
        }

        /// <summary>
        /// Возвращает значение перечисления для выбора в меню.
        /// </summary>
        /// <param name="startRange">Начало числового диапазона.</param>
        /// <param name="endRange">Конец числового диапазона.</param>
        /// <returns>Значение перечисления.</returns>
        public static TChoice GetMenuChoice<TChoice>(byte startRange, byte endRange) where TChoice : struct, Enum
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(startRange, endRange);

            do
            {
                byte choice = (byte)GetNumberInRange(startRange, endRange);
                if (Enum.IsDefined(typeof(TChoice), choice))
                {
                    return (TChoice)Enum.ToObject(typeof(TChoice), choice);
                }

                Console.Write("Введённое действие не является корректным! Введите снова: ");
            } while (true);   
        }

        /// <summary>
        /// Возвращает строку или значение по умолчанию.
        /// </summary>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>ЗСтрока или значение по умолчанию.</returns>
        public static string? GetStringOrDefault(string? defaultValue)
        {
            string? line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
            {
                return defaultValue;
            }

            return line;
        }

        /// <summary>
        /// Возвращает наименование задачи.
        /// </summary>
        /// <returns>Наименование задачи.</returns>
        public static string GetTitle()
        {
            do
            {
                string? title = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(title))
                {
                    return title;
                }

                Console.Write("Наименование задачи не может быть пустым! Попробуйте снова: ");
            } while (true);
        }

        /// <summary>
        /// Проверяет и возвращает, согласен ли пользователь или нет.
        /// </summary>
        /// <returns>Логическое значение при согласии.</returns>
        public static bool IsAgreement()
                           => GetStringOrDefault(default)?.Trim().ToLower() is "y" or "yes" or "д" or "да";
    }
}