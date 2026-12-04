using System;
using System.IO;
using System.Collections.Generic;

namespace DOOM_SORT
{
    class Doom_Sort
    {
        static List<List<int>> Timeline = new List<List<int>>();
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>([4,2,4,1]);
            List<int> sorted = DoomBots(numbers);
            Console.WriteLine(string.Join(",", sorted));
            Recreating_Reality(Timeline);
            Console.WriteLine("I AM DOOM!!!!");
        }

        static List<int> DoomBots(List<int> Array)
        {
            int Split = Array.Count / 2;

            if (Array.Count <= 1)
            {
                return Array;
            }

            if (Runes(Array))
            {
                return Array;
            }
            List<int> Left = Array.GetRange(0, Split);
            List<int> Right = Array.GetRange(Split, Array.Count - Split);
            List<int> sortedLeft = DoomBots(Left);
            List<int> sortedRight = DoomBots(Right);
            return Energy_Absorption(sortedLeft,sortedRight);
        }
        static bool Runes(List<int>list)
        {
            int i = 0;
            while (i < list.Count - 1)
            {
                if (list[i] <= list[i + 1])
                {
                    
                    i++;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
        static List<int> Energy_Absorption(List<int>sorted1, List<int>sorted2)
        {
            List<int> result = new List<int>();
            int i = 0;
            int j = 0;

            while (i < sorted1.Count && j < sorted2.Count)
            {
                if (sorted1[i] < sorted2[j])
                {
                    result.Add(sorted1[i]);
                    i++;
                }
                else
                {
                    result.Add(sorted2[j]);
                    j++;
                }
            }
            while (j < sorted2.Count)
            {
                result.Add(sorted2[j]);
                j++;
            }

            while(i < sorted1.Count)
            {
                result.Add(sorted1[i]);
                i++;
            }
            Timeline.Add(result);
            return result;
        }
        static List<List<int>> Recreating_Reality(List<List<int>> array)
        {
            foreach (List<int> pile in array)
            {
                Console.WriteLine(string.Join(",", pile));   
            }
            return array;
        }
    }
}