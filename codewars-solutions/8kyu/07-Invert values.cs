using System.Linq;
using System.Net;
namespace Solution
{
    public static class ArraysInversion
    {
        public static int[] InvertValues(int[] input)
        {
            for (int i = 0; i <= input.Length - 1; i++)
            {
                input[i] *= -1;
            }

            return input;
        }
    }
}