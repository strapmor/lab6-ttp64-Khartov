using MyCollections;
using RPN;

namespace lab6_ttp64_Khartov
{
    internal class Program
    {
        /// <summary>
        /// Обратная польская нотация
        /// <![CDATA[
        ///    ♪ Tylko jedno w głowie mam ♪
        ///    
        ///          (__)
        ///          (oo)   __________
        ///    /------\/    /         \
        ///   / |    ||    |  Koksu 5g |
        ///  *  ||---||     \ _______ /
        ///     ~~   ~~
        /// ]]>
        /// </summary>
        /// <param name="args">Аргументы командной строки</param>
        static void Main(string[] args)
        {
            //Console.WriteLine($"Результат: {Calculator.Calculate("10 2 ^ 3 2 * +")}");
            //Console.WriteLine(Converter.ConvertToRpn("3 +4"));
            //Console.WriteLine(Converter.ConvertToRpn("2 + 3 * 4"));
            //Console.WriteLine(Converter.ConvertToRpn("12 / 3 * 2")); 
            //Console.WriteLine(Converter.ConvertToRpn("2 ^ 3 ^ 2"));
            //Console.WriteLine(Converter.ConvertToRpn("(2 + 3) * 4"));
            //Console.WriteLine(Converter.ConvertToRpn("((1 + 2) * (3 + 4))"));
            //Console.WriteLine(Converter.ConvertToRpn("(-3 + 4) * -2"));

            Console.WriteLine("Лаба 6: Обратная польская нотация");
            Console.Write("Введите математическое выражение одной строкой: ");
            Console.ForegroundColor = ConsoleColor.Green;
            string str = Console.ReadLine();
            Console.ResetColor();
            if (str == string.Empty) 
            {   
                Console.WriteLine("Вы ничего не ввели.\nНу и ладно :(");
                return; 
            }

            try
            {
                str = Converter.ConvertToRpn(str);
                Console.Write("Выражение в ОПН: ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(str);
                Console.ResetColor();

                Console.Write("Результат: ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(Calculator.Calculate(str));
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }
        }
    }
}
