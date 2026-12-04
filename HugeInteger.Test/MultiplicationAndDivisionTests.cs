using System;
using System.Globalization;
using System.Numerics;
using HugeInteger.Library;
using NUnit.Framework;

namespace HugeInteger.Test
{
    public class MultiplicationAndDivisionTests
    {
        [TestCase("-7", "3", "-21")]
        [TestCase("7", "-3", "-21")]
        [TestCase("-7", "-3", "21")]
        [TestCase("-1000", "3", "-3000")]
        [TestCase("-000", "-999", "0")]
        [TestCase("12", "12", "144")]
        [TestCase("99999999999999999999", "9", "899999999999999999991")]
        public void MultiplyOperator(string left, string right, string expected)
        {
            var a = Worker.GetNum(left)!;
            var b = Worker.GetNum(right)!;
            Assert.That(Digits(a * b), Is.EqualTo(expected));
        }

        [TestCase("7", "3", "2")]
        [TestCase("-7", "3", "-2")]
        [TestCase("7", "-3", "-2")]
        [TestCase("-7", "-3", "2")]
        [TestCase("-1", "3", "0")]
        [TestCase("0", "-3", "0")]
        [TestCase("12", "12", "1")]
        [TestCase("100005", "10", "10000")]
        [TestCase("123456789012345678901234567890", "10000000000", "12345678901234567890")]
        public void DivideOperatorAndConsoleDispatch(string left, string right, string expected)
        {
            var a = Worker.GetNum(left)!;
            var b = Worker.GetNum(right)!;
            Assert.That(Digits(a / b), Is.EqualTo(expected));
            Assert.That(Digits(Worker.DoOperate(a, b, '/')), Is.EqualTo(expected));
        }

        [TestCase("0")]
        [TestCase("-000")]
        public void DivisionByZeroThrows(string zero)
        {
            var a = Worker.GetNum("12")!;
            var b = Worker.GetNum(zero)!;
            Assert.Throws<DivideByZeroException>(() => { _ = a / b; });
        }

        [Test]
        public void MultiplicationAndDivisionMatchBigIntegerWithoutMutatingOperands()
        {
            var random = new Random(42);
            for (int i = 0; i < 100; i++)
            {
                string left = RandomNumber(random, random.Next(1, 150));
                string right = RandomNumber(random, random.Next(1, 150));
                var a = Worker.GetNum(left)!;
                var b = Worker.GetNum(right)!;
                var x = BigInteger.Parse(left, CultureInfo.InvariantCulture);
                var y = BigInteger.Parse(right, CultureInfo.InvariantCulture);
                var product = a * b;
                Assert.That(Digits(product), Is.EqualTo((x * y).ToString(CultureInfo.InvariantCulture)));
                Assert.That(Digits(a / b), Is.EqualTo((x / y).ToString(CultureInfo.InvariantCulture)));
                Assert.That(Digits(product / b), Is.EqualTo(left));
                Assert.That(Digits(a), Is.EqualTo(left));
                Assert.That(Digits(b), Is.EqualTo(right));
            }
        }

        private static string RandomNumber(Random random, int length)
        {
            var digits = new char[length];
            digits[0] = (char)('0' + random.Next(1, 10));
            for (int i = 1; i < length; i++)
                digits[i] = (char)('0' + random.Next(10));
            return (random.Next(2) == 0 ? "-" : "") + new string(digits);
        }

        private static string Digits(ListNode number) => number.ToString().Replace(",", "");
    }
}
