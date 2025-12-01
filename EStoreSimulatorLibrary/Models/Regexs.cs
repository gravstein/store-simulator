using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EStoreSimulatorLibrary.Models
{
    public static class Regexs
    {
        public static readonly Regex CardNumbersRegex = new Regex(
            @"^(?:4[0-9]{12}(?:[0-9]{3})?" + // Visa 13 или 16 цифр
            @"|5[1-5][0-9]{14}" + // MasterCard 51-55
            @"|2(?:2[2-9][0-9]{12}|[3-6][0-9]{13}|7[01][0-9]{12}|720[0-9]{12})" + // MasterCard 2221-2720
            @"|3[47][0-9]{13}" + // American Express 15 цифр
            @"|3(?:0[0-5]|[68][0-9])[0-9]{11}" + // Diners Club
            @"|6(?:011|5[0-9]{2}|4[4-9][0-9])[0-9]{12}" + // Discover (6011,65,644-649)
            @"|(?:2131|1800|35\d{3})\d{11})$", // JCB
            RegexOptions.Compiled);

        public static readonly Regex DateRegex = new Regex(
            @"^(0[1-9]|1[0-2])\/(\d{2}|\d{4})$", 
            RegexOptions.Compiled);

        public static readonly Regex CVVRegex = new Regex(
            @"^\d{3}$", 
            RegexOptions.Compiled);

        public static readonly Regex CardHolderNameRegex = new Regex(
            @"^[A-Za-z ]{2,50}$",
            RegexOptions.Compiled);
    }
}
