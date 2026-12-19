using System;
using System.Collections.Generic;

namespace Solution
{
    class Digitizer
    {
        //  return the digits of this number within an array in reverse order.
        public static long[] Digitize(long n)
        {
            string sNum = n.ToString();
            long[] result = new long[sNum.Length];
            int index = 0;


            for (int i = sNum.Length - 1; i >= 0; i--)
            {
                result[index] =  sNum[i] - '0';
                index++;
            }

            return result;
        }
    }
}