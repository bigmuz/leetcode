
namespace LeetCode.Tests;

public class P680_ValidPalindromeIITests
{
    [Theory]
    // Examples from the problem
    [InlineData("aba", true)]
    [InlineData("abca", true)]
    [InlineData("abc", false)]
    // Single character
    [InlineData("a", true)]
    // Two characters
    [InlineData("aa", true)]
    [InlineData("ab", true)]
    // Already palindromes
    [InlineData("racecar", true)]
    [InlineData("abba", true)]
    [InlineData("abcba", true)]
    // One deletion required
    [InlineData("ab", true)]
    [InlineData("aab", true)]
    [InlineData("baa", true)]
    [InlineData("abca", true)]
    [InlineData("deeee", true)]
    [InlineData("eeecd", true)]
    // Deletion from different positions
    [InlineData("acbca", true)]
    [InlineData("abecba", true)]
    [InlineData("abccaa", false)]
    // More than one deletion required
    [InlineData("abcdef", false)]
    [InlineData("abc", false)]
    [InlineData("abcdefba", false)]
    [InlineData("abecbea", false)]
    // Repeated characters
    [InlineData("aaaa", true)]
    [InlineData("aabbaa", true)]
    [InlineData("aaaaab", true)]
    [InlineData("baaaaa", true)]
    [InlineData("aabbcc", false)]
    public void ValidPalindrome_ReturnsExpectedResult(string input, bool expected)
    {
        bool result = new P680.Solution().ValidPalindrome(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void ValidPalindrome_MaxSize_AllSameCharacter_ReturnsTrue()
    {
        string input = new string('a', 100_000);

        Assert.True(new P680.Solution().ValidPalindrome(input));
    }

    [Fact]
    public void ValidPalindrome_MaxSize_OneMismatch_ReturnsTrue()
    {
        string input = new string('a', 50_000) + "b" + new string('a', 49_999);

        Assert.True(new P680.Solution().ValidPalindrome(input));
    }

    [Fact]
    public void ValidPalindrome_MaxSize_MultipleMismatches_ReturnsFalse()
    {
        string input = new string('a', 50_000) + "bc" + new string('a', 49_998);

        Assert.False(new P680.Solution().ValidPalindrome(input));
    }

    [Fact]
    public void ValidPalindrome_DeletionAtEitherEnd_ReturnsTrue()
    {
        var sol = new P680.Solution();

        Assert.True(sol.ValidPalindrome("xracecar"));
        Assert.True(sol.ValidPalindrome("racecarx"));
    }

    [Fact]
    public void ValidPalindrome_RandomStrings_MatchReference()
    {
        var rng = new Random(12345);
        var sol = new P680.Solution();

        for (int round = 0; round < 1000; round++)
        {
            int n = rng.Next(1, 100);
            string input = new string(
                Enumerable.Range(0, n)
                    .Select(_ => (char)rng.Next('a', 'z' + 1))
                    .ToArray());

            bool expected = IsValidByBruteForce(input);

            Assert.Equal(expected, sol.ValidPalindrome(input));
        }
    }

    private static bool IsValidByBruteForce(string s)
    {
        if (IsPalindrome(s))
            return true;

        for (int i = 0; i < s.Length; i++)
        {
            string candidate = s.Remove(i, 1);

            if (IsPalindrome(candidate))
                return true;
        }

        return false;
    }

    private static bool IsPalindrome(string s)
    {
        return s.SequenceEqual(s.Reverse());
    }
}
