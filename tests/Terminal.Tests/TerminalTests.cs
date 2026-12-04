using System.Reflection;

namespace Werecodent.SharpProjectStarter.Terminal.Tests;

public sealed class TerminalTests : AssemblyTester
{
    protected override Assembly CodeAssembly { get; } = typeof(Program).Assembly;
}
