namespace LeetCode.Tests;

public class P853_CarFleetTests
{
    [Theory]
    // Examples from the problem
    [InlineData(12, new[] { 10, 8, 0, 5, 3 }, new[] { 2, 4, 1, 1, 3 }, 3)]
    [InlineData(10, new[] { 3 }, new[] { 3 }, 1)]
    [InlineData(100, new[] { 0, 2, 4 }, new[] { 4, 2, 1 }, 1)]
    // Two cars: front is much faster, so the back car never catches up
    [InlineData(10, new[] { 0, 5 }, new[] { 1, 10 }, 2)]
    // Two cars: back is faster and catches up before the target
    [InlineData(10, new[] { 0, 5 }, new[] { 3, 1 }, 1)]
    // Same cars, input order reversed (input is not sorted)
    [InlineData(10, new[] { 5, 0 }, new[] { 1, 3 }, 1)]
    // Catch up exactly at the target counts as one fleet
    [InlineData(12, new[] { 8, 10 }, new[] { 4, 2 }, 1)]
    // Same speed, never meet
    [InlineData(100, new[] { 0, 10, 20 }, new[] { 1, 1, 1 }, 3)]
    // All arrive at the same time
    [InlineData(12, new[] { 0, 4, 8 }, new[] { 3, 2, 1 }, 1)]
    // Fast car at the back absorbs everything ahead of it
    [InlineData(20, new[] { 0, 5, 10 }, new[] { 10, 2, 1 }, 1)]
    // Alternating slow and fast cars
    [InlineData(20, new[] { 0, 4, 8, 12, 16 }, new[] { 1, 5, 1, 5, 1 }, 3)]
    // Constraint extremes
    [InlineData(1000000, new[] { 0 }, new[] { 1 }, 1)]
    [InlineData(1000000, new[] { 0, 999999 }, new[] { 1000000, 1 }, 1)]
    [InlineData(1000000, new[] { 0, 999999 }, new[] { 1, 1000000 }, 2)]
    public void CarFleet_ReturnsExpected(int target, int[] position, int[] speed, int expected)
    {
        var sol = new P853.Solution();

        Assert.Equal(expected, sol.CarFleet(target, position, speed));
    }

    [Fact]
    public void CarFleet_MaxSize_EveryCarIsItsOwnFleet()
    {
        // Same speed, so nobody catches up: 100,000 fleets
        int n = 100_000;
        int[] position = Enumerable.Range(0, n).ToArray();
        int[] speed = Enumerable.Repeat(1, n).ToArray();

        Assert.Equal(n, new P853.Solution().CarFleet(1_000_000, position, speed));
    }

    [Fact]
    public void CarFleet_MaxSize_AllArriveTogether()
    {
        // target 100,000 and speed = target - position, so every car needs exactly 1 hour
        int n = 100_000;
        int[] position = Enumerable.Range(0, n).ToArray();
        int[] speed = position.Select(p => 100_000 - p).ToArray();

        Assert.Equal(1, new P853.Solution().CarFleet(100_000, position, speed));
    }

    [Fact]
    public void CarFleet_DoesNotRequireSortedInput_ShuffledMatchesSorted()
    {
        int[] position = [10, 8, 0, 5, 3];
        int[] speed = [2, 4, 1, 1, 3];
        var sol = new P853.Solution();

        int sorted = sol.CarFleet(12, (int[])position.Clone(), (int[])speed.Clone());

        int[] order = [3, 0, 4, 2, 1];
        int[] p2 = order.Select(i => position[i]).ToArray();
        int[] s2 = order.Select(i => speed[i]).ToArray();

        Assert.Equal(sorted, sol.CarFleet(12, p2, s2));
    }

    [Fact]
    public void CarFleet_RandomCars_MatchBruteForce()
    {
        // A car leads its own fleet iff it takes strictly longer than every car ahead of it.
        // Times are compared by cross-multiplying with long, so there are no rounding errors.
        var rng = new Random(12345);
        var sol = new P853.Solution();

        for (int round = 0; round < 500; round++)
        {
            int target = rng.Next(2, 200);
            int n = rng.Next(1, Math.Min(target, 30) + 1);

            int[] position = Enumerable.Range(0, target).OrderBy(_ => rng.Next()).Take(n).ToArray();
            int[] speed = Enumerable.Range(0, n).Select(_ => rng.Next(1, 20)).ToArray();

            int expected = 0;
            for (int i = 0; i < n; i++)
            {
                bool leads = true;
                for (int j = 0; j < n; j++)
                {
                    if (position[j] > position[i])
                    {
                        // time_j >= time_i  <=>  (target - pj) * si >= (target - pi) * sj
                        long left = (long)(target - position[j]) * speed[i];
                        long right = (long)(target - position[i]) * speed[j];
                        if (left >= right)
                        {
                            leads = false;
                            break;
                        }
                    }
                }

                if (leads) expected++;
            }

            Assert.Equal(expected, sol.CarFleet(target, (int[])position.Clone(), (int[])speed.Clone()));
        }
    }
}
