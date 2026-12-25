
using System;

namespace Shixiyeva_Firuze_Bonus_Hefte12
{
    public class InvalidAgeException : Exception
    {
        public InvalidAgeException(string message)
            : base(message)
        {
        }
    }
}
