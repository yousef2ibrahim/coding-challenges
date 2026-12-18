
// return to which quarter of the year it belongs as an integer number.
// Note: This is C++ NOT C#
int quarter_of(int month)
{
    if (month > 9)
        return 4;

    else if (month > 6)
        return 3;

    else if (month > 3)
        return 2;

    else return 1;

    
}