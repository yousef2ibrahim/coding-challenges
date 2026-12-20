using System;
public class Kata2
{
    //  transform a string into a number
    public static int StringToNumber(String str) // 123    => 10 
    {
        int result = 0;
        int i = 0;
        int sign = 1;

        if(str[0] == '-')
        {
            sign = -1;
            i = 1;
        }

       for(; i < str.Length; i++)
       {
            result = result * 10 + (str[i] - '0');
       }
        result *= sign;
        return result;
    }
}