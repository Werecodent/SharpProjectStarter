using System.Globalization;

namespace Werecodent.SharpProjectStarter.Library.MSTest.Tests;

[TestClass]
public sealed class TextCheckerTests() : AutoTester(typeof(TextChecker))
{
    [TestMethod]
    public Task Tester_CheckTestStack()
    {
        return Tools.Tester.PreventsNullRefExceptionAsync(
            typeof(TextChecker),
            TestContext!.CancellationToken
        );
    }

    [TestMethod]
    public void IsOnlyNumbersAndLetters_MatchesNumbers()
    {
        int value = Math.Abs(Tools.Randomizer.Create<int>());
        TextChecker
            .IsOnlyNumbersAndLetters(value.ToString(CultureInfo.InvariantCulture))
            .Assert()
            .Is(true);
    }

    [TestMethod]
    public void IsOnlyNumbersAndLetters_MatchesText()
    {
        TextChecker.IsOnlyNumbersAndLetters("message").Assert().Is(true);
    }

    [TestMethod]
    public void IsOnlyNumbersAndLetters_NotMatchesSymbols()
    {
        TextChecker.IsOnlyNumbersAndLetters("$test").Assert().Is(false);
    }
}
