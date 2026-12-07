namespace LeetCode.Tests;

public class P901_OnlineStockSpanTests
{
    [Fact]
    public void Example_FromProblem()
    {
        var s = new P901.StockSpanner();

        Assert.Equal(1, s.Next(100));
        Assert.Equal(1, s.Next(80));
        Assert.Equal(1, s.Next(60));
        Assert.Equal(2, s.Next(70));
        Assert.Equal(1, s.Next(60));
        Assert.Equal(4, s.Next(75));
        Assert.Equal(6, s.Next(85));
    }

    [Fact]
    public void FirstCall_ReturnsOne()
    {
        Assert.Equal(1, new P901.StockSpanner().Next(50));
    }

    [Theory]
    // Increasing: span grows by one each day
    [InlineData(new[] { 1, 2, 3, 4, 5 }, new[] { 1, 2, 3, 4, 5 })]
    // Decreasing: span is always 1
    [InlineData(new[] { 5, 4, 3, 2, 1 }, new[] { 1, 1, 1, 1, 1 })]
    // Equal prices count (less than or equal)
    [InlineData(new[] { 3, 3, 3, 3 }, new[] { 1, 2, 3, 4 })]
    // Examples from the problem statement text
    [InlineData(new[] { 7, 2, 1, 2 }, new[] { 1, 1, 1, 3 })]
    [InlineData(new[] { 7, 2, 1, 2, 2 }, new[] { 1, 1, 1, 3, 4 })]
    [InlineData(new[] { 7, 34, 1, 2, 8 }, new[] { 1, 2, 1, 2, 3 })]
    // A big price swallows everything before it
    [InlineData(new[] { 1, 2, 3, 100 }, new[] { 1, 2, 3, 4 })]
    [InlineData(new[] { 5, 1, 1, 1, 10 }, new[] { 1, 1, 2, 3, 5 })]
    // Valley then recovery
    [InlineData(new[] { 10, 5, 1, 5, 10 }, new[] { 1, 1, 1, 3, 5 })]
    [InlineData(new[] { 10, 5, 1, 5, 9 }, new[] { 1, 1, 1, 3, 4 })]
    // Alternating
    [InlineData(new[] { 1, 2, 1, 2, 1, 2 }, new[] { 1, 2, 1, 4, 1, 6 })]
    // Constraint extremes
    [InlineData(new[] { 100000 }, new[] { 1 })]
    [InlineData(new[] { 1, 100000 }, new[] { 1, 2 })]
    [InlineData(new[] { 100000, 1 }, new[] { 1, 1 })]
    [InlineData(new[] { 1, 1, 100000, 100000 }, new[] { 1, 2, 3, 4 })]
    public void Next_ReturnsExpectedSequence(int[] prices, int[] expected)
    {
        var s = new P901.StockSpanner();

        int[] actual = prices.Select(p => s.Next(p)).ToArray();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void MaxCalls_AllIncreasing()
    {
        var s = new P901.StockSpanner();

        for (int i = 1; i <= 10_000; i++)
        {
            Assert.Equal(i, s.Next(i));
        }
    }

    [Fact]
    public void MaxCalls_AllDecreasing()
    {
        var s = new P901.StockSpanner();

        for (int i = 10_000; i >= 1; i--)
        {
            Assert.Equal(1, s.Next(i));
        }
    }

    [Fact]
    public void MaxCalls_AllEqual()
    {
        var s = new P901.StockSpanner();

        for (int i = 1; i <= 10_000; i++)
        {
            Assert.Equal(i, s.Next(7));
        }
    }

    [Fact]
    public void MaxCalls_BigPriceAtEndSpansEverything()
    {
        var s = new P901.StockSpanner();

        for (int i = 0; i < 9_999; i++)
        {
            s.Next(i % 50 + 1);
        }

        Assert.Equal(10_000, s.Next(100_000));
    }

    [Fact]
    public void RandomPrices_MatchBruteForce()
    {
        var rng = new Random(12345);

        for (int round = 0; round < 200; round++)
        {
            var s = new P901.StockSpanner();
            var history = new List<int>();

            for (int i = 0; i < 100; i++)
            {
                int price = rng.Next(1, 21);
                history.Add(price);

                int expected = 0;
                for (int j = history.Count - 1; j >= 0 && history[j] <= price; j--)
                {
                    expected++;
                }

                Assert.Equal(expected, s.Next(price));
            }
        }
    }
}