using System.Reflection;

namespace Werecodent.SharpProjectStarter.Library.MSTest.Tests;

[TestClass]
public sealed class LibraryTests : AssemblyTester
{
    protected override Assembly CodeAssembly { get; } = typeof(TextChecker).Assembly;
}
