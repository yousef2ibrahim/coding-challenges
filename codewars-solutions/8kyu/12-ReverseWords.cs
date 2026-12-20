public class Kata
{
    // Reverses all of the words within the string passed in.
    public static string ReverseWords(string str)
    {
        string temp = "";
        string result = "";

        for (int i = 0; i < str.Length; i++)
        {
            if (str[i] == ' ')
            {
                result = temp + ' ' + result;
                temp = "";
            }
            else
            {
                temp += str[i];
            }
        }

        result = temp + ' ' + result;
        result = result.TrimEnd();

        return result;
    }
}