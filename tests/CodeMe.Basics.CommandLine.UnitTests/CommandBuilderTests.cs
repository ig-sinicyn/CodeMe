using System.CommandLine;
using CodeMe.Basics.CommandLine.UnitTests.Infrastructure;

namespace CodeMe.Basics.CommandLine.UnitTests;

public class CommandBuilderDeclarationTests
{
    [Fact]
    public void SimpleDelegate_ShouldBeExpected()
    {
        // Arrange
        var builder = new CommandBuilder()
            .MapRoot(([CommandOption("description")] int count) => Console.WriteLine(count));

        // Act
        var command = builder.Build();

        // Assert
        new TestCommand(command).Should().BeEquivalentTo(
            new TestCommand(
                RootCommand.ExecutableName,
                Options: [new TestOption("--count", typeof(int), "description")]));
    }
}