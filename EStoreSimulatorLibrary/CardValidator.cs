using EStoreSimulatorLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EStoreSimulatorLibrary
{
    public static class CardValidator
    {
        private static bool CheckLuhn(string digits)
        {
            int sum = 0;
            bool alternate = false;

            for (int i = digits.Length - 1; i >= 0; i--)
            {
                int n = digits[i] - '0';
                if (alternate)
                {
                    n *= 2;
                    if (n > 9) n -= 9; 
                }
                sum += n;
                alternate = !alternate;
            }

            return (sum % 10) == 0;
        }
        public static bool ValidateByRegex(string data, Regex regex)
        {
            if (string.IsNullOrWhiteSpace(data)) return false;

            if (regex == Regexs.CardNumbersRegex)
            {
                string onlyDigits = Regex.Replace(data, @"\D", ""); // \D - non numbers

                if (onlyDigits.Length < 13 || onlyDigits.Length > 19) 
                    return false;

                if (!regex.IsMatch(onlyDigits)) return false;

                return CheckLuhn(onlyDigits);
            }
            else
            {
                string noSpaces = Regex.Replace(data, @" ", "");
                return regex.IsMatch(noSpaces);
            }
        }
    }
}
