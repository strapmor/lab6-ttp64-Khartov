using MyCollections;

namespace RPN
{
    /// <summary>
    /// Вычисляет результат выражения в обратной польской нотации (RPN).
    /// <![CDATA[
    ///                    _n__n              
    ///                   /= =  \             
    ///                  (_Y_.   \            
    ///___________________/"      \___________
    ///                  /  ,_)  \_)          
    ///      .--""""--,_/ )      /            
    ///      `.______.-( '-,___.'-,-..__      
    ///         <    `-( ,-'   `,-'     `>    
    ///          "--.<'"\ )      \_.----'     
    ///               "--,___..--"            
    ///---------------------------------------
    ///
    ///     "bobr k#rwa +"  --->  InvalidOperationException
    /// ]]>
    /// </summary>

    public static class Calculator
    {
        private static double ApplyOperation(double b, double a, string op) => op switch
        {
            "+" => a + b,
            "-" => a - b,
            "*" => a * b,
            "/" => a / b,
            "^" => Math.Pow(a, b),
            _ => throw new NotImplementedException()
        };

        public static double Calculate(string rpnInput)
        {
            string[] splitted = rpnInput.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var stack = new MyStack<double>();
            foreach (string substr in splitted)
            {
                //Console.Write("Стек: ");
                //stack.Print();
                if (double.TryParse(substr, out double temp))
                {
                    stack.Push(temp);
                }
                else if (Converter.IsOperator(substr))
                {
                    stack.Push(ApplyOperation(stack.Pop(), stack.Pop(), substr));
                }
                else
                    throw new ArgumentException($"Неизвестный оператор: {substr}");
            }

            // После всех вычислений остаётся 1 элемент: это результат
            return stack.Pop();
        }
    }
}
