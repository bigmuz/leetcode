namespace P125;

public class Solution
{
    public bool IsPalindrome(string s)
    {
        int leftPtr = 0;
        int rightPtr = s.Length - 1;

        while (leftPtr < rightPtr)
        {
            while (leftPtr < rightPtr && !char.IsLetterOrDigit(s[leftPtr]))
            {
                leftPtr++;
            }

            while (leftPtr < rightPtr && !char.IsLetterOrDigit(s[rightPtr]))
            {
                rightPtr--;
            }

            if (char.ToLowerInvariant(s[leftPtr]) != char.ToLowerInvariant(s[rightPtr]))
            {
                return false;
            }

            leftPtr++;
            rightPtr--;
        }

        return true;
    }
}
