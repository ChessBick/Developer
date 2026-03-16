using System;
using System.Collections.Generic;
using System.Text;

namespace Developer.StringCalculator
{
    public class StringCalculator
    {
        public static int Add(string numbers)
        {
            if (string.IsNullOrWhiteSpace(numbers))
                return 0;
            //this will check if the input string contains ",\n" which is an invalid input and return 0 or Break; if it does
            if (numbers.Contains(",\n"))
                return 0;
            //this gets the delimiter and checks if a custom delimiter was used, if it was it will remove the first line of the input string which contains the custom delimiter
            var delimiters = ExtractDelimeter(numbers);
            if (delimiters.Item2)
            {
                numbers = numbers.Substring(numbers.IndexOf('\n') + 1);
            }
            var numberArray = numbers.Split(delimiters.Item1);
            int sum = 0;
            List<string> negativeNumbers = new();
            for (int i = 0; i < numberArray.Length; i++)
            {
                if (CheckNumberIsPositive(numberArray[i]))
                    sum += int.Parse(numberArray[i]);
                else
                    negativeNumbers.Add(numberArray[i]);
                //throw new Exception("Negatives not allowed.");
            }
            if (negativeNumbers.Count > 0)
            {
                //this will throw an exception with the message "Negatives not allowed" along with the list of negative numbers
                throw new Exception("Negatives not allowed: " + string.Join(", ", negativeNumbers));
            }
            return sum;
        }

        //this function will handle the change in delimeter and return the new delimiter and a boolean indicating if a custom delimiter was used
        private static (char[], bool) ExtractDelimeter(string numbers)
        {

            if (numbers.StartsWith("//"))
            {
                var delimiterEndIndex = numbers.IndexOf('\n');
                return (numbers.Substring(2, delimiterEndIndex - 2).ToArray(), true);
            }
            return (new char[] { ',', '\n' }, false);
        }
        //this function will check if the number is positive or not
        private static bool CheckNumberIsPositive(string num)
        {
            return int.Parse(num) >= 0;
        }
    }

}
