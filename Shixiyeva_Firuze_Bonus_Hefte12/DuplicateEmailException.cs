
using System;

namespace Shixiyeva_Firuze_Bonus_Hefte12
{
    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string email)
            : base("E-poçt artıq mövcuddur: " + email)
        {
        }
    }
}
