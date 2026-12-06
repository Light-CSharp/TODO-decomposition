using TODO.TasksService.Domain;
using TODO.TasksService.Repositories;

namespace TODO.TasksService.Tests.Repositories
{
    public class UserTaskRepositoryTests
    {
        [Fact]
        public void Add_IncreaseTasksCount()
        {
            UserTaskRepository taskRepository = new();
            int initialCount = taskRepository.GetAll().Count;

            taskRepository.Add(new UserTask("1"));

            Assert.Equal(initialCount + 1, taskRepository.GetAll().Count);
        }

        [Fact]
        public void Remove_ExistingId_RemovesTaskAndReturnsTrue()
        {
            UserTaskRepository taskRepository = new();
            UserTask task1 = new("1");
            UserTask task2 = new("2");
            UserTask task3 = new("3");

            taskRepository.Add(task1);
            taskRepository.Add(task2);
            taskRepository.Add(task3);

            bool removed = taskRepository.Remove(task2.Id);

            Assert.True(removed);
            Assert.Equal(2, taskRepository.GetAll().Count);
            Assert.DoesNotContain(task2, taskRepository.GetAll());
        }

        [Fact]
        public void Remove_UnknownId_ReturnsFalse()
        {
            UserTaskRepository taskRepository = new();
            taskRepository.Add(new UserTask("1"));

            bool removed = taskRepository.Remove(Guid.NewGuid());

            Assert.False(removed);
            Assert.Single(taskRepository.GetAll());
        }

        [Fact]
        public void FindById_ReturnsCorrectly()
        {
            UserTaskRepository taskRepository = new();
            UserTask task1 = new("1");
            UserTask task2 = new("2");

            taskRepository.Add(task1);
            taskRepository.Add(task2);

            Assert.Same(task2, taskRepository.FindById(task2.Id));
        }

        [Fact]
        public void FindById_UnknownId_ReturnsNull()
        {
            UserTaskRepository taskRepository = new();
            taskRepository.Add(new UserTask("1"));

            Assert.Null(taskRepository.FindById(Guid.NewGuid()));
        }

        [Fact]
        public void GetAll_ReturnsSnapshot()
        {
            UserTaskRepository taskRepository = new();
            taskRepository.Add(new UserTask("1"));

            IReadOnlyList<UserTask> snapshot = taskRepository.GetAll();
            taskRepository.Add(new UserTask("2"));

            Assert.Single(snapshot);
        }
    }
}
