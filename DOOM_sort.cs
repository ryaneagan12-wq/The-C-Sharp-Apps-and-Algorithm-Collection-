using System;
using System.IO;

namespace DOOM_SORT
{
    class Doom_Sort
    {
        static void main(string[] args)
        {
            List<int> numbers = new List<int>([5,2,9,1]);
        }

        public List<int> DoomBots(List<int> Array)
        {
            int Split = Array.Count / 2;
            if (Array.Count <= 1)
            {
                return Array;
            }
            List<int> Left = Array.GetRange(0, Split);
            List<int> Right = Array.GetRange(Split, Array.Count - Split);
            List<int> sortedLeft = DoomBots(Left);
            List<int> sortedRight = DoomBots(Right);
            return Energy_Absorption(sortedLeft,sortedRight);
        }
        public void Runes()
        {
            
        }
        public List<int> Energy_Absorption(List<int>sorted1, List<int>sorted2)
        {
            
        }
        public List<List<int>> Recreating_Reality()
        {
            
        }
    }
}
