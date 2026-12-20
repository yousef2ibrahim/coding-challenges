using System;

public class Kata
{
  // Removes the first and last characters of a string. 
    public static string Remove_char(string s)
    {
      string result = "";
    
      for(int i = 1; i < s.Length - 1; i++)
        {
          result += s[i];
        }
      
      return result;
    }
}