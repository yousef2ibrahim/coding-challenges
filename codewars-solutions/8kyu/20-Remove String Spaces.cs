namespace Solution
{
    public static class SpacesRemover
    {
        // removes the spaces from the string.
        public static string NoSpace(string input)
        {
            string result = "";

            foreach (char c in input)
            {
                result += (c != ' ') ? c : "";
            }
            return result;
        }
    }
}