using System.CommandLine;
using CodeMe.Basics.CommandLine.UnitTests.Infrastructure;

namespace CodeMe.Basics.CommandLine.UnitTests;

public class CommandInvocationTests
{
    [Fact]
    public void NoArgs_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.NoArgs));

        // Act
        new RootCommand { command }
            .Parse("no-args")
            .Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("NoArgs");
    }

    [Fact]
    public void StringArg_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.StringArg));

        // Act
        new RootCommand { command }.Parse("string-arg \"Hello, world!\"").Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("Hello, world!");
    }
}