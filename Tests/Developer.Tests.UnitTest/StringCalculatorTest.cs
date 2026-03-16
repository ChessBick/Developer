using System;
using System.Collections.Generic;
using System.Text;

namespace Developer.Tests.UnitTest
{
    public class StringCalculatorTest
    {
        [Fact]
        public void String_Calculator_When_Input_Is_Empty_Should_Return_0()
        {
            var number = "";

            var result = StringCalculator.StringCalculator.Add(number);

            Assert.Equal(0, result);
        }

        [Fact]
        public void String_Calculator_When_Input_Is_Null_Should_Return_0()
        {
            var result = StringCalculator.StringCalculator.Add(null);

            Assert.Equal(0, result);
        }

        [Fact]

        public void String_Calculator_When_Input_Is_Valid_Should_Return_Sum()
        {
            var number = "1\n2,3";
            var result = StringCalculator.StringCalculator.Add(number);

            Assert.Equal(6, result);
        }
        [Fact]
        public void String_Calculator_When_Input_Contains_Delimeter_One_After_Another_Should_Return_0()
        {
            var number = "1,\n";
            var result = StringCalculator.StringCalculator.Add(number);

            Assert.Equal(0, result);
        }

        [Fact]
        public void String_Calculator_When_Input_Contains_Change_In_Delimiter_Should_Return_Sum()
        {
            var number = "//;\n1;2;3";
            var result = StringCalculator.StringCalculator.Add(number);

            Assert.Equal(6, result);
        }

        [Fact]
        public void String_Calculator_When_Input_Contains_Negative_Numbers_Should_Throw_Exception()
        {
            var number = "1\n-2,3,5,-5,-3,2";
            var exception = Assert.Throws<Exception>(() => StringCalculator.StringCalculator.Add(number));
            Assert.Equal("Negatives not allowed: -2, -5, -3", exception.Message);
        }

        [Fact]
        public void String_Calculator_When_Input_Contains_Negative_Numbers_And_Change_In_Delimiter_Should_Throw_Exception_With_Negative_Numbers()
        {
            var number = "//|\n-2|3|5|-5|-3|2";

            var exception = Assert.Throws<Exception>(() => StringCalculator.StringCalculator.Add(number));

            Assert.Equal("Negatives not allowed: -2, -5, -3", exception.Message);

        }
    }

}
