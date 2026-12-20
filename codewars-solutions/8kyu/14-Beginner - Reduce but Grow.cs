public class Kata
{
    // return the result of multiplying the values together in order.
    public static int Grow(int[] x)
    {
        int result = 1;
        foreach (int i in x)
            result *= i;
        return result;
    }
}