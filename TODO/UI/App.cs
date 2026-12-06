using TODO.Menus;
using TODO.Services;

namespace TODO.UI
{
    /// <summary>
    /// Вызывает UI.
    /// </summary>
    /// <param name="manager">Менеджер пользовательских задач.</param>
    public class App(TaskServiceClient manager)
    {
        private readonly MainMenu main = new(manager);

        /// <summary>
        /// Начинает вызов UI, обращаясь к основному меню.
        /// </summary>
        public void Run() => main.Run();
    }
}