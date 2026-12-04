namespace HugeInteger.Library
{
    internal static class DecimalArithmetic
    {
        internal static ListNode? Parse(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            string text = input.Trim();
            bool negative = text[0] == '-';
            int start = text[0] is '-' or '+' ? 1 : 0;
            if (start == text.Length)
                return null;

            var digits = new List<int>(text.Length - start);
            for (int i = text.Length - 1; i >= start; i--)
            {
                if (text[i] is < '0' or > '9')
                    return null;
                digits.Add(text[i] - '0');
            }
            return ToNode(digits, negative);
        }

        internal static ListNode Multiply(ListNode left, ListNode right)
        {
            var a = ReadMagnitude(left, out bool leftNegative);
            var b = ReadMagnitude(right, out bool rightNegative);
            var product = new int[a.Count + b.Count];

            for (int i = 0; i < a.Count; i++)
            {
                int carry = 0;
                for (int j = 0; j < b.Count; j++)
                {
                    int value = product[i + j] + a[i] * b[j] + carry;
                    product[i + j] = value % 10;
                    carry = value / 10;
                }
                product[i + b.Count] = carry;
            }
            return ToNode(new List<int>(product), leftNegative != rightNegative);
        }

        internal static ListNode Divide(ListNode left, ListNode right)
        {
            var dividend = ReadMagnitude(left, out bool leftNegative);
            var divisor = ReadMagnitude(right, out bool rightNegative);
            if (IsZero(divisor))
                throw new DivideByZeroException();

            var quotient = new int[dividend.Count];
            var remainder = new List<int> { 0 };
            // Bring down one digit at a time; each quotient digit is at most nine.
            for (int i = dividend.Count - 1; i >= 0; i--)
            {
                if (IsZero(remainder))
                    remainder[0] = dividend[i];
                else
                    remainder.Insert(0, dividend[i]);

                while (Compare(remainder, divisor) >= 0)
                {
                    SubtractInPlace(remainder, divisor);
                    quotient[i]++;
                }
            }

            // Apply the sign after magnitude division, as with C# integers.
            return ToNode(new List<int>(quotient), leftNegative != rightNegative);
        }

        private static List<int> ReadMagnitude(ListNode number, out bool negative)
        {
            ArgumentNullException.ThrowIfNull(number);
            var digits = new List<int>();
            negative = false;
            for (ListNode? node = number; node is not null; node = node.Next)
            {
                if (node.Val is null && node.Next is null)
                    break; // Older operations may leave a trailing empty node.

                if (node.Val is not int digit || digit is < -9 or > 9 ||
                    (digit < 0 && node.Next?.Val is not null))
                    throw new ArgumentException("Expected a list of decimal digits.", nameof(number));

                digits.Add(Math.Abs(digit));
                negative |= digit < 0;
            }
            if (digits.Count == 0)
                digits.Add(0);
            Trim(digits);
            return digits;
        }

        private static ListNode ToNode(List<int> digits, bool negative)
        {
            Trim(digits);
            ListNode? result = null;
            for (int i = digits.Count - 1; i >= 0; i--)
            {
                // ListNode stores the sign on the most significant digit.
                int value = negative && i == digits.Count - 1 ? -digits[i] : digits[i];
                result = new ListNode(value, result!);
            }
            return result!;
        }

        private static int Compare(List<int> a, List<int> b)
        {
            if (a.Count != b.Count)
                return a.Count.CompareTo(b.Count);
            for (int i = a.Count - 1; i >= 0; i--)
                if (a[i] != b[i])
                    return a[i].CompareTo(b[i]);
            return 0;
        }

        private static void SubtractInPlace(List<int> a, List<int> b)
        {
            int borrow = 0;
            for (int i = 0; i < a.Count; i++)
            {
                int value = a[i] - (i < b.Count ? b[i] : 0) - borrow;
                borrow = value < 0 ? 1 : 0;
                a[i] = value + 10 * borrow;
            }
            Trim(a);
        }

        private static bool IsZero(List<int> digits) => digits.Count == 1 && digits[0] == 0;

        private static void Trim(List<int> digits)
        {
            while (digits.Count > 1 && digits[^1] == 0)
                digits.RemoveAt(digits.Count - 1);
        }
    }
}
