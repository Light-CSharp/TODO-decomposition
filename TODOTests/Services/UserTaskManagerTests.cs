using TODO.Domain;
using TODO.Logging;
using TODO.Repositories;
using TODO.Services;

namespace TODOTests.Services
{
    public class UserTaskManagerTests
    {
        private static UserTaskManager CreateTaskManager()
                                       => new(new UserTaskRepository(), new NullILogger());

        [Fact]
        public void Add_IncreaseTasksCount()
        {
            UserTaskManager taskManager = CreateTaskManager();
            int initialCount = taskManager.GetAll().Count;

            taskManager.Add("1");

            Assert.Equal(initialCount + 1, taskManager.GetAll().Count);
        }

        [Fact]
        public void Remove_DecreaseTasksCount()
        {
            UserTaskManager taskManager = CreateTaskManager();
            taskManager.Add("1");
            taskManager.Add("2");
            taskManager.Add("3");

            UserTask exceptedTask = taskManager.GetAll()[1];
            int initialCount = taskManager.GetAll().Count;

            taskManager.Remove(initialCount - 2);

            Assert.Equal(initialCount - 1, taskManager.GetAll().Count);
            Assert.DoesNotContain(exceptedTask, taskManager.GetAll());
        }

        [Fact]
        public void FindByIndex_ReturnsCorrectly()
        {
            UserTaskManager taskManager = CreateTaskManager();
            taskManager.Add("1");
            taskManager.Add("2");
            taskManager.Add("3");

            UserTask expectedTask = taskManager.GetAll()[1];

            int index = taskManager.GetAll().Count - 2;
            Assert.Same(expectedTask, taskManager.FindByIndex(index));
        }

        [Theory]
        [InlineData(2)]
        [InlineData(1)]
        [InlineData(-1)]
        public void FindByIndex_IncorrectIndex_ReturnsNull(int index)
        {
            UserTaskManager taskManager = CreateTaskManager();
            taskManager.Add("1");

            Assert.Null(taskManager.FindByIndex(index));
        }

        [Fact]
        public void GetFilteredTasks_ReturnsCorrectly()
        {
            UserTaskManager taskManager = CreateTaskManager();
            taskManager.Add("1");
            taskManager.Add("2", priority: Priority.High);
            taskManager.Add("3", priority: Priority.High);

            IEnumerable<UserTask> tasks = taskManager.GetFilteredTasks(x => x.Priority is Priority.High);
            Assert.Equal(["2", "3"], tasks.Select(x => x.Title));
        }

        [Fact]
        public void GetFilteredTasks_NoneMatch_ReturnsEmpty()
        {
            UserTaskManager taskManager = CreateTaskManager();
            taskManager.Add("1");

            Assert.Empty(taskManager.GetFilteredTasks(x => x.Priority is Priority.High));
        }

        [Fact]
        public void GetSortedTasks_ReturnsCorrectly()
        {
            UserTaskManager taskManager = CreateTaskManager();
            taskManager.Add("1", priority: Priority.Low, status: Status.Created);
            taskManager.Add("2", priority: Priority.Normal, status: Status.InProgress);
            taskManager.Add("3", priority: Priority.High, status: Status.Completed);

            Assert.Equal(["1", "2", "3"], taskManager.GetSortedTasks(x => x.Priority, SortDirection.Ascending).Select(x => x.Title));
            Assert.Equal(["1", "2", "3"], taskManager.GetSortedTasks(x => x.Status, SortDirection.Ascending).Select(x => x.Title));

            Assert.Equal(["3", "2", "1"], taskManager.GetSortedTasks(x => x.Priority, SortDirection.Descending).Select(x => x.Title));
            Assert.Equal(["3", "2", "1"], taskManager.GetSortedTasks(x => x.Status, SortDirection.Descending).Select(x => x.Title));
        }
    }
}