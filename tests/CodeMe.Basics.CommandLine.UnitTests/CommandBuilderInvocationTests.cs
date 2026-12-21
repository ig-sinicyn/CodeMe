namespace CodeMe.Basics.CommandLine.UnitTests;

public class CommandBuilderInvocationTests
{
    [Fact]
    public void SimpleDelegate_ShouldBeExpected()
    {
        // Arrange
        var captured = 0;
        var builder = new CommandBuilder()
            .MapRoot(([CommandOption("description")] int count) => captured = count);

        // Act
        var command = builder.Build();
        command.Parse("--count 42").Invoke();

        // Assert
        captured.Should().Be(42);
    }
}