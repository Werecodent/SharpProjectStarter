using System.Reflection;

namespace Werecodent.SharpProjectStarter.Library.NUnit.Tests;

[TestFixture]
public sealed class LibraryTests : AssemblyTester
{
    protected override Assembly CodeAssembly { get; } = typeof(TextChecker).Assembly;
}
