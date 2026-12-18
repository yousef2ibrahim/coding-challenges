public class Kata
{
    // a function receives age, and returns what they drink.

    public static string PeopleWithAgeDrink(int old)
    {
        //if (old < 14)
        //    return "drink toddy";

        //else if (old < 18)
        //    return "drink coke";

        //else if (old < 21)
        //    return "drink beer";

        //else
        //    return "drink whisky";

        return "drink " + (old >= 21 ? "whisky" : old >= 18 ? "beer" : old >= 14 ? "coke" : "toddy");
    }
}