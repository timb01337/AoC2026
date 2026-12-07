using Shared;

namespace Day3;

public class Part1 : IAocBase
{
    private static char[,] PopulateForrest(List<string> input)
    {
        var size = input.Count;
        var arr = new char[size, size];

        for (var row = 0; row < size; row++)
        {
            for (var x = 0; x < size; x++)
            {
                var y = size - 1 - row;
                arr[x, y] = input[row][x];
            }
        }

        return arr;
    }
    
    
    public static void Run(List<string> input)
    {
        var forrest = PopulateForrest(input);
        var squareCount = 0;
        
        //visit every field
        for (var y = 0; y < forrest.GetLength(1); y++)
        {
            for (var x = 0; x < forrest.GetLength(0); x++)
            {
                var c = forrest[x, y];

                if (c != '#')
                    continue;
                
                //how many fields do i need to check in each direction of the current char
                //the max.max(x,y) accounts for boarders where no more fields can be located
                var numberOfFieldsToCheck = forrest.GetLength(0) - Math.Max(x, y);

                for (var z = 1; z < numberOfFieldsToCheck; z++)
                {
                    //horizontal, vertical, and diagonal need to be the same
                    if (c == forrest[x + z, y] && c == forrest[x, y + z] && c == forrest[x + z, y + z])
                        squareCount++;
                }
            }
        }
        
        Console.WriteLine($"There are {squareCount} squares in the given input.");
    }
}