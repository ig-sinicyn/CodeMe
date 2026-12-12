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
        var command = TestCommands.CreateRootCommand(nameof(TestCommands.StringArg));

        // Act
        var exitCode = command.Parse("\"Hello, world!\"").Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("Hello, world!");
        exitCode.Should().Be(0);
    }

    [Fact]
    public void ReturnInt32_Ok()
    {
        // Arrange
        var command = TestCommands.CreateRootCommand(nameof(TestCommands.ReturnInt32));

        // Act
        var exitCode = command.Parse("123").Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("123");
        exitCode.Should().Be(123);
    }

    [Fact]
    public void ArrayOption_Ok()
    {
        // Arrange
        var command = TestCommands.CreateRootCommand(nameof(TestCommands.ArrayOption));

        // Act
        var exitCode = command.Parse("--args a --args b --args c").Invoke();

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
        var exitCode = new RootCommand { command }.Parse("dto-option --is-enabled").Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("True");
        exitCode.Should().Be(0);
    }

    [Fact]
    public void RecordOption_Ok()
    {
        // Arrange
        var command = TestCommands.CreateRootCommand(nameof(TestCommands.RecordOption));

        // Act
        var exitCode = command.Parse("2022-11-12").Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("2022-11-12T00:00:00");
        exitCode.Should().Be(0);
    }

    [Fact]
    public void Composite_Ok()
    {
        // Arrange
        var command = TestCommands.CreateRootCommand(nameof(TestCommands.Composite));

        // Act
        var exitCode = command.Parse("2022-11-12 --is-enabled --value 123").Invoke();

        // Assert
        TestCommands.LastCommandResult.Should().Be("123: 2022-11-12T00:00:00 (True)");
        exitCode.Should().Be(0);
    }

    [Fact]
    public async Task ReturnTaskInt32_Ok()
    {
        // Arrange
        var command = TestCommands.CreateRootCommand(nameof(TestCommands.ReturnTaskInt32));

        // Act
        var exitCode = await command.Parse("1234").InvokeAsync();

        // Assert
        TestCommands.LastCommandResult.Should().Be("1234");
        exitCode.Should().Be(1234);
    }

    [Fact]
    public async Task ReturnValueTask_Ok()
    {
        // Arrange
        var command = TestCommands.CreateRootCommand(nameof(TestCommands.ReturnValueTask));

        // Act
        var exitCode = await command.Parse("1234").InvokeAsync();

        // Assert
        TestCommands.LastCommandResult.Should().Be("1234");
        exitCode.Should().Be(0);
    }
}