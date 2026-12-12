namespace P895;

public class FreqStack
{
    Stack<int> stack1 = [];
    Stack<int> stack2 = [];
    Dictionary<int, int> freqDict = [];

    public void Push(int val)
    {
        stack1.Push(val);

        // increment count of val in dict
        if (freqDict.TryGetValue(val, out _))
        {
            freqDict[val]++;
        }
        else
        {
            freqDict.Add(val, 1);
        }
    }

    public int Pop()
    {
        List<int> mostFreqNums = [];

        int highestFreq = freqDict.Values.Max();

        // get list of nums that have highest freq
        foreach (var pair in freqDict)
        {
            if (pair.Value == highestFreq)
            {
                mostFreqNums.Add(pair.Key);
            }
        }

        // push items from stack to another until first most freq num is found
        while (stack1.Count > 0 && !mostFreqNums.Contains(stack1.Peek()))
        {
            stack2.Push(stack1.Pop());
        }

        var poppedNum = stack1.Pop();

        // push moved items back to original stack
        while (stack2.Count > 0)
        {
            stack1.Push(stack2.Pop());
        }

        freqDict[poppedNum] --; // decrease freq count for the popped num

        return poppedNum;
    }
}

/**
 * Your FreqStack object will be instantiated and called as such:
 * FreqStack obj = new FreqStack();
 * obj.Push(val);
 * int param_2 = obj.Pop();
 */