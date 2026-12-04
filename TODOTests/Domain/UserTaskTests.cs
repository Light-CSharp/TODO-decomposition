using TODO.Domain;

namespace TODOTests.Domain
{
    public class UserTaskTest
    {
        [Fact]
        public void Create_HasDefaultValues()
        {
            UserTask userTask = new("1");

            Assert.Null(userTask.Description);
            Assert.Equal(Priority.Normal, userTask.Priority);
            Assert.Equal(Status.Created, userTask.Status);
        }

        [Fact]
        public void Create_Correctly()
        {
            UserTask userTask = new("4", "", Priority.High, Status.InProgress);

            Assert.Equal("4", userTask.Title);
            Assert.Equal("", userTask.Description);
            Assert.Equal(Priority.High, userTask.Priority);
            Assert.Equal(Status.InProgress, userTask.Status);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Create_IncorrectTitle_Throws(string? value)
                           => Assert.Throws<ArgumentException>(() => new UserTask(value!));

        [Fact]
        public void Change_Correctly()
        {
            UserTask task = new("1");

            task.Change("2", "Test", Priority.High, Status.InProgress);

            Assert.Equal("2", task.Title);
            Assert.Equal("Test", task.Description);
            Assert.Equal(Priority.High, task.Priority);
            Assert.Equal(Status.InProgress, task.Status);
        }
    }
}