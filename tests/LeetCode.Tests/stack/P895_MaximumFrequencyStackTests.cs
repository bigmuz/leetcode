namespace LeetCode.Tests;

public class P895_MaximumFrequencyStackTests
{
    [Fact]
    public void Example_FromProblem()
    {
        var s = new P895.FreqStack();

        foreach (int x in new[] { 5, 7, 5, 7, 4, 5 })
        {
            s.Push(x);
        }

        Assert.Equal(5, s.Pop());
        Assert.Equal(7, s.Pop());
        Assert.Equal(5, s.Pop());
        Assert.Equal(4, s.Pop());
        Assert.Equal(7, s.Pop());
        Assert.Equal(5, s.Pop());
    }

    // Push everything, then pop everything
    [Theory]
    // Single element
    [InlineData(new[] { 1 }, new[] { 1 })]
    // All distinct: behaves like a normal stack
    [InlineData(new[] { 1, 2, 3 }, new[] { 3, 2, 1 })]
    // All the same
    [InlineData(new[] { 4, 4, 4 }, new[] { 4, 4, 4 })]
    // Frequency beats recency
    [InlineData(new[] { 1, 1, 2 }, new[] { 1, 2, 1 })]
    // Ties go to the element closest to the top
    [InlineData(new[] { 1, 2, 1, 2 }, new[] { 2, 1, 2, 1 })]
    [InlineData(new[] { 1, 2, 2, 1 }, new[] { 1, 2, 2, 1 })]
    [InlineData(new[] { 3, 3, 2, 2, 1, 1 }, new[] { 1, 2, 3, 1, 2, 3 })]
    // Frequency drops after each pop, so the winner changes
    [InlineData(new[] { 1, 1, 1, 2, 2 }, new[] { 1, 2, 1, 2, 1 })]
    // Constraint extremes for values
    [InlineData(new[] { 0, 1000000000, 0 }, new[] { 0, 1000000000, 0 })]
    public void Pop_ReturnsExpectedOrder(int[] pushes, int[] expectedPops)
    {
        var s = new P895.FreqStack();

        foreach (int x in pushes)
        {
            s.Push(x);
        }

        int[] actual = expectedPops.Select(_ => s.Pop()).ToArray();

        Assert.Equal(expectedPops, actual);
    }

    [Fact]
    public void Interleaved_PushAndPop_5_5_3()
    {
        var s = new P895.FreqStack();

        s.Push(5);
        s.Push(5);
        Assert.Equal(5, s.Pop());   // stack [5]
        s.Push(3);                  // stack [5, 3]
        Assert.Equal(3, s.Pop());   // tie, 3 is closest to the top
        Assert.Equal(5, s.Pop());
    }

    [Fact]
    public void Interleaved_FrequencyResetsAfterElementFullyPopped()
    {
        var s = new P895.FreqStack();

        s.Push(7);
        Assert.Equal(7, s.Pop());   // stack empty
        s.Push(8);
        s.Push(7);                  // stack [8, 7], 7 is a fresh element again
        Assert.Equal(7, s.Pop());   // tie, 7 is closest to the top
        Assert.Equal(8, s.Pop());
    }

    [Fact]
    public void MaxCalls_SameValue()
    {
        var s = new P895.FreqStack();

        for (int i = 0; i < 10_000; i++)
        {
            s.Push(9);
        }

        for (int i = 0; i < 10_000; i++)
        {
            Assert.Equal(9, s.Pop());
        }
    }

    [Fact]
    public void MaxCalls_AllDistinct_PopsInReverse()
    {
        var s = new P895.FreqStack();

        for (int i = 1; i <= 10_000; i++)
        {
            s.Push(i);
        }

        for (int i = 10_000; i >= 1; i--)
        {
            Assert.Equal(i, s.Pop());
        }
    }

    [Fact]
    public void RandomOperations_MatchReference()
    {
        // Reference: a plain list. Pop finds the max frequency, then removes the
        // topmost occurrence of the tied value that sits closest to the top.
        var rng = new Random(12345);

        for (int round = 0; round < 200; round++)
        {
            var s = new P895.FreqStack();
            var list = new List<int>();

            for (int i = 0; i < 200; i++)
            {
                if (list.Count == 0 || rng.Next(3) != 0)
                {
                    int x = rng.Next(0, 6);
                    s.Push(x);
                    list.Add(x);
                }
                else
                {
                    int maxFreq = list.GroupBy(v => v).Max(g => g.Count());
                    int index = -1;
                    for (int j = list.Count - 1; j >= 0; j--)
                    {
                        if (list.Count(v => v == list[j]) == maxFreq)
                        {
                            index = j;
                            break;
                        }
                    }

                    int expected = list[index];
                    list.RemoveAt(index);

                    Assert.Equal(expected, s.Pop());
                }
            }
        }
    }
}