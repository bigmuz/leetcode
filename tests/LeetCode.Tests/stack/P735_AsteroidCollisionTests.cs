namespace LeetCode.Tests;

public class P735_AsteroidCollisionTests
{
    [Theory]
    // Examples from the problem
    [InlineData(new[] { 5, 10, -5 }, new[] { 5, 10 })]
    [InlineData(new[] { 8, -8 }, new int[] { })]
    [InlineData(new[] { 10, 2, -5 }, new[] { 10 })]
    [InlineData(new[] { 3, 5, -6, 2, -1, 4 }, new[] { -6, 2, 4 })]
    // Same direction: never collide
    [InlineData(new[] { 1, 2 }, new[] { 1, 2 })]
    [InlineData(new[] { -1, -2 }, new[] { -1, -2 })]
    // Moving apart: never collide
    [InlineData(new[] { -2, 1 }, new[] { -2, 1 })]
    [InlineData(new[] { -2, -1, 1, 2 }, new[] { -2, -1, 1, 2 })]
    // Two asteroids
    [InlineData(new[] { 1, -1 }, new int[] { })]
    [InlineData(new[] { 1, -2 }, new[] { -2 })]
    [InlineData(new[] { 2, -1 }, new[] { 2 })]
    // Equal sizes destroy each other
    [InlineData(new[] { 5, -5, 5 }, new[] { 5 })]
    [InlineData(new[] { -5, 5, -5 }, new[] { -5 })]
    [InlineData(new[] { 5, 10, -10 }, new[] { 5 })]
    [InlineData(new[] { 1, 1, -1, -1 }, new int[] { })]
    [InlineData(new[] { 8, -8, 8, -8 }, new int[] { })]
    // One left-mover destroys several right-movers
    [InlineData(new[] { 1, 2, 3, -4 }, new[] { -4 })]
    [InlineData(new[] { 1, 2, 3, -3 }, new[] { 1, 2 })]
    [InlineData(new[] { 1, 2, 3, -2 }, new[] { 1, 2, 3 })]
    // Several left-movers hit the same right-mover
    [InlineData(new[] { 10, -5, -5 }, new[] { 10 })]
    [InlineData(new[] { 3, -2, -2 }, new[] { 3 })]
    [InlineData(new[] { 2, -1, -1, -1 }, new[] { 2 })]
    [InlineData(new[] { 2, -1, -1, -2 }, new int[] { })]
    [InlineData(new[] { 10, 2, -5, -10 }, new int[] { })]
    // Survivors keep their order
    [InlineData(new[] { 1, 2, -1, -2 }, new[] { 1 })]
    [InlineData(new[] { 4, 5, -4, -5 }, new[] { 4 })]
    [InlineData(new[] { -2, -2, 1, -2 }, new[] { -2, -2, -2 })]
    [InlineData(new[] { 1, -2, -2, -2 }, new[] { -2, -2, -2 })]
    // Constraint extremes
    [InlineData(new[] { 1000, -1000 }, new int[] { })]
    [InlineData(new[] { 1000, -999 }, new[] { 1000 })]
    [InlineData(new[] { 999, -1000 }, new[] { -1000 })]
    [InlineData(new[] { -1000, 1000 }, new[] { -1000, 1000 })]
    public void AsteroidCollision_ReturnsExpected(int[] asteroids, int[] expected)
    {
        var sol = new P735.Solution();

        Assert.Equal(expected, sol.AsteroidCollision(asteroids));
    }

    [Fact]
    public void AsteroidCollision_MaxSize_AllPairsCancel()
    {
        // 5,000 x 1000 then 5,000 x -1000: every pair explodes
        int[] asteroids = Enumerable.Repeat(1000, 5_000)
            .Concat(Enumerable.Repeat(-1000, 5_000))
            .ToArray();

        Assert.Empty(new P735.Solution().AsteroidCollision(asteroids));
    }

    [Fact]
    public void AsteroidCollision_MaxSize_OneBigLeftMoverClearsEverything()
    {
        int[] asteroids = Enumerable.Repeat(1, 9_999).Append(-2).ToArray();

        Assert.Equal(new[] { -2 }, new P735.Solution().AsteroidCollision(asteroids));
    }

    [Fact]
    public void AsteroidCollision_MaxSize_AllRightMoving()
    {
        int[] asteroids = Enumerable.Range(0, 10_000).Select(i => i % 1000 + 1).ToArray();

        Assert.Equal(asteroids, new P735.Solution().AsteroidCollision(asteroids));
    }

    [Fact]
    public void AsteroidCollision_MaxSize_AllLeftMoving()
    {
        int[] asteroids = Enumerable.Range(0, 10_000).Select(i => -(i % 1000 + 1)).ToArray();

        Assert.Equal(asteroids, new P735.Solution().AsteroidCollision(asteroids));
    }

    [Fact]
    public void AsteroidCollision_RandomArrays_MatchReference()
    {
        // Reference: repeatedly find the first adjacent (right-mover, left-mover) pair and resolve it
        var rng = new Random(12345);
        var sol = new P735.Solution();

        for (int round = 0; round < 1000; round++)
        {
            int n = rng.Next(2, 31);
            int[] asteroids = Enumerable.Range(0, n)
                .Select(_ => (rng.Next(2) == 0 ? 1 : -1) * rng.Next(1, 11))
                .ToArray();

            var list = new List<int>(asteroids);
            bool changed = true;
            while (changed)
            {
                changed = false;
                for (int i = 0; i + 1 < list.Count; i++)
                {
                    if (list[i] > 0 && list[i + 1] < 0)
                    {
                        int a = list[i], b = -list[i + 1];

                        if (a == b) list.RemoveRange(i, 2);
                        else if (a > b) list.RemoveAt(i + 1);
                        else list.RemoveAt(i);

                        changed = true;
                        break;
                    }
                }
            }

            Assert.Equal(list, sol.AsteroidCollision((int[])asteroids.Clone()));
        }
    }
}