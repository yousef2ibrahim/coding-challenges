namespace Solution
{
    public static class Program
    {
        // returns a string of s repeated n times.
        public static string RepeatStr(int n, string s)
        {
            string result = "";

            if (n < 0)
                n *= -1;

            for (int i = 0; i < n; i++)
            {
                result += s;
            }
            return result;
        }
    }
}