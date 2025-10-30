using System.Text;

namespace TumakovHW.WordSwapper
{
    internal class WordSwapper
    {
        public static StringBuilder Swapper()
        {
            Console.WriteLine("введите строку, которую хотите перевернуть");
            string str = Console.ReadLine();
            Console.WriteLine($"начальная строка {str}");
            StringBuilder result = new StringBuilder(string.Empty, str.Length);
            foreach(var word in str)
            {
                result.Insert(0, word);
            }
            return result;
        }
    }
}
