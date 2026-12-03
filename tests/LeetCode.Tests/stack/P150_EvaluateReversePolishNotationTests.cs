namespace LeetCode.Tests;

public class P150_EvaluateReversePolishNotationTests
{
    [Theory]
    // Examples from the problem
    [InlineData(new[] { "2", "1", "+", "3", "*" }, 9)]
    [InlineData(new[] { "4", "13", "5", "/", "+" }, 6)]
    [InlineData(new[] { "10", "6", "9", "3", "+", "-11", "*", "/", "*", "17", "+", "5", "+" }, 22)]
    // Single number
    [InlineData(new[] { "5" }, 5)]
    [InlineData(new[] { "-7" }, -7)]
    [InlineData(new[] { "0" }, 0)]
    [InlineData(new[] { "200" }, 200)]
    [InlineData(new[] { "-200" }, -200)]
    // Each operator
    [InlineData(new[] { "3", "4", "+" }, 7)]
    [InlineData(new[] { "3", "4", "*" }, 12)]
    [InlineData(new[] { "12", "4", "/" }, 3)]
    // Operand order matters for - and /
    [InlineData(new[] { "3", "4", "-" }, -1)]
    [InlineData(new[] { "4", "3", "-" }, 1)]
    [InlineData(new[] { "10", "2", "-" }, 8)]
    [InlineData(new[] { "10", "2", "/" }, 5)]
    [InlineData(new[] { "2", "10", "/" }, 0)]
    [InlineData(new[] { "4", "12", "/" }, 0)]
    // Division truncates toward zero
    [InlineData(new[] { "7", "2", "/" }, 3)]
    [InlineData(new[] { "-7", "2", "/" }, -3)]     // floor would give -4
    [InlineData(new[] { "7", "-2", "/" }, -3)]
    [InlineData(new[] { "-7", "-2", "/" }, 3)]
    [InlineData(new[] { "1", "-2", "/" }, 0)]      // floor would give -1
    [InlineData(new[] { "-1", "2", "/" }, 0)]
    // Negative operands (a token like "-1" is a number, not an operator)
    [InlineData(new[] { "-3", "-4", "*" }, 12)]
    [InlineData(new[] { "-3", "4", "+" }, 1)]
    [InlineData(new[] { "-3", "-4", "-" }, 1)]
    [InlineData(new[] { "-1", "-1", "-" }, 0)]
    [InlineData(new[] { "3", "-1", "*" }, -3)]
    [InlineData(new[] { "0", "5", "-" }, -5)]
    // Zero
    [InlineData(new[] { "5", "0", "*" }, 0)]
    [InlineData(new[] { "0", "5", "/" }, 0)]
    // Chains and nesting
    [InlineData(new[] { "1", "2", "+", "3", "+", "4", "+" }, 10)]
    [InlineData(new[] { "2", "3", "4", "*", "+" }, 14)]     // 2 + (3 * 4)
    [InlineData(new[] { "2", "3", "4", "+", "*" }, 14)]     // 2 * (3 + 4)
    [InlineData(new[] { "10", "3", "2", "-", "-" }, 9)]     // 10 - (3 - 2)
    [InlineData(new[] { "10", "3", "2", "-", "/" }, 10)]    // 10 / (3 - 2)
    [InlineData(new[] { "100", "10", "5", "/", "/" }, 50)]  // 100 / (10 / 5)
    [InlineData(new[] { "5", "1", "2", "+", "4", "*", "+", "3", "-" }, 14)]
    [InlineData(new[] { "15", "7", "1", "1", "+", "-", "/", "3", "*", "2", "1", "1", "+", "+", "-" }, 5)]
    // Constraint extremes
    [InlineData(new[] { "200", "200", "*" }, 40000)]
    [InlineData(new[] { "-200", "200", "*" }, -40000)]
    [InlineData(new[] { "-200", "-200", "*" }, 40000)]
    [InlineData(new[] { "200", "-200", "/" }, -1)]
    [InlineData(new[] { "-200", "200", "+" }, 0)]
    public void EvalRPN_ReturnsExpected(string[] tokens, int expected)
    {
        var sol = new P150.Solution();

        Assert.Equal(expected, sol.EvalRPN(tokens));
    }

    [Fact]
    public void EvalRPN_DoesNotModifyInput()
    {
        string[] tokens = ["2", "1", "+", "3", "*"];
        string[] copy = (string[])tokens.Clone();

        new P150.Solution().EvalRPN(tokens);

        Assert.Equal(copy, tokens);
    }

    [Fact]
    public void EvalRPN_MaxSize_DeepStack()
    {
        // 5,000 ones, then 4,999 plus signs: 9,999 tokens, stack gets 5,000 deep
        string[] tokens = Enumerable.Repeat("1", 5_000)
            .Concat(Enumerable.Repeat("+", 4_999))
            .ToArray();

        Assert.Equal(5_000, new P150.Solution().EvalRPN(tokens));
    }

    [Fact]
    public void EvalRPN_MaxSize_LongChain()
    {
        // "1", then 4,999 x ("1", "+"): 9,999 tokens, stack stays shallow
        var tokens = new List<string> { "1" };
        for (int i = 0; i < 4_999; i++)
        {
            tokens.Add("1");
            tokens.Add("+");
        }

        Assert.Equal(5_000, new P150.Solution().EvalRPN(tokens.ToArray()));
    }

    [Fact]
    public void EvalRPN_MaxSize_MultiplyByOne()
    {
        // "2", then 4,999 x ("1", "*"): result stays 2
        var tokens = new List<string> { "2" };
        for (int i = 0; i < 4_999; i++)
        {
            tokens.Add("1");
            tokens.Add("*");
        }

        Assert.Equal(2, new P150.Solution().EvalRPN(tokens.ToArray()));
    }

    [Fact]
    public void EvalRPN_RandomExpressions_MatchExpressionTree()
    {
        // Builds a random expression tree, evaluates it directly, and writes it out in RPN.
        // Values stay small (no divide by zero, no overflow). long division truncates toward zero.
        var rng = new Random(12345);
        var sol = new P150.Solution();

        for (int round = 0; round < 1000; round++)
        {
            var expr = Gen(rng, 4);

            Assert.Equal((int)expr.Value, sol.EvalRPN(expr.Tokens.ToArray()));
        }
    }

    private static (List<string> Tokens, long Value) Gen(Random rng, int depth)
    {
        if (depth == 0 || rng.Next(4) == 0)
        {
            int x = rng.Next(-10, 11);
            return (new List<string> { x.ToString() }, x);
        }

        var l = Gen(rng, depth - 1);
        var r = Gen(rng, depth - 1);

        int op = rng.Next(4);
        if (op == 2 && Math.Abs(l.Value * r.Value) > 10_000) op = 1;   // keep values small
        if (op == 3 && r.Value == 0) op = 0;                           // no division by zero

        string[] symbols = ["+", "-", "*", "/"];
        long value = op switch
        {
            0 => l.Value + r.Value,
            1 => l.Value - r.Value,
            2 => l.Value * r.Value,
            _ => l.Value / r.Value
        };

        var tokens = new List<string>(l.Tokens);
        tokens.AddRange(r.Tokens);
        tokens.Add(symbols[op]);

        return (tokens, value);
    }
}