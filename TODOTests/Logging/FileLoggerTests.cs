using TODO.Logging;

namespace TODOTests.Logging
{
    public class FileLoggerTests
    {
        [Fact]
        public void Create_NullPath_ThrowsArgumentNullException()
                    => Assert.Throws<ArgumentNullException>(() => new FileLogger(null!));

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void Create_EmptyPath_ThrowsArgumentException(string path)
                    => Assert.Throws<ArgumentException>(() => new FileLogger(path));
    }
}