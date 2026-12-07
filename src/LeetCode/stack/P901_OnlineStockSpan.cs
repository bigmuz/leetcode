namespace P901;

public class StockSpanner
{
    Stack<(int Price, int Span)> stack = [];

    public int Next(int price)
    {
        int span = 1;

        // absorb every earlier day whose price <= today's
        while (stack.Count > 0 && stack.Peek().Price <= price)
        {
            span += stack.Pop().Span;
        }

        stack.Push((price, span));

        return span;
    }
}

public class StockSpannerFirstSolution
{
    Stack<int> stack1 = [];
    Stack<int> stack2 = []; // temp hold days when calculating span

    public int Next(int price)
    {
        int span = 1;

        // count & remove each previous day that is <= today's price
        while (stack1.Count > 0 && stack1.Peek() <= price)
        {
            span++;

            stack2.Push(stack1.Pop());
        }

        // push each previous day back, retaining order
        while (stack2.Count > 0)
        {
            stack1.Push(stack2.Pop());
        }

        // save the price
        stack1.Push(price);

        return span;
    }
}

/**
 * Your StockSpanner object will be instantiated and called as such:
 * StockSpanner obj = new StockSpanner();
 * int param_1 = obj.Next(price);
 */
