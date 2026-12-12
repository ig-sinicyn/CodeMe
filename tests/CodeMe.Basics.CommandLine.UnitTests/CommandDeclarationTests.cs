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

    [Fact]
    public void Int32Arg_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.ReturnInt32));

        // Assert
        new TestCommand(command).Should().BeEquivalentTo(
            new TestCommand(
                "return-int-32",
                "Returns passed value",
                Args:
                [
                    new TestArg(
                        "--arg",
                        typeof(int),
                        "Value to return")
                ]));
    }

    [Fact]
    public void ArrayOption_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.ArrayOption));

        // Assert
        new TestCommand(command).Should().BeEquivalentTo(
            new TestCommand(
                "array-option",
                Options:
                [
                    new TestOption(
                        "--args",
                        typeof(string[]),
                        IsOptional: true)
                ]));
    }

    [Fact]
    public void DtoOption_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.DtoOption));

        // Assert
        new TestCommand(command).Should().BeEquivalentTo(
            new TestCommand(
                "dto-option",
                Options:
                [
                    new TestOption(
                        "--is-enabled",
                        typeof(bool?),
                        IsOptional: true)
                ]));
    }

    [Fact]
    public void RecordOption_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.RecordOption));

        // Assert
        new TestCommand(command).Should().BeEquivalentTo(
            new TestCommand(
                "record-option",
                Args:
                [
                    new TestArg(
                        "--expire",
                        typeof(DateTime),
                        IsOptional: true,
                        DefaultValue: new DateTime(2022, 12, 11))
                ]));
    }

    [Fact]
    public void CompositeOption_Ok()
    {
        // Arrange
        var command = TestCommands.CreateCommand(nameof(TestCommands.Composite));

        // Assert
        new TestCommand(command).Should().BeEquivalentTo(
            new TestCommand(
                "composite",
                Args:
                [
                    new TestArg(
                        "--expire",
                        typeof(DateTime),
                        IsOptional: true,
                        DefaultValue: new DateTime(2022, 12, 11))
                ],
                Options:
                [
                    new TestOption(
                        "--value",
                        typeof(string),
                        IsOptional: false),
                    new TestOption(
                        "--is-enabled",
                        typeof(bool?),
                        IsOptional: true)
                ]),
            opt => opt.WithStrictOrdering());
    }
}