using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    //method overloading 
    //method overidding 
    public static class Calculator//class
    {
        public static string ToUpperstring(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;
            return value.ToUpper();
        }

        public static string MaskedPhonenumberDigit(this string phonenumber)
        {
            if (string.IsNullOrEmpty(phonenumber))
                throw new ArgumentException("phonenumber cannot be null");

            var digit = Regex.Matches(phonenumber, @"\d");
            int mask = 5;
            var maskarray = phonenumber.ToCharArray();
            for(int i = 1; i<=mask; i++)
            {
                var index = digit[digit.Count -i].Index;
                maskarray[index] = '*';
            }
            return new string(maskarray);
        }

    }





}
