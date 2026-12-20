class Kata
{
    // returns an integer of the count of occurrences the 2nd argument.
    public static int StrCount(string str, char letter)
    {
        int counter = 0;
        foreach (char c in str)
        {
            if (c == letter)
                counter++;
        }


        return counter;
    }
}