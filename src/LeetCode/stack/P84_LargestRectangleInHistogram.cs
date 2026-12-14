namespace P84;

public class Solution
{
    public int LargestRectangleArea(int[] heights)
    {
        Stack<(int index, int height)> stack = [];
        int largestRectangleArea = 0;

        // push each bar to stack, calculating area & popping when they can't extend right (next bar is shorter)
        for (int i = 0; i < heights.Length; i++)
        {
            int currentBarHeight = heights[i];
            int startingIndex = i; // tracks how far left the current bar can extend

            while (stack.Count > 0 && currentBarHeight <= stack.Peek().height)
            {
                var stackTop = stack.Pop();
                int stackTopArea = stackTop.height * (i - stackTop.index);
                startingIndex = stackTop.index;

                largestRectangleArea = Math.Max(stackTopArea, largestRectangleArea);
            }

            stack.Push((index: startingIndex, height: currentBarHeight));
            
        }

        // calculate remaining areas in stack
        foreach (var rectangle in stack)
        {
            int area = rectangle.height * (heights.Length - rectangle.index);
            largestRectangleArea = Math.Max(area, largestRectangleArea);
        }

        return largestRectangleArea;
    }
}
