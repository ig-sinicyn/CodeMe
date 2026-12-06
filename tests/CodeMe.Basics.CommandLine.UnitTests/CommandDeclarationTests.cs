using CodeMe.Basics.CommandLine.UnitTests.Infrastructure;

namespace CodeMe.Basics.CommandLine.UnitTests;

public class CommandDeclarationTests
{
    [Fact]
    public void NoArgs_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.NoArgs));

        // Assert
        new TestCommand(command).Should().BeEquivalentTo(
            new TestCommand("no-args"));
    }

    [Fact]
    public void StringArg_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.StringArg));

        // Assert
        new TestCommand(command).Should().BeEquivalentTo(
            new TestCommand(
                "string-arg",
                Args: [new TestArg("--arg", typeof(string))]));
    }
}