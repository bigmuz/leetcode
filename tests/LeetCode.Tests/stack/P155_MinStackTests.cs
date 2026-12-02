namespace LeetCode.Tests;

public class P155_MinStackTests
{
    [Fact]
    public void Example_FromProblem()
    {
        var s = new P155.MinStack();

        s.Push(-2);
        s.Push(0);
        s.Push(-3);
        Assert.Equal(-3, s.GetMin());
        s.Pop();
        Assert.Equal(0, s.Top());
        Assert.Equal(-2, s.GetMin());
    }

    [Fact]
    public void SingleElement()
    {
        var s = new P155.MinStack();

        s.Push(5);

        Assert.Equal(5, s.Top());
        Assert.Equal(5, s.GetMin());
    }

    [Fact]
    public void GetMin_DoesNotRemoveElement()
    {
        var s = new P155.MinStack();

        s.Push(3);
        s.Push(1);

        Assert.Equal(1, s.GetMin());
        Assert.Equal(1, s.GetMin());
        Assert.Equal(1, s.Top());
    }

    [Fact]
    public void Top_DoesNotRemoveElement()
    {
        var s = new P155.MinStack();

        s.Push(3);
        s.Push(1);

        Assert.Equal(1, s.Top());
        Assert.Equal(1, s.Top());
        Assert.Equal(3, Pop2(s));
    }

    // Pops once, then returns the new top
    private static int Pop2(P155.MinStack s)
    {
        s.Pop();
        return s.Top();
    }

    [Fact]
    public void Min_UpdatesWhenSmallerPushed()
    {
        var s = new P155.MinStack();

        s.Push(5);
        Assert.Equal(5, s.GetMin());

        s.Push(3);
        Assert.Equal(3, s.GetMin());

        s.Push(1);
        Assert.Equal(1, s.GetMin());
    }

    [Fact]
    public void Min_UnchangedWhenLargerPushed()
    {
        var s = new P155.MinStack();

        s.Push(1);
        s.Push(5);
        s.Push(9);

        Assert.Equal(1, s.GetMin());
    }

    [Fact]
    public void Min_RevertsToPreviousMinAfterPop()
    {
        var s = new P155.MinStack();

        s.Push(5);
        s.Push(3);
        s.Push(1);

        s.Pop();
        Assert.Equal(3, s.GetMin());

        s.Pop();
        Assert.Equal(5, s.GetMin());
    }

    // Trap: popping a value equal to the current min must not lose the older copy
    [Fact]
    public void DuplicateMin_PopOneCopy_MinStaysTheSame()
    {
        var s = new P155.MinStack();

        s.Push(2);
        s.Push(2);
        s.Push(5);

        s.Pop();                       // removes 5
        Assert.Equal(2, s.GetMin());

        s.Pop();                       // removes the newer 2
        Assert.Equal(2, s.GetMin());   // older 2 is still there

        s.Pop();                       // removes the older 2
        s.Push(7);
        Assert.Equal(7, s.GetMin());
    }

    [Fact]
    public void DuplicateMin_ThreeCopies()
    {
        var s = new P155.MinStack();

        s.Push(1);
        s.Push(1);
        s.Push(1);

        s.Pop();
        Assert.Equal(1, s.GetMin());
        s.Pop();
        Assert.Equal(1, s.GetMin());
    }

    [Fact]
    public void Min_ReturnsToLargerValueAfterMinPopped_ThenPushAgain()
    {
        var s = new P155.MinStack();

        s.Push(4);
        s.Push(2);
        s.Pop();
        s.Push(3);

        Assert.Equal(3, s.Top());
        Assert.Equal(3, s.GetMin());
    }

    [Fact]
    public void MinIsAtBottom_StaysMinUntilPopped()
    {
        var s = new P155.MinStack();

        s.Push(1);
        s.Push(2);
        s.Push(3);
        s.Push(4);

        Assert.Equal(1, s.GetMin());
        s.Pop();
        s.Pop();
        s.Pop();
        Assert.Equal(1, s.GetMin());
        Assert.Equal(1, s.Top());
    }

    [Fact]
    public void NegativeValues()
    {
        var s = new P155.MinStack();

        s.Push(-1);
        s.Push(-5);
        s.Push(-3);

        Assert.Equal(-5, s.GetMin());
        s.Pop();
        Assert.Equal(-5, s.GetMin());
        s.Pop();
        Assert.Equal(-1, s.GetMin());
    }

    [Fact]
    public void ZeroAndMixedSigns()
    {
        var s = new P155.MinStack();

        s.Push(0);
        s.Push(-1);
        s.Push(1);

        Assert.Equal(-1, s.GetMin());
        s.Pop();
        s.Pop();
        Assert.Equal(0, s.GetMin());
    }

    [Fact]
    public void ConstraintExtremes()
    {
        var s = new P155.MinStack();

        s.Push(int.MaxValue);
        s.Push(int.MinValue);
        s.Push(int.MaxValue);

        Assert.Equal(int.MinValue, s.GetMin());
        Assert.Equal(int.MaxValue, s.Top());

        s.Pop();
        Assert.Equal(int.MinValue, s.GetMin());
        Assert.Equal(int.MinValue, s.Top());

        s.Pop();
        Assert.Equal(int.MaxValue, s.GetMin());
        Assert.Equal(int.MaxValue, s.Top());
    }

    [Fact]
    public void IncreasingThenDecreasing_MinTracksCorrectly()
    {
        var s = new P155.MinStack();

        for (int i = 1; i <= 5; i++)
        {
            s.Push(i);
            Assert.Equal(1, s.GetMin());
        }

        for (int i = 5; i >= 1; i--)
        {
            Assert.Equal(i, s.Top());
            Assert.Equal(1, s.GetMin());
            s.Pop();
            if (i > 1) Assert.Equal(1, s.GetMin());
        }
    }

    [Fact]
    public void DecreasingThenPop_MinRisesStepByStep()
    {
        var s = new P155.MinStack();

        for (int i = 5; i >= 1; i--)
        {
            s.Push(i);
            Assert.Equal(i, s.GetMin());
        }

        for (int i = 1; i <= 4; i++)
        {
            Assert.Equal(i, s.GetMin());
            s.Pop();
        }

        Assert.Equal(5, s.GetMin());
    }

    [Fact]
    public void MaxCalls_ManyPushesThenPops()
    {
        // 15,000 pushes of decreasing values, then 15,000 pops = 30,000 calls
        var s = new P155.MinStack();

        for (int i = 0; i < 15_000; i++)
        {
            s.Push(15_000 - i);
        }

        for (int i = 0; i < 15_000; i++)
        {
            Assert.Equal(i + 1, s.GetMin());
            Assert.Equal(i + 1, s.Top());
            s.Pop();
        }
    }

    [Fact]
    public void RandomOperations_MatchReference()
    {
        // Reference recomputes the min with a scan of a plain list (O(n), fine for a test)
        var rng = new Random(12345);

        for (int round = 0; round < 200; round++)
        {
            var s = new P155.MinStack();
            var reference = new List<int>();

            for (int i = 0; i < 100; i++)
            {
                int op = rng.Next(4);

                if (op == 0 || reference.Count == 0)
                {
                    int x = rng.Next(-10, 11);
                    s.Push(x);
                    reference.Add(x);
                }
                else if (op == 1)
                {
                    s.Pop();
                    reference.RemoveAt(reference.Count - 1);
                }
                else if (op == 2)
                {
                    Assert.Equal(reference[^1], s.Top());
                }
                else
                {
                    Assert.Equal(reference.Min(), s.GetMin());
                }
            }
        }
    }
}