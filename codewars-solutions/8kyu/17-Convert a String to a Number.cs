using System;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
public class Kata
{
    //  transform a string into a number
    public static int StringToNumber(String str) // 123   
    {
        int result = 0;
        int i = 0;
        int sign = 1;


        if (str[0] == '-')
        {
            i = 1;
            sign = -1;
        }

        for (; i < str.Length; i++)
        {
            result = result * 10 + (str[i] - '0'); // 123
        }
        result *= sign;
        return result;
    }
}