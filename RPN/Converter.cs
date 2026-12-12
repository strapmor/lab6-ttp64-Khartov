using MyCollections;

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
    ///   bobr + k#rwa  --->  bobr k#rwa +
    /// ]]>
    /// </summary>


    public static class Converter
    {
        private static char[] operators = { '+', '-', '*', '/', '^', '(', ')' };

        private static bool IsOperator(char c) => operators.Contains(c);

        private static MyArrayList<string> Tokenize(string expression)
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
                else if (IsOperator(ch))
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

        public static void Convert()
        {

        }
    }
}
