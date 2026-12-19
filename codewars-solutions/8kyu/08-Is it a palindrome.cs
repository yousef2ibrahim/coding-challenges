#include <cctype>
#include <string>

using namespace std;

// a function that checks if a given string (case insensitive) is a palindrome.
// This is C++ 
bool isPalindrom(const string& str)
{
    for (size_t i = 0; i < str.length(); i++)
    {
        if (tolower((str[i])) != tolower((str[str.length() - 1 - i])))
        {
            return false;
        }
    }

    return true;
}