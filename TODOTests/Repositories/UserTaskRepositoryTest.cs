using TODO.Domain;
using TODO.Repositories;

namespace TODOTests.Repositories
{
    public class UserTaskRepositoryTest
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
        public void Remove_DecreaseTasksCount()
        {
            UserTaskRepository taskRepository = new();
            UserTask task1 = new("1");
            UserTask task2 = new("2");
            UserTask task3 = new("3");

            taskRepository.Add(task1);
            taskRepository.Add(task2);
            taskRepository.Add(task3);

            int initialCount = taskRepository.GetAll().Count;

            taskRepository.Remove(initialCount - 2);

            Assert.Equal(initialCount - 1, taskRepository.GetAll().Count);
            Assert.DoesNotContain(task2, taskRepository.GetAll());
        }

        [Theory]
        [InlineData(2)]
        [InlineData(1)]
        [InlineData(-1)]
        public void Remove_IncorrectIndex_Throws(int index)
        {
            UserTaskRepository taskRepository = new();
            taskRepository.Add(new UserTask("1"));

            Assert.Throws<ArgumentOutOfRangeException>(() => taskRepository.Remove(index));
        }

        [Fact]
        public void FindByIndex_ReturnsCorrectly()
        {
            UserTaskRepository taskRepository = new();
            UserTask task1 = new("1");
            UserTask task2 = new("2");
            UserTask task3 = new("3");

            taskRepository.Add(task1);
            taskRepository.Add(task2);
            taskRepository.Add(task3);

            int index = taskRepository.GetAll().Count - 2;
            Assert.Same(task2, taskRepository.FindByIndex(index));
        }

        [Theory]
        [InlineData(2)]
        [InlineData(1)]
        [InlineData(-1)]
        public void FindByIndex_IncorrectIndex_ReturnsNull(int index)
        {
            UserTaskRepository taskRepository = new();
            taskRepository.Add(new UserTask("1"));

            Assert.Null(taskRepository.FindByIndex(index));
        }
    }
}