namespace Werecodent.SharpProjectStarter.Library;

/// <summary>Verifies string contents.</summary>
public static class TextChecker
{
    /// <summary>Verifies input only has numbers and letters.</summary>
    /// <param name="input">String to check.</param>
    /// <returns>True if valid; false otherwise.</returns>
    public static bool IsOnlyNumbersAndLetters(string input)
    {
        if (input.Length > 0)
        {
            return input.All(char.IsLetterOrDigit);
        }
        else
        {
            return true;
        }
    }
}
