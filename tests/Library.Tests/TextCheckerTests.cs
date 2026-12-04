using System.Globalization;
using Xunit;

namespace Werecodent.SharpProjectStarter.Library.Tests;

public sealed class TextCheckerTests() : AutoTester(typeof(TextChecker))
{
    [Fact]
    internal static Task Tester_CheckTestStack()
    {
        return Tools.Tester.PreventsNullRefExceptionAsync(
            typeof(TextChecker),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    internal static void IsOnlyNumbersAndLetters_MatchesNumbers()
    {
        int value = Math.Abs(Tools.Randomizer.Create<int>());
        TextChecker
            .IsOnlyNumbersAndLetters(value.ToString(CultureInfo.InvariantCulture))
            .Assert()
            .Is(true);
    }

    [Fact]
    internal static void IsOnlyNumbersAndLetters_MatchesText()
    {
        TextChecker.IsOnlyNumbersAndLetters("message").Assert().Is(true);
    }

    [Fact]
    internal static void IsOnlyNumbersAndLetters_NotMatchesSymbols()
    {
        TextChecker.IsOnlyNumbersAndLetters("$test").Assert().Is(false);
    }
}
