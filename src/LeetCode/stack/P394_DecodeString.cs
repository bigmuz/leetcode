namespace P394;

public class Solution
{
    public string DecodeString(string s)
    {
        Stack<string> stack = [];

        foreach (var character in s)
        {
            if (character != ']')
            {
                stack.Push(character.ToString());
            }
            else
            {
                string currStr = "";
                string currNum = "";
                string repeatedStr = "";

                while (stack.Peek() != "[")
                {
                    currStr = stack.Pop() + currStr; // prepend so don't need to reverse
                }

                stack.Pop(); // pop the '['
                
                while (stack.Count > 0 && int.TryParse(stack.Peek(), out _))
                {
                    currNum = stack.Pop() + currNum;
                }
                
                for (int i = 0; i < int.Parse(currNum); i++)
                {
                    repeatedStr += currStr;
                }

                stack.Push(repeatedStr);
            }
        }

        return string.Join("", stack.Reverse());
    }
}
