using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Project
{
    public class StringManipulator
    {
        public string ReverseString(string input)
        {
            // TODO: Implement the logic to reverse the input string
            //char[] stringToChar = input.ToCharArray();
            //string reversed = "";
            //for(int i = stringToChar.Length - 1; i > -1; i--)
            //{
            //    reversed += stringToChar[i];
            //}
            //return reversed;

            char[] stringToChar = input.ToCharArray();
            Array.Reverse(stringToChar);
            return new string(stringToChar);

        }

        public bool IsPalindrome(string input)
        {
            // TODO: Implement the logic to check if the input string is a palindrome
            // (A palindrome = same forwards as backwards)
            string reversed = ReverseString(input);
            return input == reversed;
        }
    }
}
