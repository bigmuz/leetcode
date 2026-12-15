namespace LeetCode.Tests;

public class P344_ReverseStringTests
{
    [Theory]
    // Examples from the problem
    [InlineData("hello", "olleh")]
    [InlineData("Hannah", "hannaH")]
    // Single character
    [InlineData("a", "a")]
    [InlineData("!", "!")]
    // Two characters
    [InlineData("ab", "ba")]
    [InlineData("aa", "aa")]
    // Odd and even lengths
    [InlineData("abc", "cba")]
    [InlineData("abcd", "dcba")]
    [InlineData("abcde", "edcba")]
    // Palindromes stay the same
    [InlineData("racecar", "racecar")]
    [InlineData("abba", "abba")]
    // Repeated characters
    [InlineData("aaab", "baaa")]
    [InlineData("abab", "baba")]
    // Case, digits, symbols, spaces
    [InlineData("aBcD", "DcBa")]
    [InlineData("a1b2", "2b1a")]
    [InlineData("a b", "b a")]
    [InlineData(" a", "a ")]
    [InlineData("!@#$", "$#@!")]
    [InlineData("a,b.c", "c.b,a")]
    public void ReverseString_ReversesInPlace(string input, string expected)
    {
        char[] s = input.ToCharArray();

        new P344.Solution().ReverseString(s);

        Assert.Equal(expected.ToCharArray(), s);
    }

    [Fact]
    public void ReverseString_AllPrintableAscii()
    {
        // Characters 32 to 126
        char[] s = Enumerable.Range(32, 95).Select(c => (char)c).ToArray();
        char[] expected = s.Reverse().ToArray();

        new P344.Solution().ReverseString(s);

        Assert.Equal(expected, s);
    }

    [Fact]
    public void ReverseString_ReversingTwiceRestoresOriginal()
    {
        char[] s = "Hello, World".ToCharArray();
        char[] original = (char[])s.Clone();
        var sol = new P344.Solution();

        sol.ReverseString(s);
        sol.ReverseString(s);

        Assert.Equal(original, s);
    }

    [Fact]
    public void ReverseString_MaxSize_Even()
    {
        char[] s = Enumerable.Range(0, 100_000).Select(i => (char)('a' + i % 26)).ToArray();
        char[] expected = s.Reverse().ToArray();

        new P344.Solution().ReverseString(s);

        Assert.Equal(expected, s);
    }

    [Fact]
    public void ReverseString_MaxSize_Odd()
    {
        char[] s = Enumerable.Range(0, 99_999).Select(i => (char)('a' + i % 26)).ToArray();
        char[] expected = s.Reverse().ToArray();

        new P344.Solution().ReverseString(s);

        Assert.Equal(expected, s);
    }

    [Fact]
    public void ReverseString_MiddleCharacterStaysPut_OddLength()
    {
        char[] s = "xyzzy".ToCharArray();

        new P344.Solution().ReverseString(s);

        Assert.Equal('z', s[2]);
        Assert.Equal("yzzyx".ToCharArray(), s);
    }

    [Fact]
    public void ReverseString_RandomStrings_MatchReference()
    {
        var rng = new Random(12345);
        var sol = new P344.Solution();

        for (int round = 0; round < 1000; round++)
        {
            int n = rng.Next(1, 50);
            char[] s = Enumerable.Range(0, n).Select(_ => (char)rng.Next(32, 127)).ToArray();
            char[] expected = s.Reverse().ToArray();

            sol.ReverseString(s);

            Assert.Equal(expected, s);
        }
    }
}