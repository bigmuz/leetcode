namespace LeetCode.Tests;

public class P394_DecodeStringTests
{
    [Theory]
    // Examples from the problem
    [InlineData("3[a]2[bc]", "aaabcbc")]
    [InlineData("3[a2[c]]", "accaccacc")]
    [InlineData("2[abc]3[cd]ef", "abcabccdcdcdef")]
    // No encoding
    [InlineData("a", "a")]
    [InlineData("abc", "abc")]
    // Repeat of 1 and 2
    [InlineData("1[a]", "a")]
    [InlineData("2[a]", "aa")]
    [InlineData("2[ab]", "abab")]
    // Letters before and after a group
    [InlineData("ab2[c]", "abcc")]
    [InlineData("2[c]ab", "ccab")]
    [InlineData("a2[b]c", "abbc")]
    [InlineData("3[a]b", "aaab")]
    // Consecutive groups
    [InlineData("2[a]2[b]", "aabb")]
    [InlineData("2[a]3[b]4[c]", "aabbbcccc")]
    // Nesting
    [InlineData("2[2[a]]", "aaaa")]
    [InlineData("2[2[2[a]]]", "aaaaaaaa")]
    [InlineData("2[a2[b]]", "abbabb")]
    [InlineData("2[ab3[c]]", "abcccabccc")]
    [InlineData("2[a2[b3[c]]]", "abcccbcccabcccbccc")]
    // Multi-digit counts
    [InlineData("10[a]", "aaaaaaaaaa")]
    [InlineData("12[ab]", "abababababababababababab")]
    public void DecodeString_ReturnsExpected(string s, string expected)
    {
        var sol = new P394.Solution();

        Assert.Equal(expected, sol.DecodeString(s));
    }

    [Fact]
    public void DecodeString_LeetCodeHardExample()
    {
        // 3[z]2[2[y]pq4[2[jk]e1[f]]]ef
        string inner = string.Concat(Enumerable.Repeat("jkjkef", 4));
        string group = "yypq" + inner;
        string expected = "zzz" + string.Concat(Enumerable.Repeat(group, 2)) + "ef";

        Assert.Equal(expected, new P394.Solution().DecodeString("3[z]2[2[y]pq4[2[jk]e1[f]]]ef"));
    }

    [Fact]
    public void DecodeString_ThreeDigitCount()
    {
        Assert.Equal(new string('a', 100), new P394.Solution().DecodeString("100[a]"));
        Assert.Equal(new string('a', 300), new P394.Solution().DecodeString("300[a]"));
    }

    [Fact]
    public void DecodeString_MultiDigitCountWithMultipleLetters()
    {
        string expected = string.Concat(Enumerable.Repeat("ab", 12));

        Assert.Equal(expected, new P394.Solution().DecodeString("12[ab]"));
    }

    [Fact]
    public void DecodeString_NestedMultiDigitCounts()
    {
        // 10[2[a]b] = "aab" x 10
        string expected = string.Concat(Enumerable.Repeat("aab", 10));

        Assert.Equal(expected, new P394.Solution().DecodeString("10[2[a]b]"));
    }

    [Fact]
    public void DecodeString_MaxOutput_NestedThreeHundred()
    {
        // 300 x 300 = 90,000 characters (under the 10^5 limit)
        string result = new P394.Solution().DecodeString("300[300[a]]");

        Assert.Equal(90_000, result.Length);
        Assert.All(result, c => Assert.Equal('a', c));
    }

    [Fact]
    public void DecodeString_MaxOutput_LongBody()
    {
        // 300 x "abc" = 900 characters
        string expected = string.Concat(Enumerable.Repeat("abc", 300));

        Assert.Equal(expected, new P394.Solution().DecodeString("300[abc]"));
    }

    [Fact]
    public void DecodeString_RandomEncodings_MatchTreeReference()
    {
        // Builds a random encoding together with its decoded form, then checks they agree
        var rng = new Random(12345);
        var sol = new P394.Solution();

        for (int round = 0; round < 1000; round++)
        {
            var (encoded, decoded) = Gen(rng, 3);

            Assert.Equal(decoded, sol.DecodeString(encoded));
        }
    }

    private static (string Encoded, string Decoded) Gen(Random rng, int depth)
    {
        var encoded = new System.Text.StringBuilder();
        var decoded = new System.Text.StringBuilder();
        int parts = rng.Next(1, 4);

        for (int i = 0; i < parts; i++)
        {
            if (depth == 0 || rng.Next(2) == 0)
            {
                string letters = new string(Enumerable.Range(0, rng.Next(1, 4))
                    .Select(_ => (char)('a' + rng.Next(26))).ToArray());
                encoded.Append(letters);
                decoded.Append(letters);
            }
            else
            {
                int k = rng.Next(1, 4);
                var inner = Gen(rng, depth - 1);
                encoded.Append(k).Append('[').Append(inner.Encoded).Append(']');
                for (int r = 0; r < k; r++)
                {
                    decoded.Append(inner.Decoded);
                }
            }
        }

        return (encoded.ToString(), decoded.ToString());
    }
}