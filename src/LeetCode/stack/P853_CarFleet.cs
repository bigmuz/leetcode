namespace P853;

public class Solution
{
    public int CarFleet(int target, int[] position, int[] speed)
    {
        List<(int pos, int speed)> cars = [];

        for (int i = 0; i < position.Length; i++)
        {
            cars.Add((position[i], speed[i]));
        }

        var sortedCars = cars.OrderByDescending(x => x.pos); // sort descending pos as cars can't overtake (either catchup and join same fleet or create own)

        int fleetCount = 0;
        double lastFleetTime = 0;

        foreach (var car in sortedCars)
        {
            double timeLeft = (double)(target - car.pos) / car.speed; // calculate time left to reach target: cast double to avoid integer division

            // if timeLeft of current car <= lastFleetTime then it would join the same fleet
            if (timeLeft > lastFleetTime)
            {
                fleetCount++;
                lastFleetTime = timeLeft;
            }
        }

        return fleetCount;
    }
}

// stack
public class SolutionFirstSolution
{
    public int CarFleet(int target, int[] position, int[] speed)
    {
        Stack<double> fleetStack = [];
        List<(int pos, int speed)> cars = [];

        for (int i = 0; i < position.Length; i++)
        {
            cars.Add((position[i], speed[i]));
        }

        var sortedCars = cars.OrderByDescending(x => x.pos); // sort descending pos as cars can't overtake (either catchup and join same fleet or create own)

        foreach (var car in sortedCars)
        {
            double timeLeft = (double)(target - car.pos) / car.speed; // calculate time left to reach target: cast double to avoid integer division

            // if timeLeft of current car <= last fleet then it would join the same fleet
            if (fleetStack.Count == 0 || timeLeft > fleetStack.Peek())
            {
                fleetStack.Push(timeLeft);
            }
        }

        return fleetStack.Count;
    }
}
