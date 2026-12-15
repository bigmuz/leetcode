namespace P344;

public class Solution
{
    public void ReverseString(char[] s)
    {
        int leftPtr = 0;
        int rightPtr = s.Length - 1;

        while (leftPtr < rightPtr)
        {
            char leftChar = s[leftPtr];
            char rightChar = s[rightPtr];

            s[leftPtr] = rightChar;
            s[rightPtr] = leftChar;
            
            leftPtr++;
            rightPtr--;
        }
    }
}
