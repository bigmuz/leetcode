
namespace LeetCode.Tests;

public class P125_ValidPalindromeTests
{
    [Theory]
    // Examples from the problem
    [InlineData("A man, a plan, a canal: Panama", true)]
    [InlineData("race a car", false)]
    [InlineData(" ", true)]
    // Single character
    [InlineData("a", true)]
    [InlineData("Z", true)]
    [InlineData("7", true)]
    // Two characters
    [InlineData("ab", false)]
    [InlineData("aa", true)]
    [InlineData("aA", true)]
    [InlineData("1a", false)]
    // Odd and even lengths
    [InlineData("aba", true)]
    [InlineData("abc", false)]
    [InlineData("abba", true)]
    [InlineData("abca", false)]
    // Case insensitivity
    [InlineData("RaceCar", true)]
    [InlineData("MadAm", true)]
    [InlineData("AbCd", false)]
    // Numbers
    [InlineData("12321", true)]
    [InlineData("12345", false)]
    [InlineData("1a1", true)]
    [InlineData("1a2", false)]
    [InlineData("A1b2B1a", true)]
    // Punctuation and whitespace are ignored
    [InlineData(".,!", true)]
    [InlineData("a,b,c,b,a", true)]
    [InlineData("ab@#ba", true)]
    [InlineData("ab@#ca", false)]
    [InlineData("a b a", true)]
    [InlineData("a b c", false)]
    // Mixed letters, numbers and symbols
    [InlineData("Madam, I'm Adam", true)]
    [InlineData("No 'x' in Nixon", true)]
    [InlineData("Was it a car or a cat I saw?", true)]
    [InlineData("0P", false)]
    public void IsPalindrome_ReturnsExpectedResult(string input, bool expected)
    {
        bool result = new P125.Solution().IsPalindrome(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsPalindrome_AllNonAlphanumeric_ReturnsTrue()
    {
        string input = "!@#$%^&*()_+-=[]{};':,.<>?/ ";

        Assert.True(new P125.Solution().IsPalindrome(input));
    }

    [Fact]
    public void IsPalindrome_MaxSize_AllSameCharacter_ReturnsTrue()
    {
        string input = new string('a', 200_000);

        Assert.True(new P125.Solution().IsPalindrome(input));
    }

    [Fact]
    public void IsPalindrome_MaxSize_MirroredString_ReturnsTrue()
    {
        string half = new string('a', 100_000);
        string input = half + half;

        Assert.True(new P125.Solution().IsPalindrome(input));
    }

    [Fact]
    public void IsPalindrome_MaxSize_MismatchAtEnd_ReturnsFalse()
    {
        string input = new string('a', 199_999) + "b";

        Assert.False(new P125.Solution().IsPalindrome(input));
    }

    [Fact]
    public void IsPalindrome_RandomStrings_MatchReference()
    {
        var rng = new Random(12345);
        var sol = new P125.Solution();

        for (int round = 0; round < 1000; round++)
        {
            int n = rng.Next(1, 100);
            string input = new string(
                Enumerable.Range(0, n)
                    .Select(_ => (char)rng.Next(32, 127))
                    .ToArray());

            string normalized = new string(input
                .Where(char.IsLetterOrDigit)
                .Select(char.ToLowerInvariant)
                .ToArray());

            bool expected = normalized.SequenceEqual(normalized.Reverse());

            Assert.Equal(expected, sol.IsPalindrome(input));
        }
    }
}
