using System.Globalization;

namespace Werecodent.SharpProjectStarter.Library.NUnit.Tests;

[TestFixture]
public sealed class TextCheckerTests() : AutoTester(typeof(TextChecker))
{
    [Test]
    public static void IsOnlyNumbersAndLetters_MatchesNumbers()
    {
        int value = Math.Abs(Tools.Randomizer.Create<int>());
        TextChecker
            .IsOnlyNumbersAndLetters(value.ToString(CultureInfo.InvariantCulture))
            .Assert()
            .Is(true);
    }

    [Test]
    public static void IsOnlyNumbersAndLetters_MatchesText()
    {
        TextChecker.IsOnlyNumbersAndLetters("message").Assert().Is(true);
    }

    [Test]
    public static void IsOnlyNumbersAndLetters_NotMatchesSymbols()
    {
        TextChecker.IsOnlyNumbersAndLetters("$test").Assert().Is(false);
    }
}
