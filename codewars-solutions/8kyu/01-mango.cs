


//For a given quantity and price (per mango), calculate the total cost of the mangoes.
//But! Every third mango is free!


public class Kata
{
    public static int Mango(int quantity, int price)
    {
        int freeMangos = quantity / 3;

        return price * (quantity - freeMangos);
    }
}
