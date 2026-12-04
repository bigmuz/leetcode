namespace P735;

public class Solution
{
    public int[] AsteroidCollision(int[] asteroids)
    {
        Stack<int> stack = [];

        foreach (var asteroid in asteroids)
        {
            bool alive = true;
            int incoming = Math.Abs(asteroid);

            // collision only when top moves right and incoming moves left
            while (alive && stack.Count > 0 && stack.Peek() > 0 && asteroid < 0)
            {
                int top = stack.Peek();

                // existing asteroid is smaller: destroy it & continue checking
                if (top < incoming)
                {
                    stack.Pop();
                }
                // incoming asteroid is smaller: destroy it
                else if (top > incoming)
                {
                    alive = false;
                }
                // same size: destroy both
                else
                {
                    alive = false;
                    stack.Pop();
                }
            }

            if (alive)
            {
                stack.Push(asteroid);
            }
        }

        int[] ans = new int[stack.Count];

        for (int i = ans.Length - 1; i >= 0; i--)
        {
            ans[i] = stack.Pop();
        }

        return ans;
    }
}
