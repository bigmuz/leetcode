namespace P71;

public class Solution
{
    public string SimplifyPath(string path)
    {
        Stack<string> stack = [];
        string curr = "";
        path += "/"; // add "/" to end of path to trigger final directory check

        foreach (char currentCharacter in path)
        {
            if (currentCharacter == '/')
            {
                if (curr == "..")
                {
                    if (stack.Count > 0)
                    {
                        stack.Pop();
                    }
                }
                else if (curr != "" && curr != ".")
                {
                    stack.Push(curr);
                }

                curr = "";
            }
            else
            {
                curr += currentCharacter;
            }
        }

        return "/" + string.Join("/", stack.Reverse());
    }
}
