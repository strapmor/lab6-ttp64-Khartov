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
        static MyArrayList<string> Tokenize(string expression)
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

                }
            }
        }

        public static void Convert()
        {
             
        }
    }
}
