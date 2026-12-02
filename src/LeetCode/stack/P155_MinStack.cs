namespace P155;

public class MinStack
{
    private readonly Stack<int> stack = [];
    private readonly Stack<int> minValStack = []; // top = min of everything in stack so far, so popping restores the previous min

    public void Push(int val)
    {
        stack.Push(val);
        int minVal = minValStack.Count == 0 ? val : Math.Min(val, minValStack.Peek());
        minValStack.Push(minVal);
    }

    public void Pop()
    {
        stack.Pop();
        minValStack.Pop();
    }

    public int Top()
    {
        return stack.Peek();
    }

    public int GetMin()
    {
        return minValStack.Peek();
    }
}