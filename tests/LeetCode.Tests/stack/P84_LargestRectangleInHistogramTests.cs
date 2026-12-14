namespace LeetCode.Tests;

public class P84_LargestRectangleInHistogramTests
{
    [Theory]
    // Examples from the problem
    [InlineData(new[] { 2, 1, 5, 6, 2, 3 }, 10)]
    [InlineData(new[] { 2, 4 }, 4)]
    // Single bar
    [InlineData(new[] { 1 }, 1)]
    [InlineData(new[] { 0 }, 0)]
    [InlineData(new[] { 10000 }, 10000)]
    // Zeros
    [InlineData(new[] { 0, 0, 0 }, 0)]
    [InlineData(new[] { 0, 9 }, 9)]
    [InlineData(new[] { 9, 0 }, 9)]
    [InlineData(new[] { 4, 0, 4 }, 4)]
    [InlineData(new[] { 1, 0, 1, 0, 1 }, 1)]
    // All equal: width x height
    [InlineData(new[] { 1, 1, 1, 1 }, 4)]
    [InlineData(new[] { 3, 3, 3 }, 9)]
    // Increasing and decreasing
    [InlineData(new[] { 1, 2, 3, 4, 5 }, 9)]
    [InlineData(new[] { 5, 4, 3, 2, 1 }, 9)]
    // Valley
    [InlineData(new[] { 2, 1, 2 }, 3)]
    // Widest rectangle is not at the tallest bar
    [InlineData(new[] { 3, 1, 3, 2, 2 }, 6)]
    [InlineData(new[] { 6, 2, 5, 4, 5, 1, 6 }, 12)]
    [InlineData(new[] { 5, 5, 1, 7, 1, 1, 5, 2, 7, 6 }, 12)]
    // Two equal-area rectangles split by a zero
    [InlineData(new[] { 2, 2, 2, 0, 3, 3 }, 6)]
    public void LargestRectangleArea_ReturnsExpected(int[] heights, int expected)
    {
        var sol = new P84.Solution();

        Assert.Equal(expected, sol.LargestRectangleArea(heights));
    }

    [Fact]
    public void MaxSize_AllMaxHeight()
    {
        // 100,000 x 10,000 = 1,000,000,000 (fits in int)
        int[] heights = Enumerable.Repeat(10_000, 100_000).ToArray();

        Assert.Equal(1_000_000_000, new P84.Solution().LargestRectangleArea(heights));
    }

    [Fact]
    public void MaxSize_AllZero()
    {
        Assert.Equal(0, new P84.Solution().LargestRectangleArea(new int[100_000]));
    }

    [Fact]
    public void MaxSize_AlternatingZeroAndMax()
    {
        int[] heights = Enumerable.Range(0, 100_000).Select(i => i % 2 == 0 ? 0 : 10_000).ToArray();

        Assert.Equal(10_000, new P84.Solution().LargestRectangleArea(heights));
    }

    [Fact]
    public void RandomArrays_MatchBruteForce()
    {
        var rng = new Random(12345);
        var sol = new P84.Solution();

        for (int round = 0; round < 1000; round++)
        {
            int n = rng.Next(1, 40);
            int[] heights = Enumerable.Range(0, n).Select(_ => rng.Next(0, 15)).ToArray();

            int expected = 0;
            for (int i = 0; i < n; i++)
            {
                int min = int.MaxValue;
                for (int j = i; j < n; j++)
                {
                    min = Math.Min(min, heights[j]);
                    expected = Math.Max(expected, min * (j - i + 1));
                }
            }

            Assert.Equal(expected, sol.LargestRectangleArea((int[])heights.Clone()));
        }
    }
}