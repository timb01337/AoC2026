using Shared;

namespace Day2;

public class Part1 : IAocBase
{
    public static void Run(List<string> input)
    {
        var path = input.First().ToCharArray();

        var repeatingSequence = new [] { 'r', 'o', 'y', 'g', 'b', 'v' };
        
        var distanceTraveled = 0;
        var currentPositionInPath = 0;

        var finished = false;
        
        while (!finished)
        {
            //loop through the sequence until we find the desired color
            foreach (var currentSequenceColor in repeatingSequence)
            {
                var desiredColor = path[currentPositionInPath];

                //we found the color where the robot needs to go in the sequence
                if (currentSequenceColor == desiredColor && distanceTraveled > 0)
                {
                    //check if we reached the end
                    if (path.Length - 1 == currentPositionInPath)
                    {
                        finished = true;
                        break;
                    }
                    
                    //if we're not finished yet, the current Position gets updated
                    currentPositionInPath++;
                }
                
                //if the next iteration happens, increment the distance traveled
                distanceTraveled++;
            }
        } 
        
        Console.WriteLine($"The robot traveled a distance of {distanceTraveled} to reach all the way points.");
    }
}