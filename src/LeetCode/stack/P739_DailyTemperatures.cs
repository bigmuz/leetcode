namespace P739;

// monotonic stack
public class Solution
{
    public int[] DailyTemperatures(int[] temperatures)
    {
        int[] result = new int[temperatures.Length];
        Stack<int> stack = []; // holds indexes of days still waiting for a warmer day

        for (int i = 0; i < temperatures.Length; i++)
        {
            while (stack.Count > 0 && temperatures[i] > temperatures[stack.Peek()])
            {
                int colderDay = stack.Pop();
                result[colderDay] = i - colderDay; // days between warmer day
            }
            
            stack.Push(i);
        }

        return result;
    }
}

public class FirstSolution
{
    public int[] DailyTemperatures(int[] temperatures)
    {
        int[] result = new int[temperatures.Length];
        Stack<int[]> stack = []; // holds pairs: { temp, index }

        for (int i = 0; i < temperatures.Length; i++)
        {
            while (stack.Count > 0 && temperatures[i] > stack.Peek()[0])
            {
                var colderDay = stack.Pop();
                int colderDayIndex = colderDay[1];
                result[colderDayIndex] = i - colderDayIndex; // days between warmer day
            }
            
            stack.Push([temperatures[i], i]);
        }

        return result;
    }
}
