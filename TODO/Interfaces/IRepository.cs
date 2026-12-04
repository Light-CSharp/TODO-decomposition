namespace TODO.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория, описывающий контракт хранилища.
    /// </summary>
    /// <typeparam name="T">Только ссылочный тип.</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Возвращает инкапсулированный доступ к списку сущностей.
        /// </summary>
        /// <returns>Инкапсулированный список сущностей.</returns>
        IReadOnlyList<T> GetAll();

        /// <summary>
        /// Добавляет сущность в репозиторий.
        /// </summary>
        /// <param name="entity">Поступающая сущность.</param>
        void Add(T entity);

        /// <summary>
        /// Удаляет сущность из репозитория.
        /// </summary>
        /// <param name="index">Индекс сущности в репозитории.</param>
        void Remove(int index);

        /// <summary>
        /// Находит и возвращает сущность из репозитория.
        /// </summary>
        /// <param name="index">Индекс сущности в репозитории.</param>
        /// <returns>Сущность из репозитория, может быть null.</returns>
        T? FindByIndex(int index);
    }
}