namespace P150;

public class Solution
{
    public int EvalRPN(string[] tokens)
    {
        Stack<int> stack = [];

        foreach (var token in tokens)
        {
            switch (token)
            {
                case "+":
                    stack.Push(stack.Pop() + stack.Pop());
                    break;

                case "-":
                    var right = stack.Pop();
                    var left = stack.Pop();
                    stack.Push(left - right);
                    break;

                case "*":
                    stack.Push(stack.Pop() * stack.Pop());
                    break;

                case "/":
                    right = stack.Pop();
                    left = stack.Pop();
                    stack.Push(left / right);
                    break;

                default:
                    stack.Push(int.Parse(token));
                    break;
            }
        }

        return stack.Peek();
    }
}
