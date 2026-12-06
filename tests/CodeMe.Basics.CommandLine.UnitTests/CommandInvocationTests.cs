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
        var exitCode = new RootCommand { command }
            .Parse("no-args")
            .Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("NoArgs");
        exitCode.Should().Be(0);
    }

    [Fact]
    public void StringArg_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.StringArg));

        // Act
        var exitCode = new RootCommand { command }.Parse("string-arg \"Hello, world!\"").Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("Hello, world!");
        exitCode.Should().Be(0);
    }

    [Fact]
    public void ReturnInt32_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.ReturnInt32));

        // Act
        var exitCode = new RootCommand { command }.Parse("return-int-32 123").Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("123");
        exitCode.Should().Be(123);
    }

    [Fact]
    public void ArrayOption_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.ArrayOption));

        // Act
        var exitCode = new RootCommand { command }.Parse("array-option --args a --args b --args c").Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("a; b; c");
        exitCode.Should().Be(0);
    }

    [Fact]
    public void DtoOption_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.DtoOption));

        // Act
        var exitCode = new RootCommand { command }.Parse("dto-option --is-enabled true").Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("True");
        exitCode.Should().Be(0);
    }
}