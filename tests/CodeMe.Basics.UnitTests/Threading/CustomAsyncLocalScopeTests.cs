using System.Diagnostics.CodeAnalysis;
using CodeMe.Basics.Threading;

namespace CodeMe.Basics.UnitTests.Threading;

public class CustomAsyncLocalScopeTests
{
    [Fact]
    public void EmptyScope_ShouldBeNull()
    {
        // Arrange
        var context = new ResourceManager();

        // Assert
        context.Current.Should().BeNull();
    }

    [Fact]
    public async Task Scope_BeginDispose_ShouldBeExpected()
    {
        // Arrange
        var context = new ResourceManager();

        // Act
        string? inScope;
        var before = context.Current;
        await using (await context.BeginScopeAsync("Hello!"))
        {
            inScope = context.Current;
        }

        var after = context.Current;

        // Assert
        before.Should().BeNull();
        inScope.Should().Be("Hello!");
        after.Should().BeNull();
    }

    private sealed class ResourceScope : IAsyncDisposable
    {
        internal required IDisposable? Scope { get; init; }

        public required string Value { get; set; }

        public ValueTask DisposeAsync()
        {
            Scope?.Dispose();
            return DisposeCoreAsync();
        }

        private async ValueTask DisposeCoreAsync()
        {
            await Task.Delay(1);
            Value = null!;
        }
    }

    private sealed class ResourceManager
    {
        private readonly ScopedAsyncLocal<string> _context = new(validateDisposeOrder: true);

        public string Current
        {
            [return: MaybeNull] get => _context.Current;
        }

        public ValueTask<ResourceScope> BeginScopeAsync(string value) => _context.BeginCustomScopeAsync(
            async () =>
            {
                await Task.Delay(1);
                return value;
            },
            static scope => new ResourceScope
            {
                Value = scope.Value,
                Scope = scope
            });
    }
}