using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HugeInteger.Library
{
    public static class Worker
    {
        #region Public Fields

        public delegate ListNode Operate(ListNode num1, ListNode num2);
        #endregion

        #region Properties



        public static Dictionary<char, Operate> Operations = new Dictionary<char, Operate>();
        #endregion

        #region public Methods

        static Worker()
        {
            Operations.Add('+', new Operate(AddTwoNumbers));
            Operations.Add('-', new Operate(SubtractTwoNumbers));
            Operations.Add('*', new Operate(Multiply));
            Operations.Add('/', new Operate(Divide));

        }

        public static string GetExistOperators()
        {
            return _getExistOperators();
        }

        public static ListNode DoOperate(ListNode num1, ListNode num2, char operatorChar)
        {
            var delOperator = Operations[operatorChar];
            return delOperator.Invoke(num1, num2);
        }

        public static ListNode AddTwoNumbers(ListNode num1, ListNode num2)
        {
            var res = new ListNode();
            var num1LengthIsInRange = _lengthIsValid(num1);
            var num2LengthIsInRange = _lengthIsValid(num2);

            if (num1LengthIsInRange && num2LengthIsInRange)
            {
                var num1ContentIsValid = _validateContent(num1);
                var num2ContentIsValid = _validateContent(num2);

                if (num1ContentIsValid && num2ContentIsValid)
                {
                    var num1Count = _getLength(num1);
                    var num2Count = _getLength(num2);

                    if (num1Count == 0)
                    {
                        res = num2;
                        return res;
                    }

                    if (num2Count == 0)
                    {
                        res = num1;
                        return res;

                    }
                    res = num1Count < num2Count ? _addNumbers(num1, num2) : _addNumbers(num2, num1);

                }

                return res;
            }
            return null;


        }

        public static ListNode SubtractTwoNumbers(ListNode num1, ListNode num2)
        {
            var res = new ListNode();
            var num1LengthIsInRange = _lengthIsValid(num1);
            var num2LengthIsInRange = _lengthIsValid(num2);

            if (num1LengthIsInRange && num2LengthIsInRange)
            {
                var num1ContentIsValid = _validateContent(num1);
                var num2ContentIsValid = _validateContent(num2);

                if (num1ContentIsValid && num2ContentIsValid)
                {
                    var num1Count = _getLength(num1);
                    var num2Count = _getLength(num2);

                    if (num1Count == 0)
                    {
                        res = num2;
                        return res;
                    }

                    if (num2Count == 0)
                    {
                        res = num1;
                        return res;
                    }

                    if (num1 == num2)
                        return res;

                    res = num1 > num2 ? _subtractNumbers(num1, num2) : _subtractNumbers(num2, num1);

                }

                ListNode finalResult = _refineResult(res, num1 < num2);
                return finalResult;
            }
            return null;


        }

        public static ListNode Multiply(ListNode num1, ListNode num2) =>
            DecimalArithmetic.Multiply(num1, num2);

        public static ListNode Divide(ListNode num1, ListNode num2) =>
            DecimalArithmetic.Divide(num1, num2);

        public static ListNode? GetNum(string? numStr) =>
            DecimalArithmetic.Parse(numStr);

        #endregion

        #region Private Methods

        private static string _getExistOperators()
        {
            var operators = Worker.Operations.Aggregate(
                new StringBuilder(), (sb, kv) =>

                    sb.AppendFormat("'{0}' , ", kv.Key), sb => sb.ToString());

            var lastCommaIndex = operators.LastIndexOf(',');
            return operators.Remove(lastCommaIndex);
        }
        private static ListNode _subtractNumbers(ListNode num1, ListNode num2)
        {
            var res = new ListNode();

            var resultTmp = new ListNode();
            res = resultTmp;
            var tmp = new ListNode(0);

            while (num2 != null)
            {
                var tmpVal = num1.Val - num2.Val;

                if (tmpVal < 0 && num1.Next != null)
                {
                    if (num1.Val == 0)
                    {
                        var listNodePointer = num1;
                        listNodePointer = listNodePointer.Next;

                        while (listNodePointer.Val == 0)
                        {
                            listNodePointer.Val = 9;
                            listNodePointer = listNodePointer.Next;
                        }

                        listNodePointer.Val -= 1;
                    }
                    else
                    {
                        if (num1.Next.Val == 0)
                        {
                            var listNodePointer = num1.Next;
                            while (listNodePointer.Val == 0)
                            {
                                listNodePointer.Val = 9;
                                listNodePointer = listNodePointer.Next;
                            }

                            listNodePointer.Val -= 1;
                        }
                        else
                            num1.Next.Val--;
                    }
                    tmpVal += 10;
                }
                resultTmp.Val = tmpVal;

                num1 = num1.Next;
                num2 = num2.Next;
                resultTmp.Next = new ListNode();
                resultTmp = resultTmp.Next;

            }

            while (num1 != null)
            {
                if (resultTmp.Val != null)
                {
                    resultTmp.Next = new ListNode();
                    resultTmp = resultTmp.Next;
                }

                resultTmp.Val = num1.Val;
                num1 = num1.Next;

            }
            return res;
        }

        private static ListNode _refineResult(ListNode data, bool negativeSign)
        {
            ListNode resTemp = new ListNode();
            ListNode tmpSign = resTemp;
            ListNode res = tmpSign;

            if (data.GetDigitCount() == 1)
                return data;
            bool nonZeroNumerSeen = false;
            while (data.Next?.Val != null)
            {
                resTemp.Val = data.Val;
                if (data.Val.Value > 0)
                    nonZeroNumerSeen = true;
                resTemp.Next = new ListNode();
                resTemp = resTemp.Next;
                data = data.Next;
            }

            if (!nonZeroNumerSeen)
            {
                res = new ListNode(0);
                return res;
            }

            if (data.Val != 0)
            {
                resTemp.Next = new ListNode();
                resTemp.Val = data.Val;
            }

            if (negativeSign)
            {
                while (tmpSign.Next?.Val != null)
                {
                    tmpSign = tmpSign.Next;
                }

                tmpSign.Val *= -1;
            }
            return res;
        }


        private static ListNode _addNumbers(ListNode num1, ListNode num2)
        {
            var res = new ListNode();

            var resultTmp = new ListNode();
            res = resultTmp;
            var tmp = new ListNode(0);
            do
            {
                var tmpVal = num1.Val + num2.Val + tmp.Val;
                resultTmp.Val = (tmpVal) % 10;
                tmp.Val = tmpVal >= 10 ? 1 : 0;
                resultTmp.Next = new ListNode();
                num1 = num1.Next;
                num2 = num2.Next;
                resultTmp = resultTmp.Next;
            } while (num1 != null);


            while (num2 != null)
            {
                var tmpVal = num2.Val + tmp.Val;
                resultTmp.Val = (tmpVal) % 10;
                tmp.Val = tmpVal >= 10 ? 1 : 0;
                num2 = num2.Next;
                if (num2 != null || tmp.Val > 0)
                {
                    resultTmp.Next = new ListNode();
                    resultTmp = resultTmp.Next;

                }
            }
            if (tmp.Val > 0)
                resultTmp.Val = tmp.Val;
            return res;
        }

        private static bool _validateContent(ListNode list)
        {
            var res = true;
            var tmpNode = list;
            if (list == null)
                return res;

            while (tmpNode.Next != null)
            {
                tmpNode = tmpNode.Next;
                if (tmpNode.Val >= 0 && tmpNode.Val <= 9)
                    continue;
                res = false;
                break;
            }

            return res;
        }

        private static bool _lengthIsValid(ListNode list)
        {
            var listLength = _getLength(list);
            if (listLength > 100)
                return false;
            return true;
        }

        private static int _getLength(ListNode list)
        {
            var listLength = 0;
            var tmpNode = list;
            if (list != null)
                listLength = 1;
            while (tmpNode?.Next != null)
            {
                ++listLength;
                tmpNode = tmpNode.Next;
            }
            return listLength;

        }

        #endregion
    }
}
