using TODO.TasksService.Domain;
using TODO.TasksService.Interfaces;
using TODO.TasksService.Repositories;
using TODO.TasksService.Services;
using TODO.TasksService.Tests.TestDoubles;

namespace TODO.TasksService.Tests.Services
{
    public class UserTaskManagerTests
    {
        private static (UserTaskManager Manager, RecordingLogger Logger) Create()
        {
            RecordingLogger logger = new();
            return (new UserTaskManager(new UserTaskRepository(), logger), logger);
        }

        private static UserTask AddTask(UserTaskManager manager, string title,
                                        Priority priority = Priority.Normal,
                                        Status status = Status.Created)
                                        => manager.Add(title, null, priority, status);

        private static IReadOnlyList<UserTask> GetAll(UserTaskManager manager)
                                        => manager.Get(null, null, null, SortDirection.Ascending);

        [Fact]
        public void Add_IncreaseTasksCount()
        {
            (UserTaskManager manager, _) = Create();
            int initialCount = GetAll(manager).Count;

            AddTask(manager, "1");

            Assert.Equal(initialCount + 1, GetAll(manager).Count);
        }

        [Fact]
        public void Add_ReturnsCreatedTask()
        {
            (UserTaskManager manager, _) = Create();

            UserTask task = manager.Add("1", "Описание", Priority.High, Status.InProgress);

            Assert.Equal("1", task.Title);
            Assert.Equal("Описание", task.Description);
            Assert.Equal(Priority.High, task.Priority);
            Assert.Equal(Status.InProgress, task.Status);
            Assert.Same(task, manager.FindById(task.Id));
        }

        [Fact]
        public void Add_LogsInformation()
        {
            (UserTaskManager manager, RecordingLogger logger) = Create();

            AddTask(manager, "1");

            Assert.Equal(("Добавлена задача: 1", LogLevel.Information), Assert.Single(logger.Entries));
        }

        [Fact]
        public void Remove_ExistingId_ReturnsTrueAndRemovesTask()
        {
            (UserTaskManager manager, RecordingLogger logger) = Create();
            AddTask(manager, "1");
            UserTask task2 = AddTask(manager, "2");
            AddTask(manager, "3");

            bool removed = manager.Remove(task2.Id);

            Assert.True(removed);
            Assert.Equal(2, GetAll(manager).Count);
            Assert.DoesNotContain(task2, GetAll(manager));
            Assert.Equal("Удалена задача: 2", logger.Entries[^1].Message);
        }

        [Fact]
        public void Remove_UnknownId_ReturnsFalseAndDoesNotLog()
        {
            (UserTaskManager manager, RecordingLogger logger) = Create();
            AddTask(manager, "1");
            int logsBefore = logger.Entries.Count;

            bool removed = manager.Remove(Guid.NewGuid());

            Assert.False(removed);
            Assert.Single(GetAll(manager));
            Assert.Equal(logsBefore, logger.Entries.Count);
        }

        [Fact]
        public void FindById_ReturnsCorrectly()
        {
            (UserTaskManager manager, _) = Create();
            AddTask(manager, "1");
            UserTask expectedTask = AddTask(manager, "2");

            Assert.Same(expectedTask, manager.FindById(expectedTask.Id));
        }

        [Fact]
        public void FindById_UnknownId_ReturnsNull()
        {
            (UserTaskManager manager, _) = Create();
            AddTask(manager, "1");

            Assert.Null(manager.FindById(Guid.NewGuid()));
        }

        [Fact]
        public void Update_ExistingId_ChangesTaskAndLogs()
        {
            (UserTaskManager manager, RecordingLogger logger) = Create();
            UserTask task = AddTask(manager, "1");

            UserTask? updated = manager.Update(task.Id, "2", "Test", Priority.High, Status.Completed);

            Assert.Same(task, updated);
            Assert.Equal("2", task.Title);
            Assert.Equal("Test", task.Description);
            Assert.Equal(Priority.High, task.Priority);
            Assert.Equal(Status.Completed, task.Status);
            Assert.Equal("Изменена задача: 2", logger.Entries[^1].Message);
        }

        [Fact]
        public void Update_UnknownId_ReturnsNull()
        {
            (UserTaskManager manager, _) = Create();
            AddTask(manager, "1");

            Assert.Null(manager.Update(Guid.NewGuid(), "2", null, Priority.Normal, Status.Created));
        }

        [Fact]
        public void Get_FilterByPriority_ReturnsCorrectly()
        {
            (UserTaskManager manager, _) = Create();
            AddTask(manager, "1");
            AddTask(manager, "2", Priority.High);
            AddTask(manager, "3", Priority.High);

            IEnumerable<UserTask> tasks = manager.Get(Priority.High, null, null, SortDirection.Ascending);

            Assert.Equal(["2", "3"], tasks.Select(x => x.Title));
        }

        [Fact]
        public void Get_FilterByStatus_ReturnsCorrectly()
        {
            (UserTaskManager manager, _) = Create();
            AddTask(manager, "1");
            AddTask(manager, "2", status: Status.Completed);

            IEnumerable<UserTask> tasks = manager.Get(null, Status.Completed, null, SortDirection.Ascending);

            Assert.Equal(["2"], tasks.Select(x => x.Title));
        }

        [Fact]
        public void Get_FilterByPriorityAndStatus_AppliesBoth()
        {
            (UserTaskManager manager, _) = Create();
            AddTask(manager, "1", Priority.High, Status.Created);
            AddTask(manager, "2", Priority.High, Status.Completed);
            AddTask(manager, "3", Priority.Low, Status.Completed);

            IEnumerable<UserTask> tasks = manager.Get(Priority.High, Status.Completed, null, SortDirection.Ascending);

            Assert.Equal(["2"], tasks.Select(x => x.Title));
        }

        [Fact]
        public void Get_NoneMatch_ReturnsEmpty()
        {
            (UserTaskManager manager, _) = Create();
            AddTask(manager, "1");

            Assert.Empty(manager.Get(Priority.High, null, null, SortDirection.Ascending));
        }

        [Fact]
        public void Get_WithoutSortField_KeepsInsertionOrder()
        {
            (UserTaskManager manager, _) = Create();
            AddTask(manager, "b");
            AddTask(manager, "a");
            AddTask(manager, "c");

            Assert.Equal(["b", "a", "c"],
                         manager.Get(null, null, null, SortDirection.Descending).Select(x => x.Title));
        }

        [Fact]
        public void Get_SortedByPriorityAndStatus_ReturnsCorrectly()
        {
            (UserTaskManager manager, _) = Create();
            AddTask(manager, "1", Priority.Low, Status.Created);
            AddTask(manager, "2", Priority.Normal, Status.InProgress);
            AddTask(manager, "3", Priority.High, Status.Completed);

            Assert.Equal(["1", "2", "3"],
                         manager.Get(null, null, SortField.Priority, SortDirection.Ascending).Select(x => x.Title));
            Assert.Equal(["1", "2", "3"],
                         manager.Get(null, null, SortField.Status, SortDirection.Ascending).Select(x => x.Title));

            Assert.Equal(["3", "2", "1"],
                         manager.Get(null, null, SortField.Priority, SortDirection.Descending).Select(x => x.Title));
            Assert.Equal(["3", "2", "1"],
                         manager.Get(null, null, SortField.Status, SortDirection.Descending).Select(x => x.Title));
        }

        [Fact]
        public void Get_SortedByTitle_ReturnsCorrectly()
        {
            (UserTaskManager manager, _) = Create();
            AddTask(manager, "b");
            AddTask(manager, "a");
            AddTask(manager, "c");

            Assert.Equal(["a", "b", "c"],
                         manager.Get(null, null, SortField.Title, SortDirection.Ascending).Select(x => x.Title));
            Assert.Equal(["c", "b", "a"],
                         manager.Get(null, null, SortField.Title, SortDirection.Descending).Select(x => x.Title));
        }
    }
}
