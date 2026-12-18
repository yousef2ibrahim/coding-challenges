class Kata
{
    //each dragon takes 2 bullets to be defeated
    
    public static bool Hero(int bullets, int dragons)
    {
        return (bullets >= (dragons * 2));
    }
}