namespace LeetCode.Tests;

public class P739_DailyTemperaturesTests
{
    [Theory]
    // Examples from the problem
    [InlineData(new[] { 73, 74, 75, 71, 69, 72, 76, 73 }, new[] { 1, 1, 4, 2, 1, 1, 0, 0 })]
    [InlineData(new[] { 30, 40, 50, 60 }, new[] { 1, 1, 1, 0 })]
    [InlineData(new[] { 30, 60, 90 }, new[] { 1, 1, 0 })]
    // Single day
    [InlineData(new[] { 50 }, new[] { 0 })]
    // Two days
    [InlineData(new[] { 30, 31 }, new[] { 1, 0 })]
    [InlineData(new[] { 31, 30 }, new[] { 0, 0 })]
    [InlineData(new[] { 50, 50 }, new[] { 0, 0 })]
    // All equal, strictly decreasing, strictly increasing
    [InlineData(new[] { 70, 70, 70, 70 }, new[] { 0, 0, 0, 0 })]
    [InlineData(new[] { 100, 90, 80, 70 }, new[] { 0, 0, 0, 0 })]
    [InlineData(new[] { 30, 31, 32, 33, 34 }, new[] { 1, 1, 1, 1, 0 })]
    // Warmer day is far away
    [InlineData(new[] { 50, 40, 40, 40, 60 }, new[] { 4, 3, 2, 1, 0 })]
    // Equal temperature does not count as warmer
    [InlineData(new[] { 50, 50, 51 }, new[] { 2, 1, 0 })]
    [InlineData(new[] { 30, 30, 30, 31 }, new[] { 3, 2, 1, 0 })]
    [InlineData(new[] { 70, 60, 70, 80 }, new[] { 3, 1, 1, 0 })]
    // Valley
    [InlineData(new[] { 80, 70, 60, 70, 80, 90 }, new[] { 5, 3, 1, 1, 1, 0 })]
    // Constraint extremes
    [InlineData(new[] { 30, 100 }, new[] { 1, 0 })]
    [InlineData(new[] { 100, 30 }, new[] { 0, 0 })]
    [InlineData(new[] { 30, 100, 30, 100 }, new[] { 1, 0, 1, 0 })]
    public void DailyTemperatures_ReturnsExpected(int[] temperatures, int[] expected)
    {
        var sol = new P739.Solution();

        Assert.Equal(expected, sol.DailyTemperatures(temperatures));
    }

    [Fact]
    public void DailyTemperatures_MaxSize_WarmestAtTheEnd()
    {
        // 99,999 days of 50, then 51: answer[i] = n - 1 - i
        int n = 100_000;
        int[] temps = Enumerable.Repeat(50, n - 1).Append(51).ToArray();
        int[] expected = Enumerable.Range(0, n).Select(i => n - 1 - i).ToArray();

        Assert.Equal(expected, new P739.Solution().DailyTemperatures(temps));
    }

    [Fact]
    public void DailyTemperatures_MaxSize_AllDecreasingOrEqual()
    {
        int[] temps = Enumerable.Repeat(100, 100_000).ToArray();

        Assert.All(new P739.Solution().DailyTemperatures(temps), x => Assert.Equal(0, x));
    }

    [Fact]
    public void DailyTemperatures_MaxSize_RepeatingRamp()
    {
        // Temperatures cycle 30..100. A day is followed by a warmer day the next day,
        // except at 100 (next is 30) and on the final day.
        int n = 100_000;
        int[] temps = Enumerable.Range(0, n).Select(i => i % 71 + 30).ToArray();
        int[] expected = Enumerable.Range(0, n).Select(i => i % 71 != 70 && i < n - 1 ? 1 : 0).ToArray();

        Assert.Equal(expected, new P739.Solution().DailyTemperatures(temps));
    }

    [Fact]
    public void DailyTemperatures_RandomArrays_MatchBruteForce()
    {
        var rng = new Random(12345);
        var sol = new P739.Solution();

        for (int round = 0; round < 1000; round++)
        {
            int n = rng.Next(1, 60);
            int[] temps = Enumerable.Range(0, n).Select(_ => rng.Next(30, 101)).ToArray();

            int[] expected = new int[n];
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (temps[j] > temps[i])
                    {
                        expected[i] = j - i;
                        break;
                    }
                }
            }

            Assert.Equal(expected, sol.DailyTemperatures((int[])temps.Clone()));
        }
    }
}