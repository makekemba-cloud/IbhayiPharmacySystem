using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Utilis
{
    public static class PasswordGenerator
    {
        public static string Generate(string surname)
        {
            if (!string.IsNullOrWhiteSpace(surname))
            {
                // Capitalize first letter and append 123
                string formatted = char.ToUpper(surname[0]) + surname.Substring(1).ToLower();
                return $"{formatted}123";
            }

            // Fallback if surname is empty (generate random 8-char password)
            const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            var rnd = new Random();
            return new string(Enumerable.Repeat(valid, 8)
                .Select(s => s[rnd.Next(s.Length)]).ToArray());
        }
    }
}
