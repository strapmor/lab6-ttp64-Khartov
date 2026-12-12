using MyCollections;
using System.Collections;
using System.Text;

namespace RPN
{
    /// <summary>
    /// Преобразует инфиксную математическую запись в обратную польскую нотацию (RPN).
    /// <![CDATA[
    ///              n__n_
    ///             /  = =\
    ///            /   ._Y_)
    ///___________/      "\___________________
    ///          (_/  (_,  \                  
    ///            \      ( \_,--""""--.
    ///      __..-,-`.___,-` )-.______.'
    ///    <'     `-,'   `-, )-'    >
    ///     `----._/      ( /"`>.--"
    ///            "--..___,--"
    ///---------------------------------------
    /// 
    ///   "bobr + k#rwa"  --->  "bobr k#rwa +"
    /// ]]>
    /// </summary>
    public static class Converter
    {
        private static string[] operators = { "+", "-", "*", "/", "^" };
        private static string[] brackets = { "(", ")" };

        internal static bool IsOperator(string str) => operators.Contains(str);

        internal static bool IsBrackets(string str) => brackets.Contains(str);

        private static int GetPriority(string op) => op switch
        {
            "+" or "-" => 1,
            "*" or "/" => 2,
            "^" => 3,
            _ => 0
        };

        private static bool IsRightAssociative(string str) => str == "^";

        private static bool IsUnaryMinus(MyArrayList<string> tokens, int index)
        {
            if (index == 0) return true;

            string prev = tokens[index - 1];
            return prev == "(" || IsOperator(prev);
        }


        public static MyArrayList<string> Tokenize(string expression)
        {
            int i = 0;
            MyArrayList<string> tokens = new MyArrayList<string>();

            while (i < expression.Length)
            {
                char ch = expression[i];
                if (char.IsWhiteSpace(ch))
                {
                    i++;
                    continue;
                }
                if (char.IsDigit(ch) || ch == '.')
                {
                    string buffer = "";
                    while (i < expression.Length && (char.IsDigit(expression[i]) || expression[i] == '.'))
                    {
                        buffer += expression[i];
                        i++;
                    }
                    tokens.Add(buffer);
                }
                else if (IsOperator(ch.ToString()) || IsBrackets(ch.ToString()))
                {
                    tokens.Add(ch.ToString());
                    i++;
                }
                else
                {
                    throw new FormatException($"Недопустимый символ: {ch}");
                }
            }

            return tokens;
        }

        public static string ConvertToRpn(string expression)
        {
            var tokens = Tokenize(expression);
            StringBuilder result = new StringBuilder();
            var opstack = new MyStack<string>();

            int i = 0;
            while (i < tokens.Count)
            {
                string token = tokens[i];
                if (double.TryParse(token, out double temp))
                {
                    result.Append($"{token} ");
                }
                else if (token == "-" && IsUnaryMinus(tokens, i))
                {
                    result.Append("0 ");
                    opstack.Push("-");
                }
                else if (token == "(")
                {
                    opstack.Push(token);
                }
                else if (token == ")")
                {
                    while (opstack.Count > 0 && opstack.Peek() != "(")
                    {
                        result.Append($"{opstack.Pop()} ");
                    }
                    if (opstack.Count == 0)
                        throw new FormatException("Несогласованные скобки в выражении.");

                    opstack.Pop(); // Удаляем '(' из стека
                }
                else if (Converter.IsOperator(token))
                {
                    while (opstack.Count > 0 && opstack.Peek() != "(")
                    {
                        string top = opstack.Peek();
                        if ((!IsRightAssociative(token) && GetPriority(token) <= GetPriority(top)) ||
                        (IsRightAssociative(token) && GetPriority(token) < GetPriority(top)))
                        {
                            result.Append($"{opstack.Pop()} ");
                        }
                        else
                            break;
                    }
                    opstack.Push(token);
                }
                else
                    throw new ArgumentException($"Неизвестный оператор: {token}");
                i++;
            }

            while (opstack.Count > 0)
            {
                string op = opstack.Pop();
                if (op == "(")
                    throw new FormatException("Несогласованные скобки в выражении.");

                result.Append($"{op} ");
            }
            return result.ToString().TrimEnd();
        }
    }
}
